using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

public interface IAuthService
{
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<bool> ChangePasswordAsync(ChangePasswordRequest request, int userId);
    Task<UserProfile> GetUserProfileAsync(int userId);
    Task<UserProfile> UpdateUserProfileAsync(UpdateProfileRequest request, int userId);
    Task<bool> LogoutAsync(string token);
    Task<AuthResponse> RefreshTokenAsync(string refreshToken);
}

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;
    private readonly ICacheService _cacheService;

    public AuthService(
        AppDbContext context,
        IConfiguration configuration,
        ILogger<AuthService> logger,
        ICacheService cacheService)
    {
        _context = context;
        _configuration = configuration;
        _logger = logger;
        _cacheService = cacheService;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        try
        {
            // 查找用户
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == request.Username || 
                                         u.Email == request.Username);

            if (user == null)
            {
                throw new BadRequestException("用户名或密码错误");
            }

            // 验证密码
            if (!VerifyPassword(request.Password, user.PasswordHash))
            {
                throw new BadRequestException("用户名或密码错误");
            }

            // 更新最后登录时间
            user.LastLogin = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // 生成Token
            var tokens = GenerateTokens(user);

            // 记录登录日志
            await LogLoginAsync(user.UserId, true);

            _logger.LogInformation("用户登录成功: {Username}", request.Username);

            return new AuthResponse
            {
                Success = true,
                AccessToken = tokens.AccessToken,
                RefreshToken = tokens.RefreshToken,
                ExpiresIn = 3600, // 1小时
                User = new UserProfile
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    Email = user.Email,
                    DisplayName = user.DisplayName,
                    Role = user.Role,
                    LastLogin = user.LastLogin
                }
            };
        }
        catch (BadRequestException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "用户登录失败: {Username}", request.Username);
            throw new ApiException("登录失败", ex);
        }
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        
        try
        {
            // 检查用户名是否已存在
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == request.Username);
            
            if (existingUser != null)
            {
                throw new BadRequestException("用户名已存在");
            }

            // 检查邮箱是否已存在
            existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == request.Email);
            
            if (existingUser != null)
            {
                throw new BadRequestException("邮箱已存在");
            }

            // 创建用户
            var user = new User
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = HashPassword(request.Password),
                DisplayName = request.DisplayName ?? request.Username,
                Role = "user", // 默认用户角色
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // 生成Token
            var tokens = GenerateTokens(user);

            // 记录注册日志
            await LogRegistrationAsync(user.UserId);

            await transaction.CommitAsync();

            _logger.LogInformation("用户注册成功: {Username}", request.Username);

            return new AuthResponse
            {
                Success = true,
                AccessToken = tokens.AccessToken,
                RefreshToken = tokens.RefreshToken,
                ExpiresIn = 3600,
                User = new UserProfile
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    Email = user.Email,
                    DisplayName = user.DisplayName,
                    Role = user.Role
                }
            };
        }
        catch (BadRequestException)
        {
            await transaction.RollbackAsync();
            throw;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "用户注册失败: {Username}", request.Username);
            throw new ApiException("注册失败", ex);
        }
    }

    public async Task<bool> ChangePasswordAsync(ChangePasswordRequest request, int userId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        
        try
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new NotFoundException("用户不存在");
            }

            // 验证旧密码
            if (!VerifyPassword(request.OldPassword, user.PasswordHash))
            {
                throw new BadRequestException("旧密码错误");
            }

            // 更新密码
            user.PasswordHash = HashPassword(request.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // 记录密码修改日志
            await LogPasswordChangeAsync(userId);

            await transaction.CommitAsync();

            // 使该用户的所有token失效
            await InvalidateUserTokensAsync(userId);

            _logger.LogInformation("用户修改密码成功: {UserId}", userId);

            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "修改密码失败，用户ID: {UserId}", userId);
            throw new ApiException("修改密码失败", ex);
        }
    }

    public async Task<UserProfile> GetUserProfileAsync(int userId)
    {
        try
        {
            var user = await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user == null)
            {
                throw new NotFoundException("用户不存在");
            }

            return new UserProfile
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                DisplayName = user.DisplayName,
                Role = user.Role,
                CreatedAt = user.CreatedAt,
                LastLogin = user.LastLogin
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取用户资料失败，用户ID: {UserId}", userId);
            throw new ApiException("获取用户资料失败", ex);
        }
    }

    public async Task<UserProfile> UpdateUserProfileAsync(UpdateProfileRequest request, int userId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        
        try
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new NotFoundException("用户不存在");
            }

            // 保存旧值用于审计
            var oldValues = JsonSerializer.Serialize(new
            {
                user.DisplayName,
                user.Email
            });

            // 更新用户资料
            if (!string.IsNullOrWhiteSpace(request.DisplayName))
            {
                user.DisplayName = request.DisplayName;
            }

            if (!string.IsNullOrWhiteSpace(request.Email) && request.Email != user.Email)
            {
                // 检查邮箱是否已存在
                var existingUser = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email == request.Email && u.UserId != userId);
                
                if (existingUser != null)
                {
                    throw new BadRequestException("邮箱已存在");
                }
                
                user.Email = request.Email;
            }

            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // 记录资料修改日志
            await LogProfileUpdateAsync(userId, oldValues, JsonSerializer.Serialize(new
            {
                user.DisplayName,
                user.Email
            }));

            await transaction.CommitAsync();

            _logger.LogInformation("用户更新资料成功: {UserId}", userId);

            return new UserProfile
            {
                UserId = user.UserId,
                Username = user.Username,
                Email = user.Email,
                DisplayName = user.DisplayName,
                Role = user.Role,
                CreatedAt = user.CreatedAt,
                LastLogin = user.LastLogin
            };
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "更新用户资料失败，用户ID: {UserId}", userId);
            throw new ApiException("更新用户资料失败", ex);
        }
    }

    public async Task<bool> LogoutAsync(string token)
    {
        try
        {
            // 将token加入黑名单
            var tokenId = GetTokenId(token);
            var expiry = GetTokenExpiry(token);
            
            if (expiry > DateTime.UtcNow)
            {
                var blacklistKey = $"blacklist_token_{tokenId}";
                await _cacheService.SetAsync(blacklistKey, true, expiry - DateTime.UtcNow);
            }

            _logger.LogInformation("用户登出成功");
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "用户登出失败");
            return false;
        }
    }

    public async Task<AuthResponse> RefreshTokenAsync(string refreshToken)
    {
        try
        {
            // 验证refresh token
            var tokenId = GetTokenId(refreshToken);
            var cacheKey = $"refresh_token_{tokenId}";
            
            var userIdStr = await _cacheService.GetAsync<string>(cacheKey);
            if (string.IsNullOrEmpty(userIdStr) || !int.TryParse(userIdStr, out var userId))
            {
                throw new BadRequestException("无效的刷新令牌");
            }

            // 获取用户
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                throw new NotFoundException("用户不存在");
            }

            // 生成新的tokens
            var tokens = GenerateTokens(user);

            // 删除旧的refresh token
            await _cacheService.RemoveAsync(cacheKey);

            _logger.LogInformation("刷新令牌成功，用户ID: {UserId}", userId);

            return new AuthResponse
            {
                Success = true,
                AccessToken = tokens.AccessToken,
                RefreshToken = tokens.RefreshToken,
                ExpiresIn = 3600,
                User = new UserProfile
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    Email = user.Email,
                    DisplayName = user.DisplayName,
                    Role = user.Role,
                    LastLogin = user.LastLogin
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "刷新令牌失败");
            throw new ApiException("刷新令牌失败", ex);
        }
    }

    private (string AccessToken, string RefreshToken) GenerateTokens(User user)
    {
        var accessToken = GenerateAccessToken(user);
        var refreshToken = GenerateRefreshToken(user);

        // 保存refresh token到缓存
        var refreshTokenId = GetTokenId(refreshToken);
        var refreshCacheKey = $"refresh_token_{refreshTokenId}";
        var refreshExpiry = TimeSpan.FromDays(7); // refresh token有效7天
        
        _cacheService.SetAsync(refreshCacheKey, user.UserId.ToString(), refreshExpiry);

        return (accessToken, refreshToken);
    }

    private string GenerateAccessToken(User user)
    {
        var jwtSettings = _configuration.GetSection("Authentication:Jwt");
        var key = Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]);
        
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim("displayName", user.DisplayName ?? ""),
            new Claim("role", user.Role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(key), 
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1), // 1小时有效
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GenerateRefreshToken(User user)
    {
        var jwtSettings = _configuration.GetSection("Authentication:Jwt");
        var key = Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]);
        
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("type", "refresh")
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(key), 
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7), // 7天有效
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }

    private bool VerifyPassword(string password, string passwordHash)
    {
        var hash = HashPassword(password);
        return hash == passwordHash;
    }

    private string GetTokenId(string token)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            return jwtToken.Id;
        }
        catch
        {
            return "";
        }
    }

    private DateTime GetTokenExpiry(string token)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            return jwtToken.ValidTo;
        }
        catch
        {
            return DateTime.UtcNow;
        }
    }

    private async Task InvalidateUserTokensAsync(int userId)
    {
        // 这里可以扩展为存储用户的所有有效token，然后批量失效
        // 简化实现：在需要的时候处理
        await Task.CompletedTask;
    }

    private async Task LogLoginAsync(int userId, bool success)
    {
        try
        {
            var log = new AuditLog
            {
                UserId = userId,
                Action = success ? "login_success" : "login_failed",
                EntityType = "User",
                EntityId = userId,
                Timestamp = DateTime.UtcNow
            };

            _context.AuditLogs.Add(log);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "记录登录日志失败");
        }
    }

    private async Task LogRegistrationAsync(int userId)
    {
        try
        {
            var log = new AuditLog
            {
                UserId = userId,
                Action = "register",
                EntityType = "User",
                EntityId = userId,
                Timestamp = DateTime.UtcNow
            };

            _context.AuditLogs.Add(log);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "记录注册日志失败");
        }
    }

    private async Task LogPasswordChangeAsync(int userId)
    {
        try
        {
            var log = new AuditLog
            {
                UserId = userId,
                Action = "change_password",
                EntityType = "User",
                EntityId = userId,
                Timestamp = DateTime.UtcNow
            };

            _context.AuditLogs.Add(log);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "记录密码修改日志失败");
        }
    }

    private async Task LogProfileUpdateAsync(int userId, string oldValues, string newValues)
    {
        try
        {
            var log = new AuditLog
            {
                UserId = userId,
                Action = "update_profile",
                EntityType = "User",
                EntityId = userId,
                OldValues = oldValues,
                NewValues = newValues,
                Timestamp = DateTime.UtcNow
            };

            _context.AuditLogs.Add(log);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "记录资料修改日志失败");
        }
    }
}

// DTOs
public class LoginRequest
{
    [Required]
    public string Username { get; set; }
    
    [Required]
    public string Password { get; set; }
}

public class RegisterRequest
{
    [Required]
    [MinLength(3)]
    public string Username { get; set; }
    
    [Required]
    [EmailAddress]
    public string Email { get; set; }
    
    [Required]
    [MinLength(6)]
    public string Password { get; set; }
    
    public string DisplayName { get; set; }
}

public class ChangePasswordRequest
{
    [Required]
    public string OldPassword { get; set; }
    
    [Required]
    [MinLength(6)]
    public string NewPassword { get; set; }
    
    [Required]
    [Compare("NewPassword")]
    public string ConfirmPassword { get; set; }
}

public class UpdateProfileRequest
{
    public string DisplayName { get; set; }
    
    [EmailAddress]
    public string Email { get; set; }
}

public class AuthResponse
{
    public bool Success { get; set; }
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
    public int ExpiresIn { get; set; }
    public UserProfile User { get; set; }
    public string Message { get; set; }
}

public class UserProfile
{
    public int UserId { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string DisplayName { get; set; }
    public string Role { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLogin { get; set; }
}