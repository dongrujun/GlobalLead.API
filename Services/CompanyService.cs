using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Linq.Dynamic.Core;

public interface ICompanyService
{
    Task<PaginatedResult<Company>> SearchCompaniesAsync(CompanySearchRequest request);
    Task<Company> GetCompanyByIdAsync(int id);
    Task<Company> CreateCompanyAsync(CreateCompanyRequest request, int userId);
    Task<Company> UpdateCompanyAsync(int id, UpdateCompanyRequest request, int userId);
    Task<bool> DeleteCompanyAsync(int id, int userId);
    Task<List<Company>> GetSimilarCompaniesAsync(int companyId, int limit = 10);
    Task<List<string>> GetCountriesAsync();
    Task<List<string>> GetIndustriesAsync();
    Task<CompanyStats> GetCompanyStatsAsync();
    Task<List<Company>> BatchUpdateAsync(List<BatchCompanyUpdate> updates, int userId);
}

public class CompanyService : ICompanyService
{
    private readonly AppDbContext _context;
    private readonly ILogger<CompanyService> _logger;
    private readonly IAuditService _auditService;
    private readonly ICacheService _cacheService;

    public CompanyService(
        AppDbContext context,
        ILogger<CompanyService> logger,
        IAuditService auditService,
        ICacheService cacheService)
    {
        _context = context;
        _logger = logger;
        _auditService = auditService;
        _cacheService = cacheService;
    }

    public async Task<PaginatedResult<Company>> SearchCompaniesAsync(CompanySearchRequest request)
    {
        try
        {
            // 检查缓存
            var cacheKey = $"search_{JsonSerializer.Serialize(request)}";
            var cachedResult = await _cacheService.GetAsync<PaginatedResult<Company>>(cacheKey);
            
            if (cachedResult != null)
            {
                _logger.LogInformation("从缓存获取搜索结果");
                return cachedResult;
            }

            var query = _context.Companies.AsQueryable();

            // 关键字搜索
            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                var keyword = request.Keyword.Trim();
                
                // 使用全文搜索或LIKE搜索
                if (request.UseFullTextSearch)
                {
                    // 全文搜索
                    query = query.Where(c => 
                        EF.Functions.Contains(c.CompanyName, keyword) ||
                        EF.Functions.Contains(c.MainProducts, keyword) ||
                        EF.Functions.Contains(c.Description, keyword));
                }
                else
                {
                    // LIKE搜索
                    query = query.Where(c => 
                        c.CompanyName.Contains(keyword) ||
                        c.MainProducts.Contains(keyword) ||
                        c.Description.Contains(keyword));
                }
            }

            // 国家筛选
            if (!string.IsNullOrWhiteSpace(request.Country))
            {
                query = query.Where(c => c.Country == request.Country);
            }

            // 行业筛选
            if (!string.IsNullOrWhiteSpace(request.Industry))
            {
                query = query.Where(c => c.Industry == request.Industry);
            }

            // 城市筛选
            if (!string.IsNullOrWhiteSpace(request.City))
            {
                query = query.Where(c => c.City == request.City);
            }

            // 验证状态筛选
            if (request.IsVerified.HasValue)
            {
                query = query.Where(c => c.IsVerified == request.IsVerified.Value);
            }

            // 日期范围筛选
            if (request.CreatedFrom.HasValue)
            {
                query = query.Where(c => c.CreatedAt >= request.CreatedFrom.Value);
            }

            if (request.CreatedTo.HasValue)
            {
                query = query.Where(c => c.CreatedAt <= request.CreatedTo.Value);
            }

            // 排序
            if (!string.IsNullOrWhiteSpace(request.SortBy))
            {
                var sortDirection = request.SortDescending ? "desc" : "asc";
                query = query.OrderBy($"{request.SortBy} {sortDirection}");
            }
            else
            {
                query = query.OrderByDescending(c => c.CreatedAt);
            }

            // 获取总数
            var totalCount = await query.CountAsync();

            // 分页
            var companies = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Include(c => c.Contacts.Take(5)) // 只加载前5个联系人
                .AsNoTracking()
                .ToListAsync();

            var result = new PaginatedResult<Company>
            {
                Items = companies,
                TotalCount = totalCount,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize)
            };

            // 缓存结果（1小时）
            await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromHours(1));

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "搜索企业失败");
            throw new ApiException("搜索企业失败", ex);
        }
    }

    public async Task<Company> GetCompanyByIdAsync(int id)
    {
        try
        {
            var company = await _context.Companies
                .Include(c => c.Contacts)
                .Include(c => c.AIAnalyses.OrderByDescending(a => a.CreatedAt).Take(5))
                .FirstOrDefaultAsync(c => c.CompanyId == id);

            if (company == null)
            {
                throw new NotFoundException($"企业ID {id} 不存在");
            }

            return company;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取企业详情失败");
            throw;
        }
    }

    public async Task<Company> CreateCompanyAsync(CreateCompanyRequest request, int userId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        
        try
        {
            // 检查企业名称是否已存在
            var existingCompany = await _context.Companies
                .FirstOrDefaultAsync(c => c.CompanyName == request.CompanyName);
            
            if (existingCompany != null)
            {
                throw new BadRequestException($"企业名称 '{request.CompanyName}' 已存在");
            }

            var company = new Company
            {
                CompanyName = request.CompanyName,
                Country = request.Country,
                City = request.City,
                Industry = request.Industry,
                Website = request.Website,
                Email = request.Email,
                Phone = request.Phone,
                MainProducts = request.MainProducts,
                Description = request.Description,
                Source = request.Source ?? "manual",
                IsVerified = request.IsVerified ?? false,
                CreatedAt = DateTime.UtcNow
            };

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            // 添加联系人
            if (request.Contacts != null && request.Contacts.Any())
            {
                var contacts = request.Contacts.Select(c => new Contact
                {
                    CompanyId = company.CompanyId,
                    FullName = c.FullName,
                    Position = c.Position,
                    Email = c.Email,
                    Phone = c.Phone,
                    Department = c.Department,
                    IsPrimary = c.IsPrimary ?? false,
                    CreatedAt = DateTime.UtcNow
                }).ToList();

                _context.Contacts.AddRange(contacts);
                await _context.SaveChangesAsync();
            }

            // 记录审计日志
            await _auditService.LogAsync(new AuditLogEntry
            {
                UserId = userId,
                Action = "create",
                EntityType = "Company",
                EntityId = company.CompanyId,
                NewValues = JsonSerializer.Serialize(company),
                Timestamp = DateTime.UtcNow
            });

            await transaction.CommitAsync();

            // 清除相关缓存
            await _cacheService.RemoveByPatternAsync("search_*");
            await _cacheService.RemoveAsync("company_stats");

            return company;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "创建企业失败");
            throw new ApiException("创建企业失败", ex);
        }
    }

    public async Task<Company> UpdateCompanyAsync(int id, UpdateCompanyRequest request, int userId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        
        try
        {
            var company = await _context.Companies
                .Include(c => c.Contacts)
                .FirstOrDefaultAsync(c => c.CompanyId == id);

            if (company == null)
            {
                throw new NotFoundException($"企业ID {id} 不存在");
            }

            // 保存旧值用于审计
            var oldValues = JsonSerializer.Serialize(company);

            // 更新企业信息
            if (!string.IsNullOrWhiteSpace(request.CompanyName) && request.CompanyName != company.CompanyName)
            {
                // 检查新名称是否已存在
                var existingCompany = await _context.Companies
                    .FirstOrDefaultAsync(c => c.CompanyName == request.CompanyName && c.CompanyId != id);
                
                if (existingCompany != null)
                {
                    throw new BadRequestException($"企业名称 '{request.CompanyName}' 已存在");
                }
                
                company.CompanyName = request.CompanyName;
            }

            company.Country = request.Country ?? company.Country;
            company.City = request.City ?? company.City;
            company.Industry = request.Industry ?? company.Industry;
            company.Website = request.Website ?? company.Website;
            company.Email = request.Email ?? company.Email;
            company.Phone = request.Phone ?? company.Phone;
            company.MainProducts = request.MainProducts ?? company.MainProducts;
            company.Description = request.Description ?? company.Description;
            
            if (request.IsVerified.HasValue)
            {
                company.IsVerified = request.IsVerified.Value;
            }

            company.UpdatedAt = DateTime.UtcNow;

            // 更新联系人
            if (request.Contacts != null)
            {
                // 删除现有联系人
                if (request.ReplaceContacts)
                {
                    _context.Contacts.RemoveRange(company.Contacts);
                }

                // 添加新联系人
                var contacts = request.Contacts.Select(c => new Contact
                {
                    CompanyId = company.CompanyId,
                    FullName = c.FullName,
                    Position = c.Position,
                    Email = c.Email,
                    Phone = c.Phone,
                    Department = c.Department,
                    IsPrimary = c.IsPrimary ?? false,
                    CreatedAt = DateTime.UtcNow
                }).ToList();

                _context.Contacts.AddRange(contacts);
            }

            await _context.SaveChangesAsync();

            // 记录审计日志
            await _auditService.LogAsync(new AuditLogEntry
            {
                UserId = userId,
                Action = "update",
                EntityType = "Company",
                EntityId = company.CompanyId,
                OldValues = oldValues,
                NewValues = JsonSerializer.Serialize(company),
                Timestamp = DateTime.UtcNow
            });

            await transaction.CommitAsync();

            // 清除相关缓存
            await _cacheService.RemoveByPatternAsync("search_*");
            await _cacheService.RemoveAsync($"company_{id}");
            await _cacheService.RemoveAsync("company_stats");

            return company;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "更新企业失败");
            throw new ApiException("更新企业失败", ex);
        }
    }

    public async Task<bool> DeleteCompanyAsync(int id, int userId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        
        try
        {
            var company = await _context.Companies
                .Include(c => c.Contacts)
                .Include(c => c.AIAnalyses)
                .FirstOrDefaultAsync(c => c.CompanyId == id);

            if (company == null)
            {
                throw new NotFoundException($"企业ID {id} 不存在");
            }

            // 保存旧值用于审计
            var oldValues = JsonSerializer.Serialize(company);

            // 删除企业及其关联数据
            _context.Companies.Remove(company);
            await _context.SaveChangesAsync();

            // 记录审计日志
            await _auditService.LogAsync(new AuditLogEntry
            {
                UserId = userId,
                Action = "delete",
                EntityType = "Company",
                EntityId = id,
                OldValues = oldValues,
                Timestamp = DateTime.UtcNow
            });

            await transaction.CommitAsync();

            // 清除相关缓存
            await _cacheService.RemoveByPatternAsync("search_*");
            await _cacheService.RemoveAsync($"company_{id}");
            await _cacheService.RemoveAsync("company_stats");

            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "删除企业失败");
            throw new ApiException("删除企业失败", ex);
        }
    }

    public async Task<List<Company>> GetSimilarCompaniesAsync(int companyId, int limit = 10)
    {
        try
        {
            var company = await _context.Companies
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CompanyId == companyId);

            if (company == null)
            {
                throw new NotFoundException($"企业ID {companyId} 不存在");
            }

            var cacheKey = $"similar_companies_{companyId}_{limit}";
            var cachedResult = await _cacheService.GetAsync<List<Company>>(cacheKey);
            
            if (cachedResult != null)
            {
                return cachedResult;
            }

            // 基于行业、国家和产品的相似度搜索
            var similarCompanies = await _context.Companies
                .Where(c => c.CompanyId != companyId)
                .Where(c => c.Industry == company.Industry || 
                           c.Country == company.Country ||
                           c.MainProducts.Contains(company.MainProducts) ||
                           company.MainProducts.Contains(c.MainProducts))
                .OrderByDescending(c => 
                    (c.Industry == company.Industry ? 3 : 0) +
                    (c.Country == company.Country ? 2 : 0) +
                    (c.MainProducts.Contains(company.MainProducts) || 
                     company.MainProducts.Contains(c.MainProducts) ? 1 : 0))
                .Take(limit)
                .AsNoTracking()
                .ToListAsync();

            // 缓存结果（30分钟）
            await _cacheService.SetAsync(cacheKey, similarCompanies, TimeSpan.FromMinutes(30));

            return similarCompanies;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取相似企业失败");
            throw new ApiException("获取相似企业失败", ex);
        }
    }

    public async Task<List<string>> GetCountriesAsync()
    {
        try
        {
            var cacheKey = "countries_list";
            var cachedResult = await _cacheService.GetAsync<List<string>>(cacheKey);
            
            if (cachedResult != null)
            {
                return cachedResult;
            }

            var countries = await _context.Companies
                .Where(c => !string.IsNullOrEmpty(c.Country))
                .Select(c => c.Country)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            // 缓存结果（1小时）
            await _cacheService.SetAsync(cacheKey, countries, TimeSpan.FromHours(1));

            return countries;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取国家列表失败");
            throw new ApiException("获取国家列表失败", ex);
        }
    }

    public async Task<List<string>> GetIndustriesAsync()
    {
        try
        {
            var cacheKey = "industries_list";
            var cachedResult = await _cacheService.GetAsync<List<string>>(cacheKey);
            
            if (cachedResult != null)
            {
                return cachedResult;
            }

            var industries = await _context.Companies
                .Where(c => !string.IsNullOrEmpty(c.Industry))
                .Select(c => c.Industry)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            // 缓存结果（1小时）
            await _cacheService.SetAsync(cacheKey, industries, TimeSpan.FromHours(1));

            return industries;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取行业列表失败");
            throw new ApiException("获取行业列表失败", ex);
        }
    }

    public async Task<CompanyStats> GetCompanyStatsAsync()
    {
        try
        {
            var cacheKey = "company_stats";
            var cachedResult = await _cacheService.GetAsync<CompanyStats>(cacheKey);
            
            if (cachedResult != null)
            {
                return cachedResult;
            }

            var totalCompanies = await _context.Companies.CountAsync();
            var verifiedCompanies = await _context.Companies.CountAsync(c => c.IsVerified);
            var countriesCount = await _context.Companies
                .Where(c => !string.IsNullOrEmpty(c.Country))
                .Select(c => c.Country)
                .Distinct()
                .CountAsync();
            var industriesCount = await _context.Companies
                .Where(c => !string.IsNullOrEmpty(c.Industry))
                .Select(c => c.Industry)
                .Distinct()
                .CountAsync();
            
            // 最近7天新增企业
            var sevenDaysAgo = DateTime.UtcNow.AddDays(-7);
            var recentCompanies = await _context.Companies
                .CountAsync(c => c.CreatedAt >= sevenDaysAgo);

            // 按行业统计
            var industryStats = await _context.Companies
                .Where(c => !string.IsNullOrEmpty(c.Industry))
                .GroupBy(c => c.Industry)
                .Select(g => new IndustryStat
                {
                    Industry = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(s => s.Count)
                .Take(10)
                .ToListAsync();

            // 按国家统计
            var countryStats = await _context.Companies
                .Where(c => !string.IsNullOrEmpty(c.Country))
                .GroupBy(c => c.Country)
                .Select(g => new CountryStat
                {
                    Country = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(s => s.Count)
                .Take(10)
                .ToListAsync();

            var stats = new CompanyStats
            {
                TotalCompanies = totalCompanies,
                VerifiedCompanies = verifiedCompanies,
                CountriesCount = countriesCount,
                IndustriesCount = industriesCount,
                RecentCompanies = recentCompanies,
                IndustryStats = industryStats,
                CountryStats = countryStats,
                LastUpdated = DateTime.UtcNow
            };

            // 缓存结果（5分钟）
            await _cacheService.SetAsync(cacheKey, stats, TimeSpan.FromMinutes(5));

            return stats;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取企业统计失败");
            throw new ApiException("获取企业统计失败", ex);
        }
    }

    public async Task<List<Company>> BatchUpdateAsync(List<BatchCompanyUpdate> updates, int userId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        
        try
        {
            var companyIds = updates.Select(u => u.CompanyId).Distinct().ToList();
            var companies = await _context.Companies
                .Where(c => companyIds.Contains(c.CompanyId))
                .ToListAsync();

            if (companies.Count != companyIds.Count)
            {
                var missingIds = companyIds.Except(companies.Select(c => c.CompanyId)).ToList();
                throw new NotFoundException($"以下企业ID不存在: {string.Join(", ", missingIds)}");
            }

            var results = new List<Company>();
            var auditEntries = new List<AuditLogEntry>();

            foreach (var update in updates)
            {
                var company = companies.First(c => c.CompanyId == update.CompanyId);
                var oldValues = JsonSerializer.Serialize(company);

                // 更新字段
                if (!string.IsNullOrWhiteSpace(update.CompanyName))
                {
                    company.CompanyName = update.CompanyName;
                }
                if (!string.IsNullOrWhiteSpace(update.Country))
                {
                    company.Country = update.Country;
                }
                if (!string.IsNullOrWhiteSpace(update.Industry))
                {
                    company.Industry = update.Industry;
                }
                if (update.IsVerified.HasValue)
                {
                    company.IsVerified = update.IsVerified.Value;
                }

                company.UpdatedAt = DateTime.UtcNow;
                results.Add(company);

                // 准备审计日志
                auditEntries.Add(new AuditLogEntry
                {
                    UserId = userId,
                    Action = "batch_update",
                    EntityType = "Company",
                    EntityId = company.CompanyId,
                    OldValues = oldValues,
                    NewValues = JsonSerializer.Serialize(company),
                    Timestamp = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();

            // 批量记录审计日志
            await _auditService.LogBatchAsync(auditEntries);

            await transaction.CommitAsync();

            // 清除相关缓存
            await _cacheService.RemoveByPatternAsync("search_*");
            await _cacheService.RemoveAsync("company_stats");
            foreach (var companyId in companyIds)
            {
                await _cacheService.RemoveAsync($"company_{companyId}");
            }

            return results;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "批量更新企业失败");
            throw new ApiException("批量更新企业失败", ex);
        }
    }
}

// DTOs
public class CompanySearchRequest
{
    public string Keyword { get; set; }
    public string Country { get; set; }
    public string Industry { get; set; }
    public string City { get; set; }
    public bool? IsVerified { get; set; }
    public DateTime? CreatedFrom { get; set; }
    public DateTime? CreatedTo { get; set; }
    public string SortBy { get; set; } = "CreatedAt";
    public bool SortDescending { get; set; } = true;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public bool UseFullTextSearch { get; set; } = true;
}

public class CreateCompanyRequest
{
    [Required]
    public string CompanyName { get; set; }
    
    public string Country { get; set; }
    public string City { get; set; }
    public string Industry { get; set; }
    
    [Url]
    public string Website { get; set; }
    
    [EmailAddress]
    public string Email { get; set; }
    public string Phone { get; set; }
    
    [Required]
    public string MainProducts { get; set; }
    public string Description { get; set; }
    public string Source { get; set; }
    public bool? IsVerified { get; set; }
    public List<CreateContactRequest> Contacts { get; set; }
}

public class UpdateCompanyRequest
{
    public string CompanyName { get; set; }
    public string Country { get; set; }
    public string City { get; set; }
    public string Industry { get; set; }
    
    [Url]
    public string Website { get; set; }
    
    [EmailAddress]
    public string Email { get; set; }
    public string Phone { get; set; }
    public string MainProducts { get; set; }
    public string Description { get; set; }
    public bool? IsVerified { get; set; }
    public List<CreateContactRequest> Contacts { get; set; }
    public bool ReplaceContacts { get; set; } = false;
}

public class CreateContactRequest
{
    public string FullName { get; set; }
    public string Position { get; set; }
    
    [EmailAddress]
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Department { get; set; }
    public bool? IsPrimary { get; set; }
}

public class BatchCompanyUpdate
{
    [Required]
    public int CompanyId { get; set; }
    public string CompanyName { get; set; }
    public string Country { get; set; }
    public string Industry { get; set; }
    public bool? IsVerified { get; set; }
}

// 结果类
public class PaginatedResult<T>
{
    public List<T> Items { get; set; }
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}

public class CompanyStats
{
    public int TotalCompanies { get; set; }
    public int VerifiedCompanies { get; set; }
    public int CountriesCount { get; set; }
    public int IndustriesCount { get; set; }
    public int RecentCompanies { get; set; }
    public List<IndustryStat> IndustryStats { get; set; }
    public List<CountryStat> CountryStats { get; set; }
    public DateTime LastUpdated { get; set; }
}

public class IndustryStat
{
    public string Industry { get; set; }
    public int Count { get; set; }
}

public class CountryStat
{
    public string Country { get; set; }
    public int Count { get; set; }
}

// 自定义异常
public class ApiException : Exception
{
    public int StatusCode { get; set; } = 500;

    public ApiException(string message) : base(message) { }
    public ApiException(string message, Exception innerException) : base(message, innerException) { }
    public ApiException(string message, int statusCode) : base(message) 
    {
        StatusCode = statusCode;
    }
}

public class NotFoundException : ApiException
{
    public NotFoundException(string message) : base(message, 404) { }
}

public class BadRequestException : ApiException
{
    public BadRequestException(string message) : base(message, 400) { }
}