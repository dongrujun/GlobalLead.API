// 全局变量
let currentUser = null;
let apiBaseUrl = 'http://localhost:5000/api';

// DOM加载完成
document.addEventListener('DOMContentLoaded', function() {
    // 检查用户登录状态
    checkLoginStatus();
    
    // 加载统计数据
    loadStats();
    
    // 搜索输入框事件
    const searchInput = document.getElementById('searchInput');
    if (searchInput) {
        searchInput.addEventListener('keyup', function(e) {
            if (e.key === 'Enter') {
                searchCompanies();
            } else if (this.value.length > 2) {
                debounce(getAISuggestions, 500)(this.value);
            }
        });
    }
    
    // 初始化AI分析模态框
    initAIModal();
});

// 检查登录状态
function checkLoginStatus() {
    const token = localStorage.getItem('auth_token');
    const userData = localStorage.getItem('user_data');
    
    if (token && userData) {
        try {
            currentUser = JSON.parse(userData);
            updateUIForLoggedInUser();
        } catch (e) {
            console.error('解析用户数据失败:', e);
            logout();
        }
    }
}

// 更新登录用户UI
function updateUIForLoggedInUser() {
    const userMenu = document.querySelector('.user-menu');
    if (userMenu && currentUser) {
        userMenu.innerHTML = `
            <div class="user-dropdown">
                <button class="user-btn" onclick="toggleUserMenu()">
                    <i class="fas fa-user-circle"></i>
                    <span>${currentUser.displayName || currentUser.username}</span>
                    <i class="fas fa-caret-down"></i>
                </button>
                <div class="dropdown-menu" id="userDropdown" style="display: none;">
                    <a href="#" onclick="showUserProfile()">
                        <i class="fas fa-user"></i> 个人资料
                    </a>
                    <a href="#" onclick="logout()">
                        <i class="fas fa-sign-out-alt"></i> 退出登录
                    </a>
                </div>
            </div>
        `;
    }
}

// 显示登录模态框
function login() {
    if (currentUser) {
        alert(`您已登录为: ${currentUser.username}`);
        return;
    }
    document.getElementById('loginModal').style.display = 'flex';
}

// 执行登录
async function performLogin() {
    const username = document.getElementById('username').value;
    const password = document.getElementById('password').value;
    
    if (!username || !password) {
        alert('请输入用户名和密码');
        return;
    }
    
    showLoading('登录中...');
    
    try {
        // 这里应该调用真实的登录API
        // 为了简化，我们直接使用模拟数据
        await new Promise(resolve => setTimeout(resolve, 1000));
        
        if ((username === 'admin' && password === 'admin123') || 
            (username === 'test' && password === 'test123')) {
            
            currentUser = {
                userId: username === 'admin' ? 1 : 2,
                username: username,
                displayName: username === 'admin' ? '系统管理员' : '测试用户',
                email: `${username}@globallead.com`,
                role: username === 'admin' ? 'admin' : 'user'
            };
            
            localStorage.setItem('user_data', JSON.stringify(currentUser));
            localStorage.setItem('auth_token', 'simulated_token_' + Date.now());
            
            updateUIForLoggedInUser();
            closeModal('loginModal');
            alert('登录成功！');
        } else {
            alert('用户名或密码错误');
        }
    } catch (error) {
        alert('登录失败: ' + error.message);
    } finally {
        hideLoading();
    }
}

// 登出
function logout() {
    currentUser = null;
    localStorage.removeItem('auth_token');
    localStorage.removeItem('user_data');
    
    const userMenu = document.querySelector('.user-menu');
    if (userMenu) {
        userMenu.innerHTML = `
            <button class="btn btn-primary" onclick="login()">
                <i class="fas fa-sign-in-alt"></i> 登录
            </button>
        `;
    }
    
    alert('已退出登录');
}

// 加载统计数据
async function loadStats() {
    try {
        const response = await fetch(`${apiBaseUrl}/companies/search?pageSize=1`);
        if (response.ok) {
            const data = await response.json();
            if (data.success) {
                const companyCount = data.total || 10000;
                document.getElementById('companyCount').textContent = 
                    companyCount > 10000 ? '10,000+' : companyCount.toLocaleString();
            }
        }
    } catch (error) {
        console.error('加载统计数据失败:', error);
    }
}

// 搜索企业
async function searchCompanies() {
    const keyword = document.getElementById('searchInput').value;
    const country = document.getElementById('countryFilter').value;
    const industry = document.getElementById('industryFilter').value;
    
    // 保存搜索参数到localStorage，以便在搜索结果页使用
    const searchParams = {
        keyword: keyword,
        country: country,
        industry: industry,
        timestamp: Date.now()
    };
    
    localStorage.setItem('last_search', JSON.stringify(searchParams));
    
    // 跳转到搜索结果页
    window.location.href = 'search.html';
}

// 获取AI建议
async function getAISuggestions(keyword) {
    if (!keyword || keyword.length < 3) return;
    
    try {
        const response = await fetch(`${apiBaseUrl}/ai/suggest`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({ query: keyword })
        });
        
        if (response.ok) {
            const data = await response.json();
            displayAISuggestions(data.keywords || []);
        }
    } catch (error) {
        console.error('获取AI建议失败:', error);
    }
}

// 显示AI建议
function displayAISuggestions(keywords) {
    const suggestionsContainer = document.getElementById('aiSuggestions');
    if (!suggestionsContainer) return;
    
    if (keywords.length === 0) {
        suggestionsContainer.innerHTML = '';
        return;
    }
    
    const suggestionTags = keywords.map(keyword => `
        <span class="ai-tag" onclick="useSuggestion('${keyword}')">
            <i class="fas fa-lightbulb"></i> ${keyword}
        </span>
    `).join('');
    
    suggestionsContainer.innerHTML = `
        <div style="font-size: 0.9rem; color: #909399; margin-bottom: 0.5rem;">
            <i class="fas fa-robot"></i> AI推荐搜索：
        </div>
        ${suggestionTags}
    `;
}

// 使用AI建议
function useSuggestion(suggestion) {
    document.getElementById('searchInput').value = suggestion;
    searchCompanies();
}

// 防抖函数
function debounce(func, wait) {
    let timeout;
    return function executedFunction(...args) {
        const later = () => {
            clearTimeout(timeout);
            func(...args);
        };
        clearTimeout(timeout);
        timeout = setTimeout(later, wait);
    };
}

// 显示AI分析模态框
function showAIModal() {
    if (!currentUser) {
        alert('请先登录以使用AI分析功能');
        login();
        return;
    }
    
    document.getElementById('aiModal').style.display = 'flex';
    document.getElementById('aiResult').style.display = 'none';
    document.getElementById('companyInfo').value = '';
}

// 关闭模态框
function closeModal(modalId) {
    document.getElementById(modalId).style.display = 'none';
}

// 初始化AI模态框
function initAIModal() {
    const aiModal = document.getElementById('aiModal');
    aiModal.addEventListener('click', function(e) {
        if (e.target === aiModal) {
            closeModal('aiModal');
        }
    });
    
    const loginModal = document.getElementById('loginModal');
    loginModal.addEventListener('click', function(e) {
        if (e.target === loginModal) {
            closeModal('loginModal');
        }
    });
}

// AI分析企业
async function analyzeCompany() {
    const companyInfo = document.getElementById('companyInfo').value.trim();
    if (!companyInfo) {
        alert('请输入企业信息');
        return;
    }
    
    const analyzeBtn = document.getElementById('analyzeBtn');
    const originalText = analyzeBtn.innerHTML;
    
    try {
        analyzeBtn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> 分析中...';
        analyzeBtn.disabled = true;
        
        const response = await fetch(`${apiBaseUrl}/ai/analyze`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({ text: companyInfo })
        });
        
        if (response.ok) {
            const data = await response.json();
            const analysisResult = data.analysis || data.result || '分析完成';
            
            document.getElementById('analysisContent').innerHTML = `
                <pre>${escapeHtml(analysisResult)}</pre>
            `;
            document.getElementById('aiResult').style.display = 'block';
            
            // 滚动到结果区域
            document.getElementById('aiResult').scrollIntoView({ 
                behavior: 'smooth',
                block: 'start'
            });
        } else {
            throw new Error('AI分析请求失败');
        }
    } catch (error) {
        console.error('AI分析失败:', error);
        
        // 模拟AI分析结果（当API不可用时）
        const mockAnalysis = generateMockAnalysis(companyInfo);
        document.getElementById('analysisContent').innerHTML = `
            <pre>${escapeHtml(mockAnalysis)}</pre>
        `;
        document.getElementById('aiResult').style.display = 'block';
    } finally {
        analyzeBtn.innerHTML = originalText;
        analyzeBtn.disabled = false;
    }
}

// 生成模拟AI分析
function generateMockAnalysis(companyInfo) {
    return `【AI企业分析报告】
    
分析时间：${new Date().toLocaleString()}
分析状态：模拟分析（请配置DeepSeek API获取真实分析）

企业信息摘要：
${companyInfo}

分析结果：
1. 业务潜力：中等偏上
2. 市场匹配度：良好
3. 建议关注：质量控制、国际认证
4. 推荐市场：东南亚、中东地区

注意事项：
• 此分析基于模拟数据
• 建议结合实地考察
• 关注行业动态变化`;
}

// HTML转义
function escapeHtml(text) {
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

// 显示加载动画
function showLoading(text = '加载中...') {
    document.getElementById('loadingText').textContent = text;
    document.getElementById('loadingOverlay').style.display = 'flex';
}

// 隐藏加载动画
function hideLoading() {
    document.getElementById('loadingOverlay').style.display = 'none';
}

// 切换用户菜单
function toggleUserMenu() {
    const dropdown = document.getElementById('userDropdown');
    if (dropdown) {
        dropdown.style.display = dropdown.style.display === 'block' ? 'none' : 'block';
    }
}

// 点击其他地方关闭用户菜单
document.addEventListener('click', function(e) {
    const dropdown = document.getElementById('userDropdown');
    const userBtn = document.querySelector('.user-btn');
    
    if (dropdown && userBtn && 
        !dropdown.contains(e.target) && 
        !userBtn.contains(e.target)) {
        dropdown.style.display = 'none';
    }
});