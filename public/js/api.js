// API配置
const API_CONFIG = {
    baseUrl: 'http://localhost:5000/api',
    endpoints: {
        companies: {
            search: '/companies/search',
            detail: '/companies/{id}',
            create: '/companies',
            similar: '/companies/{id}/similar',
            analyze: '/companies/{id}/analyze'
        },
        ai: {
            analyze: '/ai/analyze',
            suggest: '/ai/suggest',
            classify: '/ai/classify',
            match: '/ai/match'
        },
        auth: {
            login: '/auth/login',
            register: '/auth/register',
            profile: '/auth/profile'
        }
    }
};

// API请求函数
class GlobalLeadAPI {
    constructor() {
        this.baseUrl = API_CONFIG.baseUrl;
        this.endpoints = API_CONFIG.endpoints;
    }

    // 获取认证头
    getAuthHeaders() {
        const token = localStorage.getItem('auth_token');
        const headers = {
            'Content-Type': 'application/json'
        };
        
        if (token) {
            headers['Authorization'] = `Bearer ${token}`;
        }
        
        return headers;
    }

    // 通用请求方法
    async request(endpoint, method = 'GET', data = null) {
        const url = `${this.baseUrl}${endpoint}`;
        const options = {
            method: method,
            headers: this.getAuthHeaders(),
            mode: 'cors'
        };
        
        if (data && (method === 'POST' || method === 'PUT' || method === 'PATCH')) {
            options.body = JSON.stringify(data);
        }
        
        try {
            const response = await fetch(url, options);
            
            // 处理响应
            if (response.status === 401) {
                // 未授权，清除登录状态
                localStorage.removeItem('auth_token');
                localStorage.removeItem('user_data');
                throw new Error('请重新登录');
            }
            
            if (!response.ok) {
                const errorText = await response.text();
                throw new Error(`请求失败: ${response.status} - ${errorText}`);
            }
            
            return await response.json();
        } catch (error) {
            console.error(`API请求失败 [${method} ${endpoint}]:`, error);
            throw error;
        }
    }

    // 搜索企业
    async searchCompanies(params = {}) {
        const queryString = new URLSearchParams(params).toString();
        const endpoint = `${this.endpoints.companies.search}?${queryString}`;
        return this.request(endpoint);
    }

    // 获取企业详情
    async getCompanyDetail(id) {
        const endpoint = this.endpoints.companies.detail.replace('{id}', id);
        return this.request(endpoint);
    }

    // 创建企业
    async createCompany(companyData) {
        return this.request(this.endpoints.companies.create, 'POST', companyData);
    }

    // 获取相似企业
    async getSimilarCompanies(id) {
        const endpoint = this.endpoints.companies.similar.replace('{id}', id);
        return this.request(endpoint);
    }

    // AI分析企业
    async analyzeCompany(id) {
        const endpoint = this.endpoints.companies.analyze.replace('{id}', id);
        return this.request(endpoint, 'POST');
    }

    // AI文本分析
    async analyzeText(text) {
        return this.request(this.endpoints.ai.analyze, 'POST', { text });
    }

    // AI关键词建议
    async getKeywordSuggestions(query) {
        return this.request(this.endpoints.ai.suggest, 'POST', { query });
    }

    // 登录
    async login(credentials) {
        return this.request(this.endpoints.auth.login, 'POST', credentials);
    }

    // 注册
    async register(userData) {
        return this.request(this.endpoints.auth.register, 'POST', userData);
    }

    // 获取用户资料
    async getUserProfile() {
        return this.request(this.endpoints.auth.profile);
    }

    // 上传文件
    async uploadFile(file, type = 'company') {
        const formData = new FormData();
        formData.append('file', file);
        formData.append('type', type);
        
        const url = `${this.baseUrl}/upload`;
        const headers = {};
        const token = localStorage.getItem('auth_token');
        
        if (token) {
            headers['Authorization'] = `Bearer ${token}`;
        }
        
        try {
            const response = await fetch(url, {
                method: 'POST',
                headers: headers,
                body: formData
            });
            
            if (!response.ok) {
                throw new Error(`文件上传失败: ${response.status}`);
            }
            
            return await response.json();
        } catch (error) {
            console.error('文件上传失败:', error);
            throw error;
        }
    }

    // 导出数据
    async exportData(format = 'csv', filters = {}) {
        const endpoint = `/export/${format}`;
        return this.request(endpoint, 'POST', filters);
    }

    // 批量操作
    async batchOperation(operation, ids, data = null) {
        const endpoint = `/batch/${operation}`;
        const payload = {
            ids: ids,
            data: data
        };
        
        return this.request(endpoint, 'POST', payload);
    }
}

// 创建全局API实例
const api = new GlobalLeadAPI();

// 全局API助手函数
window.GlobalLeadAPI = {
    // 搜索企业（简化版）
    async search(keyword, country = '', industry = '', page = 1, pageSize = 20) {
        try {
            const params = {
                keyword: keyword,
                country: country,
                industry: industry,
                page: page,
                pageSize: pageSize
            };
            
            const data = await api.searchCompanies(params);
            return {
                success: true,
                companies: data.data || [],
                total: data.total || 0,
                page: data.page || page,
                pageSize: data.pageSize || pageSize
            };
        } catch (error) {
            console.error('搜索失败:', error);
            return {
                success: false,
                message: error.message || '搜索失败',
                companies: [],
                total: 0
            };
        }
    },

    // 获取AI建议
    async getSuggestions(query) {
        try {
            const result = await api.getKeywordSuggestions(query);
            
            // 如果API返回的是JSON字符串
            if (typeof result === 'string') {
                try {
                    return JSON.parse(result);
                } catch {
                    return {
                        keywords: [query + '供应商', query + '厂家', query + '生产'],
                        suggestions: [query + '批发', query + '出口', query + '制造']
                    };
                }
            }
            
            return result;
        } catch (error) {
            console.error('获取AI建议失败:', error);
            return {
                keywords: [query + '公司', query + '企业'],
                suggestions: []
            };
        }
    },

    // AI分析
    async analyze(companyInfo) {
        try {
            const result = await api.analyzeText(companyInfo);
            return {
                success: true,
                analysis: result.analysis || result.result || '分析完成'
            };
        } catch (error) {
            console.error('AI分析失败:', error);
            return {
                success: false,
                analysis: 'AI分析服务暂时不可用，请稍后重试。'
            };
        }
    },

    // 模拟API响应（用于开发和测试）
    async mockSearch(keyword, country, industry, page = 1, pageSize = 20) {
        await new Promise(resolve => setTimeout(resolve, 500));
        
        const mockCompanies = [];
        const baseIndex = (page - 1) * pageSize;
        
        for (let i = 0; i < pageSize; i++) {
            const id = baseIndex + i + 1;
            mockCompanies.push({
                companyId: id,
                companyName: `${keyword || '测试'}企业${id}`,
                country: country || (Math.random() > 0.5 ? 'China' : 'USA'),
                city: ['上海', '深圳', '广州', '北京', '杭州'][Math.floor(Math.random() * 5)],
                industry: industry || ['机械设备', '电子产品', '贸易服务'][Math.floor(Math.random() * 3)],
                website: `http://www.example${id}.com`,
                email: `info@example${id}.com`,
                phone: `+86 ${Math.floor(Math.random() * 10000000000)}`,
                mainProducts: `${keyword || '产品'}制造、加工、销售`,
                description: '专业生产高质量产品，拥有先进的生产设备和技术团队',
                isVerified: Math.random() > 0.3,
                createdAt: new Date(Date.now() - Math.random() * 10000000000).toISOString()
            });
        }
        
        return {
            success: true,
            data: mockCompanies,
            total: 150,
            page: page,
            pageSize: pageSize
        };
    },

    // 模拟AI分析
    async mockAnalyze(companyInfo) {
        await new Promise(resolve => setTimeout(resolve, 1000));
        
        return {
            success: true,
            analysis: `【模拟AI分析报告】
            
企业信息分析完成：
${companyInfo}

关键发现：
1. 业务匹配度：85%
2. 市场潜力：良好
3. 建议关注：质量控制体系
4. 推荐市场：东南亚地区

注：此为模拟分析结果，请配置真实API获取准确分析。`
        };
    },

    // 模拟登录
    async mockLogin(username, password) {
        await new Promise(resolve => setTimeout(resolve, 800));
        
        if ((username === 'admin' && password === 'admin123') || 
            (username === 'test' && password === 'test123')) {
            
            return {
                success: true,
                token: 'mock_token_' + Date.now(),
                user: {
                    userId: username === 'admin' ? 1 : 2,
                    username: username,
                    displayName: username === 'admin' ? '系统管理员' : '测试用户',
                    email: `${username}@globallead.com`,
                    role: username === 'admin' ? 'admin' : 'user'
                }
            };
        }
        
        return {
            success: false,
            message: '用户名或密码错误'
        };
    }
};

// 导出到全局作用域
if (typeof window !== 'undefined') {
    window.api = api;
    window.GlobalLeadAPI = GlobalLeadAPI;
}