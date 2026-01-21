using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize]
public class CompaniesController : ControllerBase
{
    private readonly ICompanyService _companyService;
    private readonly IAIService _aiService;
    private readonly ILogger<CompaniesController> _logger;

    public CompaniesController(
        ICompanyService companyService,
        IAIService aiService,
        ILogger<CompaniesController> logger)
    {
        _companyService = companyService;
        _aiService = aiService;
        _logger = logger;
    }

    /// <summary>
    /// 搜索企业
    /// </summary>
    [HttpGet("search")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<PaginatedResult<Company>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Search([FromQuery] CompanySearchRequest request)
    {
        try
        {
            if (request.PageSize > 100)
            {
                return BadRequest(new ApiResponse("每页最多显示100条记录"));
            }

            var result = await _companyService.SearchCompaniesAsync(request);
            
            _logger.LogInformation("搜索企业，关键词: {Keyword}, 结果数: {Count}", 
                request.Keyword, result.TotalCount);
            
            return Ok(new ApiResponse<PaginatedResult<Company>>
            {
                Success = true,
                Data = result,
                Message = "搜索成功"
            });
        }
        catch (ApiException ex)
        {
            _logger.LogWarning(ex, "搜索企业API异常");
            return StatusCode(ex.StatusCode, new ApiResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "搜索企业失败");
            return StatusCode(500, new ApiResponse("服务器内部错误"));
        }
    }

    /// <summary>
    /// 获取企业详情
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ApiResponse<Company>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCompany(int id)
    {
        try
        {
            var company = await _companyService.GetCompanyByIdAsync(id);
            
            if (company == null)
            {
                return NotFound(new ApiResponse($"企业ID {id} 不存在"));
            }
            
            return Ok(new ApiResponse<Company>
            {
                Success = true,
                Data = company,
                Message = "获取成功"
            });
        }
        catch (NotFoundException ex)
        {
            return NotFound(new ApiResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取企业详情失败，ID: {Id}", id);
            return StatusCode(500, new ApiResponse("获取企业详情失败"));
        }
    }

    /// <summary>
    /// 创建新企业
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "admin,user")]
    [ProducesResponseType(typeof(ApiResponse<Company>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCompany([FromBody] CreateCompanyRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                
                return BadRequest(new ApiResponse("参数验证失败", errors));
            }

            var userId = GetCurrentUserId();
            var company = await _companyService.CreateCompanyAsync(request, userId);
            
            _logger.LogInformation("用户 {UserId} 创建企业: {CompanyName}", 
                userId, company.CompanyName);
            
            return CreatedAtAction(nameof(GetCompany), new { id = company.CompanyId }, 
                new ApiResponse<Company>
                {
                    Success = true,
                    Data = company,
                    Message = "企业创建成功"
                });
        }
        catch (BadRequestException ex)
        {
            return BadRequest(new ApiResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建企业失败");
            return StatusCode(500, new ApiResponse("创建企业失败"));
        }
    }

    /// <summary>
    /// 更新企业信息
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "admin,user")]
    [ProducesResponseType(typeof(ApiResponse<Company>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCompany(int id, [FromBody] UpdateCompanyRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                
                return BadRequest(new ApiResponse("参数验证失败", errors));
            }

            var userId = GetCurrentUserId();
            var company = await _companyService.UpdateCompanyAsync(id, request, userId);
            
            _logger.LogInformation("用户 {UserId} 更新企业: {CompanyId}", 
                userId, id);
            
            return Ok(new ApiResponse<Company>
            {
                Success = true,
                Data = company,
                Message = "企业更新成功"
            });
        }
        catch (NotFoundException ex)
        {
            return NotFound(new ApiResponse(ex.Message));
        }
        catch (BadRequestException ex)
        {
            return BadRequest(new ApiResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新企业失败，ID: {Id}", id);
            return StatusCode(500, new ApiResponse("更新企业失败"));
        }
    }

    /// <summary>
    /// 删除企业
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCompany(int id)
    {
        try
        {
            var userId = GetCurrentUserId();
            var result = await _companyService.DeleteCompanyAsync(id, userId);
            
            if (!result)
            {
                return NotFound(new ApiResponse($"企业ID {id} 不存在"));
            }
            
            _logger.LogInformation("用户 {UserId} 删除企业: {CompanyId}", 
                userId, id);
            
            return Ok(new ApiResponse
            {
                Success = true,
                Message = "企业删除成功"
            });
        }
        catch (NotFoundException ex)
        {
            return NotFound(new ApiResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除企业失败，ID: {Id}", id);
            return StatusCode(500, new ApiResponse("删除企业失败"));
        }
    }

    /// <summary>
    /// 获取相似企业
    /// </summary>
    [HttpGet("{id}/similar")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<List<Company>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSimilarCompanies(int id, [FromQuery] int limit = 10)
    {
        try
        {
            if (limit > 50)
            {
                limit = 50; // 限制最大数量
            }

            var similarCompanies = await _companyService.GetSimilarCompaniesAsync(id, limit);
            
            return Ok(new ApiResponse<List<Company>>
            {
                Success = true,
                Data = similarCompanies,
                Message = "获取成功"
            });
        }
        catch (NotFoundException ex)
        {
            return NotFound(new ApiResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取相似企业失败，ID: {Id}", id);
            return StatusCode(500, new ApiResponse("获取相似企业失败"));
        }
    }

    /// <summary>
    /// AI分析企业
    /// </summary>
    [HttpPost("{id}/analyze")]
    [Authorize(Roles = "admin,user")]
    [ProducesResponseType(typeof(ApiResponse<AIAnalysisResult>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AnalyzeCompany(int id, [FromQuery] string type = "comprehensive")
    {
        try
        {
            var validTypes = new[] { "comprehensive", "industry", "market", "financial" };
            if (!validTypes.Contains(type))
            {
                type = "comprehensive";
            }

            var result = await _aiService.AnalyzeCompanyAsync(id, type);
            
            _logger.LogInformation("AI分析企业，ID: {Id}, 类型: {Type}", id, type);
            
            return Ok(new ApiResponse<AIAnalysisResult>
            {
                Success = true,
                Data = result,
                Message = "AI分析完成"
            });
        }
        catch (NotFoundException ex)
        {
            return NotFound(new ApiResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AI分析企业失败，ID: {Id}", id);
            return StatusCode(500, new ApiResponse("AI分析失败"));
        }
    }

    /// <summary>
    /// 获取国家列表
    /// </summary>
    [HttpGet("countries")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<List<string>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCountries()
    {
        try
        {
            var countries = await _companyService.GetCountriesAsync();
            
            return Ok(new ApiResponse<List<string>>
            {
                Success = true,
                Data = countries,
                Message = "获取成功"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取国家列表失败");
            return StatusCode(500, new ApiResponse("获取国家列表失败"));
        }
    }

    /// <summary>
    /// 获取行业列表
    /// </summary>
    [HttpGet("industries")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<List<string>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetIndustries()
    {
        try
        {
            var industries = await _companyService.GetIndustriesAsync();
            
            return Ok(new ApiResponse<List<string>>
            {
                Success = true,
                Data = industries,
                Message = "获取成功"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取行业列表失败");
            return StatusCode(500, new ApiResponse("获取行业列表失败"));
        }
    }

    /// <summary>
    /// 获取企业统计信息
    /// </summary>
    [HttpGet("stats")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<CompanyStats>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStats()
    {
        try
        {
            var stats = await _companyService.GetCompanyStatsAsync();
            
            return Ok(new ApiResponse<CompanyStats>
            {
                Success = true,
                Data = stats,
                Message = "获取成功"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取企业统计失败");
            return StatusCode(500, new ApiResponse("获取企业统计失败"));
        }
    }

    /// <summary>
    /// 批量更新企业
    /// </summary>
    [HttpPost("batch-update")]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(typeof(ApiResponse<List<Company>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> BatchUpdate([FromBody] List<BatchCompanyUpdate> updates)
    {
        try
        {
            if (updates == null || !updates.Any())
            {
                return BadRequest(new ApiResponse("更新列表不能为空"));
            }

            if (updates.Count > 100)
            {
                return BadRequest(new ApiResponse("批量更新最多支持100条记录"));
            }

            var userId = GetCurrentUserId();
            var companies = await _companyService.BatchUpdateAsync(updates, userId);
            
            _logger.LogInformation("用户 {UserId} 批量更新 {Count} 家企业", 
                userId, updates.Count);
            
            return Ok(new ApiResponse<List<Company>>
            {
                Success = true,
                Data = companies,
                Message = $"成功更新 {companies.Count} 家企业"
            });
        }
        catch (NotFoundException ex)
        {
            return NotFound(new ApiResponse(ex.Message));
        }
        catch (BadRequestException ex)
        {
            return BadRequest(new ApiResponse(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "批量更新企业失败");
            return StatusCode(500, new ApiResponse("批量更新企业失败"));
        }
    }

    /// <summary>
    /// 导出企业数据
    /// </summary>
    [HttpPost("export")]
    [Authorize(Roles = "admin,user")]
    [ProducesResponseType(typeof(ApiResponse<ExportJobResponse>), StatusCodes.Status202Accepted)]
    public async Task<IActionResult> ExportCompanies([FromBody] ExportRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            
            // 这里应该触发一个后台导出任务
            // 实际实现中，应该使用队列或后台服务
            
            var jobId = Guid.NewGuid().ToString();
            
            _logger.LogInformation("用户 {UserId} 请求导出企业数据，格式: {Format}", 
                userId, request.Format);
            
            var response = new ExportJobResponse
            {
                JobId = jobId,
                Status = "pending",
                Message = "导出任务已创建，请稍后查询状态",
                CreatedAt = DateTime.UtcNow
            };
            
            return Accepted(new ApiResponse<ExportJobResponse>
            {
                Success = true,
                Data = response,
                Message = "导出任务已创建"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建导出任务失败");
            return StatusCode(500, new ApiResponse("创建导出任务失败"));
        }
    }

    /// <summary>
    /// 验证企业邮箱
    /// </summary>
    [HttpPost("{id}/verify-email")]
    [Authorize(Roles = "admin")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> VerifyEmail(int id)
    {
        try
        {
            // 这里应该实现邮箱验证逻辑
            // 例如发送验证邮件或调用第三方验证服务
            
            _logger.LogInformation("验证企业邮箱，ID: {Id}", id);
            
            return Ok(new ApiResponse
            {
                Success = true,
                Message = "邮箱验证请求已发送"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "验证企业邮箱失败，ID: {Id}", id);
            return StatusCode(500, new ApiResponse("验证企业邮箱失败"));
        }
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "userId");
        if (userIdClaim != null && int.TryParse(userIdClaim.Value, out var userId))
        {
            return userId;
        }
        
        throw new UnauthorizedAccessException("用户ID未找到");
    }
}

// API响应模型
public class ApiResponse
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public object Errors { get; set; }

    public ApiResponse()
    {
        Success = true;
        Message = "操作成功";
    }

    public ApiResponse(string message, bool success = false)
    {
        Success = success;
        Message = message;
    }

    public ApiResponse(string message, object errors, bool success = false)
    {
        Success = success;
        Message = message;
        Errors = errors;
    }
}

public class ApiResponse<T> : ApiResponse
{
    public T Data { get; set; }

    public ApiResponse()
    {
        Success = true;
        Message = "操作成功";
    }

    public ApiResponse(T data)
    {
        Success = true;
        Message = "操作成功";
        Data = data;
    }

    public ApiResponse(T data, string message)
    {
        Success = true;
        Message = message;
        Data = data;
    }
}

// 导出相关模型
public class ExportRequest
{
    [Required]
    public string Format { get; set; } = "excel";
    
    public CompanySearchRequest Filters { get; set; }
    public List<string> Columns { get; set; }
}

public class ExportJobResponse
{
    public string JobId { get; set; }
    public string Status { get; set; }
    public string Message { get; set; }
    public string DownloadUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}