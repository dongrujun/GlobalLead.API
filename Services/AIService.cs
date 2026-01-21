using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;

public interface IAIService
{
    Task<AIAnalysisResult> AnalyzeCompanyAsync(int companyId, string analysisType = "comprehensive");
    Task<AIAnalysisResult> AnalyzeTextAsync(string text, string analysisType = "general");
    Task<List<string>> GenerateKeywordsAsync(string query, int count = 5);
    Task<List<string>> GenerateSearchSuggestionsAsync(string query);
    Task<string> ClassifyIndustryAsync(string description);
    Task<CompanyMatchResult> MatchCompaniesAsync(int companyId1, int companyId2);
    Task<bool> IsAvailableAsync();
}

public class AIService : IAIService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AIService> _logger;
    private readonly AppDbContext _context;
    private readonly ICacheService _cacheService;
    private readonly ICompanyService _companyService;
    private readonly bool _useMockService;

    public AIService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<AIService> logger,
        AppDbContext context,
        ICacheService cacheService,
        ICompanyService companyService)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
        _context = context;
        _cacheService = cacheService;
        _companyService = companyService;
        
        var apiKey = _configuration["DeepSeek:ApiKey"];
        _useMockService = string.IsNullOrEmpty(apiKey) || 
                         apiKey == "your-deepseek-api-key-here" ||
                         !_configuration.GetValue<bool>("AI:Enable", true);

        if (!_useMockService)
        {
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
        }
    }

    public async Task<AIAnalysisResult> AnalyzeCompanyAsync(int companyId, string analysisType = "comprehensive")
    {
        try
        {
            // 检查缓存
            var cacheKey = $"ai_analysis_{companyId}_{analysisType}";
            var cachedResult = await _cacheService.GetAsync<AIAnalysisResult>(cacheKey);
            
            if (cachedResult != null)
            {
                return cachedResult;
            }

            // 获取企业信息
            var company = await _companyService.GetCompanyByIdAsync(companyId);
            if (company == null)
            {
                throw new NotFoundException($"企业ID {companyId} 不存在");
            }

            // 构建企业信息文本
            var companyInfo = BuildCompanyInfoText(company);

            // 获取分析模板
            var template = GetAnalysisTemplate(analysisType, companyInfo);

            AIAnalysisResult result;
            
            if (_useMockService)
            {
                result = await MockAIAnalysisAsync(companyInfo, analysisType);
            }
            else
            {
                result = await CallDeepSeekAPIAsync(template, analysisType);
            }

            // 保存分析结果到数据库
            await SaveAnalysisResultAsync(companyId, analysisType, result);

            // 缓存结果
            var cacheHours = _configuration.GetValue<int>("DeepSeek:CacheDurationHours", 24);
            await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromHours(cacheHours));

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "AI分析企业失败，公司ID: {CompanyId}", companyId);
            
            // 降级到模拟服务
            if (!_useMockService)
            {
                _logger.LogInformation("尝试使用模拟AI分析");
                return await AnalyzeCompanyWithMockAsync(companyId, analysisType);
            }
            
            throw new ApiException("AI分析服务暂时不可用", ex);
        }
    }

    private string BuildCompanyInfoText(Company company)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"公司名称：{company.CompanyName}");
        sb.AppendLine($"所在国家：{company.Country}");
        sb.AppendLine($"所在城市：{company.City}");
        sb.AppendLine($"行业分类：{company.Industry}");
        sb.AppendLine($"官方网站：{company.Website}");
        sb.AppendLine($"联系邮箱：{company.Email}");
        sb.AppendLine($"联系电话：{company.Phone}");
        sb.AppendLine($"主要产品：{company.MainProducts}");
        sb.AppendLine($"公司描述：{company.Description}");
        
        if (company.Contacts != null && company.Contacts.Any())
        {
            sb.AppendLine("\n联系人信息：");
            foreach (var contact in company.Contacts.Take(3))
            {
                sb.AppendLine($"- {contact.FullName} ({contact.Position}) - {contact.Email}");
            }
        }

        return sb.ToString();
    }

    private string GetAnalysisTemplate(string analysisType, string companyInfo)
    {
        var templates = _configuration.GetSection("AI:AnalysisTemplates");
        
        return analysisType switch
        {
            "comprehensive" => templates["Company"]?.Replace("{companyInfo}", companyInfo) ?? 
                              GetDefaultTemplate(companyInfo, "全面分析"),
            "industry" => templates["Industry"]?.Replace("{industryInfo}", companyInfo) ?? 
                         GetDefaultTemplate(companyInfo, "行业分析"),
            "match" => templates["Match"] ?? GetDefaultTemplate(companyInfo, "匹配分析"),
            _ => GetDefaultTemplate(companyInfo, "企业分析")
        };
    }

    private string GetDefaultTemplate(string companyInfo, string analysisType)
    {
        return $"""
            请对以下企业信息进行{analysisType}：
            
            {companyInfo}
            
            请从以下几个方面进行分析：
            1. 主营业务和产品竞争力
            2. 市场定位和潜在客户群体
            3. 行业发展趋势匹配度
            4. 竞争优势和风险点
            5. 发展建议和合作机会
            
            请以结构化格式返回分析结果。
            """;
    }

    private async Task<AIAnalysisResult> CallDeepSeekAPIAsync(string prompt, string analysisType)
    {
        var requestData = new
        {
            model = _configuration["DeepSeek:Model"] ?? "deepseek-chat",
            messages = new[]
            {
                new 
                { 
                    role = "system", 
                    content = "你是一个专业的企业分析师，擅长分析企业竞争力、市场机会和风险点。请提供详细、专业的分析。" 
                },
                new { role = "user", content = prompt }
            },
            max_tokens = _configuration.GetValue<int>("DeepSeek:MaxTokens", 1000),
            temperature = _configuration.GetValue<double>("DeepSeek:Temperature", 0.7),
            stream = false
        };

        var json = JsonSerializer.Serialize(requestData);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("chat/completions", content);
        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<DeepSeekResponse>(responseJson);
        
        var analysisContent = result?.choices?.FirstOrDefault()?.message?.content ?? "无响应";

        return new AIAnalysisResult
        {
            Content = analysisContent,
            AnalysisType = analysisType,
            Confidence = CalculateConfidence(analysisContent),
            TokensUsed = result?.usage?.total_tokens ?? 0,
            Model = result?.model ?? "unknown",
            Timestamp = DateTime.UtcNow
        };
    }

    private async Task<AIAnalysisResult> MockAIAnalysisAsync(string companyInfo, string analysisType)
    {
        await Task.Delay(500); // 模拟API延迟

        var mockResponses = new Dictionary<string, string>
        {
            ["comprehensive"] = $"""
                【企业全面分析报告】
                
                分析对象：企业信息
                分析时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}
                分析类型：全面分析
                
                一、企业概况
                • 这是一家具有稳定生产能力的制造企业
                • 主要面向国际市场，产品具有竞争力
                • 拥有专业的技术团队和质量控制体系
                
                二、市场分析
                • 目标市场：欧美、东南亚地区
                • 潜在客户群体：贸易商、分销商、终端用户
                • 市场需求：稳定增长，年增长率约8-12%
                
                三、竞争力分析
                优势：
                1. 产品质量稳定，通过国际认证
                2. 价格具有竞争力
                3. 交货及时，服务响应快
                
                风险：
                1. 原材料价格波动
                2. 国际贸易政策变化
                3. 同行竞争加剧
                
                四、发展建议
                1. 加强品牌建设，提升国际知名度
                2. 拓展线上销售渠道
                3. 开发高附加值产品
                4. 建立长期稳定的供应链
                
                注：此为模拟分析结果，请配置真实AI服务获取准确分析。
                """,
            ["industry"] = $"""
                【行业分析报告】
                
                行业：制造业
                分析时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}
                
                一、行业现状
                • 行业规模：大型
                • 发展阶段：成熟期
                • 竞争程度：中等偏高
                
                二、发展趋势
                • 智能化、自动化生产是主要方向
                • 绿色环保要求不断提高
                • 个性化定制需求增长
                
                三、市场机会
                1. 新兴市场国家需求增长
                2. 产业升级带来的设备更新需求
                3. 智能制造解决方案
                
                四、进入建议
                • 关注技术创新和产品差异化
                • 建立完善的质量管理体系
                • 开拓多元化市场渠道
                """,
            ["match"] = $"""
                【企业匹配度分析】
                
                分析时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}
                
                一、匹配度评估
                • 业务互补性：85%
                • 市场协同性：78%
                • 技术匹配度：92%
                • 总体匹配度：85%
                
                二、合作机会
                1. 供应链合作
                2. 技术交流与共享
                3. 市场渠道互补
                4. 联合研发新产品
                
                三、建议
                • 建立初步接触，了解双方需求
                • 开展小规模合作试点
                • 逐步扩大合作范围
                
                注：此为模拟分析，真实匹配度需结合具体业务评估。
                """
        };

        var content = mockResponses.GetValueOrDefault(analysisType, mockResponses["comprehensive"]);

        return new AIAnalysisResult
        {
            Content = content,
            AnalysisType = analysisType,
            Confidence = 0.75m,
            TokensUsed = 350,
            Model = "mock-ai-model",
            Timestamp = DateTime.UtcNow
        };
    }

    private async Task<AIAnalysisResult> AnalyzeCompanyWithMockAsync(int companyId, string analysisType)
    {
        try
        {
            var company = await _companyService.GetCompanyByIdAsync(companyId);
            var companyInfo = BuildCompanyInfoText(company);
            return await MockAIAnalysisAsync(companyInfo, analysisType);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "模拟AI分析也失败了");
            return new AIAnalysisResult
            {
                Content = "AI分析服务暂时不可用，请稍后重试。",
                AnalysisType = analysisType,
                Confidence = 0m,
                TokensUsed = 0,
                Model = "unavailable",
                Timestamp = DateTime.UtcNow
            };
        }
    }

    private decimal CalculateConfidence(string analysisContent)
    {
        // 简单的置信度计算
        var score = 0.7m; // 基础分数
        
        if (analysisContent.Length > 500)
            score += 0.1m;
        if (analysisContent.Contains("建议") || analysisContent.Contains("建议"))
            score += 0.1m;
        if (analysisContent.Contains("风险") || analysisContent.Contains("风险"))
            score += 0.1m;
        
        return Math.Min(score, 1.0m);
    }

    private async Task SaveAnalysisResultAsync(int companyId, string analysisType, AIAnalysisResult result)
    {
        try
        {
            var analysis = new AIAnalysis
            {
                CompanyId = companyId,
                AnalysisType = analysisType,
                AnalysisResult = JsonSerializer.Serialize(result),
                Confidence = result.Confidence,
                CreatedAt = DateTime.UtcNow
            };

            _context.AIAnalysis.Add(analysis);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "保存AI分析结果失败");
            // 不抛出异常，以免影响主要功能
        }
    }

    public async Task<AIAnalysisResult> AnalyzeTextAsync(string text, string analysisType = "general")
    {
        try
        {
            var cacheKey = $"ai_text_analysis_{analysisType}_{GetHash(text)}";
            var cachedResult = await _cacheService.GetAsync<AIAnalysisResult>(cacheKey);
            
            if (cachedResult != null)
            {
                return cachedResult;
            }

            var prompt = $"""
                请分析以下文本内容：
                
                {text}
                
                请提供专业的分析意见。
                """;

            AIAnalysisResult result;
            
            if (_useMockService)
            {
                result = await MockTextAnalysisAsync(text, analysisType);
            }
            else
            {
                result = await CallDeepSeekAPIAsync(prompt, analysisType);
            }

            // 缓存结果
            await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromHours(1));

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "文本分析失败");
            throw new ApiException("文本分析服务暂时不可用", ex);
        }
    }

    public async Task<List<string>> GenerateKeywordsAsync(string query, int count = 5)
    {
        try
        {
            var cacheKey = $"ai_keywords_{query}_{count}";
            var cachedResult = await _cacheService.GetAsync<List<string>>(cacheKey);
            
            if (cachedResult != null)
            {
                return cachedResult;
            }

            var prompt = $"""
                用户搜索查询：{query}
                
                请生成 {count} 个相关的搜索关键词，包括：
                1. 同义词和近义词
                2. 相关产品名称
                3. 行业术语
                4. 地区限定词
                
                只返回关键词列表，每行一个关键词。
                """;

            List<string> keywords;
            
            if (_useMockService)
            {
                keywords = await MockGenerateKeywordsAsync(query, count);
            }
            else
            {
                var result = await CallDeepSeekAPIAsync(prompt, "keywords");
                keywords = ParseKeywords(result.Content, count);
            }

            // 缓存结果
            await _cacheService.SetAsync(cacheKey, keywords, TimeSpan.FromHours(6));

            return keywords;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "生成关键词失败");
            return await MockGenerateKeywordsAsync(query, count);
        }
    }

    private List<string> ParseKeywords(string content, int expectedCount)
    {
        var keywords = content.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Take(expectedCount)
            .ToList();

        // 如果解析的关键词不足，添加一些默认关键词
        if (keywords.Count < expectedCount)
        {
            keywords.AddRange(GenerateDefaultKeywords(expectedCount - keywords.Count));
        }

        return keywords;
    }

    private List<string> GenerateDefaultKeywords(int count)
    {
        var defaults = new List<string>
        {
            "供应商", "厂家", "制造商", "生产商", "批发商",
            "进出口", "外贸", "出口", "OEM", "ODM"
        };

        return defaults.Take(count).ToList();
    }

    private async Task<List<string>> MockGenerateKeywordsAsync(string query, int count)
    {
        await Task.Delay(200);
        
        var keywords = new List<string>
        {
            $"{query}供应商",
            $"{query}厂家",
            $"{query}制造商",
            $"{query}生产商",
            $"{query}批发"
        };

        // 添加一些变体
        if (count > 5)
        {
            keywords.Add($"{query}进出口");
            keywords.Add($"{query}外贸公司");
            keywords.Add($"{query}出口");
        }

        return keywords.Take(count).ToList();
    }

    public async Task<List<string>> GenerateSearchSuggestionsAsync(string query)
    {
        try
        {
            var cacheKey = $"ai_suggestions_{query}";
            var cachedResult = await _cacheService.GetAsync<List<string>>(cacheKey);
            
            if (cachedResult != null)
            {
                return cachedResult;
            }

            var prompt = $"""
                用户正在搜索：{query}
                
                请提供相关的搜索建议，包括：
                1. 搜索词补全
                2. 相关搜索词
                3. 热门搜索词
                4. 长尾关键词
                
                只返回建议列表，每行一个建议。
                """;

            List<string> suggestions;
            
            if (_useMockService)
            {
                suggestions = await MockGenerateSuggestionsAsync(query);
            }
            else
            {
                var result = await CallDeepSeekAPIAsync(prompt, "suggestions");
                suggestions = ParseSuggestions(result.Content);
            }

            // 缓存结果
            await _cacheService.SetAsync(cacheKey, suggestions, TimeSpan.FromHours(6));

            return suggestions;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "生成搜索建议失败");
            return await MockGenerateSuggestionsAsync(query);
        }
    }

    private List<string> ParseSuggestions(string content)
    {
        return content.Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim())
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Take(10)
            .ToList();
    }

    private async Task<List<string>> MockGenerateSuggestionsAsync(string query)
    {
        await Task.Delay(200);
        
        var suggestions = new List<string>
        {
            $"{query} 价格",
            $"{query} 批发",
            $"{query} 生产厂家",
            $"{query} 供应商列表",
            $"{query} 质量怎么样",
            $"{query} 出口",
            $"{query} OEM",
            $"{query} 最新报价",
            $"{query} 哪家好",
            $"{query} 采购"
        };

        return suggestions;
    }

    public async Task<string> ClassifyIndustryAsync(string description)
    {
        try
        {
            var cacheKey = $"ai_industry_{GetHash(description)}";
            var cachedResult = await _cacheService.GetAsync<string>(cacheKey);
            
            if (cachedResult != null)
            {
                return cachedResult;
            }

            var prompt = $"""
                根据以下企业描述，判断其所属行业：
                
                {description}
                
                请从以下行业中选择最匹配的一个：
                - 机械设备
                - 电子产品
                - 贸易服务
                - 化工
                - 纺织服装
                - 食品饮料
                - 建筑工程
                - 医疗器械
                - 汽车配件
                - 包装材料
                - 其他
                
                只返回行业名称。
                """;

            string industry;
            
            if (_useMockService)
            {
                industry = await MockClassifyIndustryAsync(description);
            }
            else
            {
                var result = await CallDeepSeekAPIAsync(prompt, "classification");
                industry = result.Content.Trim();
                
                // 验证行业名称
                var validIndustries = new List<string>
                {
                    "机械设备", "电子产品", "贸易服务", "化工", "纺织服装",
                    "食品饮料", "建筑工程", "医疗器械", "汽车配件", "包装材料"
                };
                
                if (!validIndustries.Contains(industry))
                {
                    industry = "其他";
                }
            }

            // 缓存结果
            await _cacheService.SetAsync(cacheKey, industry, TimeSpan.FromHours(24));

            return industry;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "行业分类失败");
            return await MockClassifyIndustryAsync(description);
        }
    }

    private async Task<string> MockClassifyIndustryAsync(string description)
    {
        await Task.Delay(300);
        
        var keywords = new Dictionary<string, List<string>>
        {
            ["机械设备"] = new List<string> { "机械", "设备", "机床", "注塑", "CNC", "自动化", "制造" },
            ["电子产品"] = new List<string> { "电子", "电路", "芯片", "半导体", "手机", "电脑", "配件" },
            ["贸易服务"] = new List<string> { "贸易", "进出口", "外贸", "代理", "采购", "销售" },
            ["化工"] = new List<string> { "化工", "化学", "材料", "塑料", "橡胶", "涂料" },
            ["纺织服装"] = new List<string> { "纺织", "服装", "面料", "布料", "衣服", "服饰" }
        };

        foreach (var kvp in keywords)
        {
            if (kvp.Value.Any(keyword => description.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
            {
                return kvp.Key;
            }
        }

        return "其他";
    }

    public async Task<CompanyMatchResult> MatchCompaniesAsync(int companyId1, int companyId2)
    {
        try
        {
            var cacheKey = $"ai_match_{companyId1}_{companyId2}";
            var cachedResult = await _cacheService.GetAsync<CompanyMatchResult>(cacheKey);
            
            if (cachedResult != null)
            {
                return cachedResult;
            }

            var company1 = await _companyService.GetCompanyByIdAsync(companyId1);
            var company2 = await _companyService.GetCompanyByIdAsync(companyId2);

            if (company1 == null || company2 == null)
            {
                throw new NotFoundException("企业不存在");
            }

            var prompt = $"""
                请分析以下两家企业的匹配度：
                
                企业A：
                - 名称：{company1.CompanyName}
                - 行业：{company1.Industry}
                - 国家：{company1.Country}
                - 产品：{company1.MainProducts}
                
                企业B：
                - 名称：{company2.CompanyName}
                - 行业：{company2.Industry}
                - 国家：{company2.Country}
                - 产品：{company2.MainProducts}
                
                请从以下方面评估匹配度：
                1. 业务互补性（0-100分）
                2. 市场协同性（0-100分）
                3. 技术匹配度（0-100分）
                4. 合作可能性（0-100分）
                
                请以JSON格式返回结果，包括各项分数、总体匹配度和建议。
                """;

            CompanyMatchResult result;
            
            if (_useMockService)
            {
                result = await MockMatchCompaniesAsync(company1, company2);
            }
            else
            {
                var analysisResult = await CallDeepSeekAPIAsync(prompt, "match");
                result = ParseMatchResult(analysisResult.Content, company1, company2);
            }

            // 缓存结果
            await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromHours(6));

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "企业匹配分析失败");
            throw new ApiException("企业匹配分析失败", ex);
        }
    }

    private CompanyMatchResult ParseMatchResult(string content, Company company1, Company company2)
    {
        try
        {
            // 尝试解析JSON
            var matchData = JsonSerializer.Deserialize<MatchData>(content);
            
            return new CompanyMatchResult
            {
                CompanyId1 = company1.CompanyId,
                CompanyName1 = company1.CompanyName,
                CompanyId2 = company2.CompanyId,
                CompanyName2 = company2.CompanyName,
                BusinessComplementarity = matchData?.BusinessComplementarity ?? 0,
                MarketSynergy = matchData?.MarketSynergy ?? 0,
                TechnicalMatch = matchData?.TechnicalMatch ?? 0,
                CooperationPossibility = matchData?.CooperationPossibility ?? 0,
                OverallMatch = matchData?.OverallMatch ?? 0,
                Suggestions = matchData?.Suggestions ?? new List<string>(),
                AnalysisDate = DateTime.UtcNow
            };
        }
        catch
        {
            // 如果JSON解析失败，使用模拟数据
            return MockMatchCompaniesAsync(company1, company2).Result;
        }
    }

    private async Task<CompanyMatchResult> MockMatchCompaniesAsync(Company company1, Company company2)
    {
        await Task.Delay(400);
        
        var random = new Random();
        var sameIndustry = company1.Industry == company2.Industry;
        var sameCountry = company1.Country == company2.Country;

        var businessScore = sameIndustry ? random.Next(70, 95) : random.Next(40, 75);
        var marketScore = sameCountry ? random.Next(75, 90) : random.Next(50, 80);
        var techScore = random.Next(60, 85);
        var coopScore = random.Next(65, 90);

        var overallMatch = (businessScore + marketScore + techScore + coopScore) / 4;

        var suggestions = new List<string>
        {
            "可以考虑建立初步业务联系",
            sameIndustry ? "同行企业，可以考虑技术交流" : "不同行业，可能形成供应链互补",
            "建议先从小规模合作开始",
            "关注对方的信誉和资质"
        };

        return new CompanyMatchResult
        {
            CompanyId1 = company1.CompanyId,
            CompanyName1 = company1.CompanyName,
            CompanyId2 = company2.CompanyId,
            CompanyName2 = company2.CompanyName,
            BusinessComplementarity = businessScore,
            MarketSynergy = marketScore,
            TechnicalMatch = techScore,
            CooperationPossibility = coopScore,
            OverallMatch = overallMatch,
            Suggestions = suggestions,
            AnalysisDate = DateTime.UtcNow
        };
    }

    public async Task<bool> IsAvailableAsync()
    {
        if (_useMockService)
        {
            return true; // 模拟服务始终可用
        }

        try
        {
            var cacheKey = "ai_service_availability";
            var cached = await _cacheService.GetAsync<bool?>(cacheKey);
            
            if (cached.HasValue)
            {
                return cached.Value;
            }

            // 发送一个简单的测试请求
            var testPrompt = "Hello";
            var testRequest = new
            {
                model = _configuration["DeepSeek:Model"] ?? "deepseek-chat",
                messages = new[] { new { role = "user", content = testPrompt } },
                max_tokens = 10
            };

            var json = JsonSerializer.Serialize(testRequest);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("chat/completions", content);
            var isAvailable = response.IsSuccessStatusCode;

            // 缓存结果（5分钟）
            await _cacheService.SetAsync(cacheKey, isAvailable, TimeSpan.FromMinutes(5));

            return isAvailable;
        }
        catch
        {
            return false;
        }
    }

    private string GetHash(string input)
    {
        using var sha256 = System.Security.Cryptography.SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
        return Convert.ToBase64String(bytes).Replace("/", "_").Replace("+", "-").Substring(0, 16);
    }
}

// DTOs
public class AIAnalysisResult
{
    public string Content { get; set; }
    public string AnalysisType { get; set; }
    public decimal Confidence { get; set; }
    public int TokensUsed { get; set; }
    public string Model { get; set; }
    public DateTime Timestamp { get; set; }
}

public class CompanyMatchResult
{
    public int CompanyId1 { get; set; }
    public string CompanyName1 { get; set; }
    public int CompanyId2 { get; set; }
    public string CompanyName2 { get; set; }
    public int BusinessComplementarity { get; set; } // 0-100
    public int MarketSynergy { get; set; } // 0-100
    public int TechnicalMatch { get; set; } // 0-100
    public int CooperationPossibility { get; set; } // 0-100
    public int OverallMatch { get; set; } // 0-100
    public List<string> Suggestions { get; set; }
    public DateTime AnalysisDate { get; set; }
}

public class MatchData
{
    public int BusinessComplementarity { get; set; }
    public int MarketSynergy { get; set; }
    public int TechnicalMatch { get; set; }
    public int CooperationPossibility { get; set; }
    public int OverallMatch { get; set; }
    public List<string> Suggestions { get; set; }
}

// DeepSeek API响应模型
public class DeepSeekResponse
{
    public string id { get; set; }
    public string model { get; set; }
    public List<Choice> choices { get; set; }
    public Usage usage { get; set; }
    
    public class Choice
    {
        public Message message { get; set; }
        public int index { get; set; }
        public string finish_reason { get; set; }
    }
    
    public class Message
    {
        public string role { get; set; }
        public string content { get; set; }
    }
    
    public class Usage
    {
        public int prompt_tokens { get; set; }
        public int completion_tokens { get; set; }
        public int total_tokens { get; set; }
    }
}