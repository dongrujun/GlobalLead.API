// 搜索页面逻辑
let currentPage = 1;
let pageSize = 20;
let totalResults = 0;
let currentSearchParams = null;
let currentCompanyDetail = null;

// DOM加载完成
document.addEventListener('DOMContentLoaded', function() {
    // 检查是否有保存的搜索参数
    const savedSearch = localStorage.getItem('last_search');
    if (savedSearch) {
        try {
            const params = JSON.parse(savedSearch);
            loadSavedSearch(params);
        } catch (e) {
            console.error('加载搜索参数失败:', e);
        }
    }
    
    // 绑定搜索事件
    const searchInput = document.getElementById('mainSearchInput');
    if (searchInput) {
        searchInput.addEventListener('keyup', function(e) {
            if (e.key === 'Enter') {
                performSearch();
            }
        });
    }
    
    // 检查URL参数
    checkUrlParams();
});

// 加载保存的搜索
function loadSavedSearch(params) {
    if (Date.now() - params.timestamp > 3600000) { // 1小时过期
        localStorage.removeItem('last_search');
        return;
    }
    
    document.getElementById('mainSearchInput').value = params.keyword || '';
    document.getElementById('mainCountryFilter').value = params.country || '';
    document.getElementById('mainIndustryFilter').value = params.industry || '';
    
    // 自动搜索
    if (params.keyword) {
        setTimeout(() => performSearch(), 500);
    }
}

// 检查URL参数
function checkUrlParams() {
    const urlParams = new URLSearchParams(window.location.search);
    const keyword = urlParams.get('q');
    const country = urlParams.get('country');
    const industry = urlParams.get('industry');
    
    if (keyword) {
        document.getElementById('mainSearchInput').value = keyword;
        if (country) document.getElementById('mainCountryFilter').value = country;
        if (industry) document.getElementById('mainIndustryFilter').value = industry;
        setTimeout(() => performSearch(), 500);
    }
}

// 执行搜索
async function performSearch() {
    const keyword = document.getElementById('mainSearchInput').value.trim();
    const country = document.getElementById('mainCountryFilter').value;
    const industry = document.getElementById('mainIndustryFilter').value;
    
    // 更新搜索参数
    currentSearchParams = { keyword, country, industry };
    currentPage = 1;
    
    // 保存搜索参数
    localStorage.setItem('last_search', JSON.stringify({
        ...currentSearchParams,
        timestamp: Date.now()
    }));
    
    // 更新URL（不刷新页面）
    updateUrlParams();
    
    // 显示加载状态
    showLoadingState();
    
    try {
        let result;
        
        // 尝试真实API，失败时使用模拟数据
        try {
            result = await window.GlobalLeadAPI.search(
                keyword, country, industry, currentPage, pageSize
            );
        } catch (error) {
            console.warn('使用真实API失败，使用模拟数据:', error);
            result = await window.GlobalLeadAPI.mockSearch(
                keyword, country, industry, currentPage, pageSize
            );
        }
        
        displaySearchResults(result);
    } catch (error) {
        console.error('搜索失败:', error);
        showErrorState('搜索失败: ' + error.message);
    }
}

// 更新URL参数
function updateUrlParams() {
    const url = new URL(window.location);
    if (currentSearchParams.keyword) {
        url.searchParams.set('q', currentSearchParams.keyword);
    } else {
        url.searchParams.delete('q');
    }
    
    if (currentSearchParams.country) {
        url.searchParams.set('country', currentSearchParams.country);
    } else {
        url.searchParams.delete('country');
    }
    
    if (currentSearchParams.industry) {
        url.searchParams.set('industry', currentSearchParams.industry);
    } else {
        url.searchParams.delete('industry');
    }
    
    window.history.pushState({}, '', url);
}

// 显示加载状态
function showLoadingState() {
    document.getElementById('searchResults').style.display = 'none';
    document.getElementById('noResults').style.display = 'none';
    document.getElementById('companyDetail').style.display = 'none';
    document.getElementById('loadingResults').style.display = 'block';
}

// 显示搜索结果
function displaySearchResults(result) {
    document.getElementById('loadingResults').style.display = 'none';
    
    if (!result.success || !result.companies || result.companies.length === 0) {
        document.getElementById('noResults').style.display = 'block';
        return;
    }
    
    // 更新结果统计
    totalResults = result.total || result.companies.length;
    document.getElementById('resultsCount').textContent = totalResults.toLocaleString();
    
    // 显示公司列表
    const companiesList = document.getElementById('companiesList');
    companiesList.innerHTML = '';
    
    result.companies.forEach(company => {
        const companyCard = createCompanyCard(company);
        companiesList.appendChild(companyCard);
    });
    
    // 显示分页
    updatePagination();
    
    // 显示结果区域
    document.getElementById('searchResults').style.display = 'block';
}

// 创建公司卡片
function createCompanyCard(company) {
    const card = document.createElement('div');
    card.className = 'company-card';
    card.style.cssText = `
        background: white;
        border: 1px solid #e4e7ed;
        border-radius: 8px;
        padding: 1.5rem;
        margin-bottom: 1rem;
        cursor: pointer;
        transition: all 0.3s ease;
    `;
    
    card.onmouseenter = () => {
        card.style.transform = 'translateY(-2px)';
        card.style.boxShadow = '0 4px 12px rgba(0,0,0,0.1)';
    };
    
    card.onmouseleave = () => {
        card.style.transform = 'translateY(0)';
        card.style.boxShadow = 'none';
    };
    
    card.onclick = () => showCompanyDetail(company.companyId);
    
    const verifiedBadge = company.isVerified ? 
        '<span style="background: #67c23a; color: white; padding: 0.25rem 0.5rem; border-radius: 4px; font-size: 0.75rem; margin-left: 0.5rem;">已验证</span>' : '';
    
    card.innerHTML = `
        <div style="display: flex; justify-content: space-between; align-items: flex-start;">
            <div style="flex: 1;">
                <h3 style="color: #304156; margin-bottom: 0.5rem; display: flex; align-items: center;">
                    ${company.companyName}
                    ${verifiedBadge}
                </h3>
                <div style="display: flex; gap: 1rem; margin-bottom: 1rem;">
                    <span style="color: #606266; display: flex; align-items: center;">
                        <i class="fas fa-map-marker-alt" style="margin-right: 0.5rem; color: #909399;"></i>
                        ${company.country || '未知'} - ${company.city || '未知城市'}
                    </span>
                    <span style="color: #606266; display: flex; align-items: center;">
                        <i class="fas fa-industry" style="margin-right: 0.5rem; color: #909399;"></i>
                        ${company.industry || '未分类'}
                    </span>
                </div>
                <p style="color: #606266; margin-bottom: 1rem;">
                    <i class="fas fa-box" style="margin-right: 0.5rem; color: #909399;"></i>
                    ${company.mainProducts || '暂无产品信息'}
                </p>
            </div>
            <div style="display: flex; gap: 0.5rem;">
                <button class="btn btn-primary" onclick="event.stopPropagation(); showContact('${company.companyId}')" 
                        style="padding: 0.5rem 1rem; font-size: 0.85rem;">
                    <i class="fas fa-phone"></i> 联系
                </button>
                <button class="btn btn-secondary" onclick="event.stopPropagation(); analyzeCompany('${company.companyId}')" 
                        style="padding: 0.5rem 1rem; font-size: 0.85rem;">
                    <i class="fas fa-robot"></i> AI分析
                </button>
            </div>
        </div>
    `;
    
    return card;
}

// 更新分页
function updatePagination() {
    const totalPages = Math.ceil(totalResults / pageSize);
    
    if (totalPages <= 1) {
        document.getElementById('paginationContainer').style.display = 'none';
        return;
    }
    
    document.getElementById('paginationContainer').style.display = 'block';
    document.getElementById('pageInfo').textContent = `第 ${currentPage} 页，共 ${totalPages} 页`;
    
    // 更新按钮状态
    document.getElementById('prevBtn').disabled = currentPage <= 1;
    document.getElementById('nextBtn').disabled = currentPage >= totalPages;
}

// 上一页
function prevPage() {
    if (currentPage > 1) {
        currentPage--;
        loadPage(currentPage);
    }
}

// 下一页
function nextPage() {
    const totalPages = Math.ceil(totalResults / pageSize);
    if (currentPage < totalPages) {
        currentPage++;
        loadPage(currentPage);
    }
}

// 加载特定页
async function loadPage(page) {
    currentPage = page;
    showLoadingState();
    
    try {
        let result;
        try {
            result = await window.GlobalLeadAPI.search(
                currentSearchParams.keyword,
                currentSearchParams.country,
                currentSearchParams.industry,
                currentPage,
                pageSize
            );
        } catch {
            result = await window.GlobalLeadAPI.mockSearch(
                currentSearchParams.keyword,
                currentSearchParams.country,
                currentSearchParams.industry,
                currentPage,
                pageSize
            );
        }
        
        displaySearchResults(result);
        
        // 滚动到顶部
        window.scrollTo({ top: 0, behavior: 'smooth' });
    } catch (error) {
        console.error('加载页面失败:', error);
        showErrorState('加载失败: ' + error.message);
    }
}

// 显示错误状态
function showErrorState(message) {
    document.getElementById('loadingResults').style.display = 'none';
    document.getElementById('searchResults').style.display = 'none';
    
    const errorDiv = document.createElement('div');
    errorDiv.className = 'error-state';
    errorDiv.style.cssText = `
        text-align: center;
        padding: 3rem;
        color: #f56c6c;
    `;
    
    errorDiv.innerHTML = `
        <i class="fas fa-exclamation-triangle" style="font-size: 3rem; margin-bottom: 1rem;"></i>
        <h3 style="margin-bottom: 1rem;">${message}</h3>
        <button class="btn btn-primary" onclick="performSearch()">
            <i class="fas fa-redo"></i> 重试
        </button>
    `;
    
    const container = document.querySelector('.main-content');
    const oldError = container.querySelector('.error-state');
    if (oldError) oldError.remove();
    
    container.appendChild(errorDiv);
}

// 显示公司详情
async function showCompanyDetail(companyId) {
    showLoadingState();
    
    try {
        let company;
        try {
            const result = await api.getCompanyDetail(companyId);
            company = result.data;
        } catch {
            // 模拟数据
            company = {
                companyId: companyId,
                companyName: '示例公司',
                country: 'China',
                city: '上海',
                industry: '机械设备',
                website: 'http://example.com',
                email: 'info@example.com',
                phone: '+86 21 12345678',
                mainProducts: '注塑机、CNC机床',
                description: '专业生产工业机械设备',
                isVerified: true,
                contacts: [
                    {
                        fullName: '张经理',
                        position: '销售经理',
                        email: 'sales@example.com',
                        phone: '+86 13800138000',
                        department: '销售部'
                    }
                ]
            };
        }
        
        currentCompanyDetail = company;
        displayCompanyDetail(company);
    } catch (error) {
        console.error('加载公司详情失败:', error);
        showErrorState('加载公司详情失败: ' + error.message);
    }
}

// 显示公司详情页面
function displayCompanyDetail(company) {
    document.getElementById('searchPage').style.display = 'none';
    document.getElementById('companyDetail').style.display = 'block';
    
    const detailContent = document.getElementById('companyDetailContent');
    
    const verifiedBadge = company.isVerified ? 
        '<span style="background: #67c23a; color: white; padding: 0.25rem 0.5rem; border-radius: 4px; font-size: 0.75rem; margin-left: 0.5rem;">已验证</span>' : '';
    
    detailContent.innerHTML = `
        <div class="company-detail-card">
            <div class="company-detail-header">
                <div class="company-title">
                    <h3>${company.companyName} ${verifiedBadge}</h3>
                    <div class="company-meta">
                        <span><i class="fas fa-map-marker-alt"></i> ${company.country} - ${company.city || '未知'}</span>
                        <span><i class="fas fa-industry"></i> ${company.industry || '未分类'}</span>
                    </div>
                </div>
                <div class="company-actions">
                    <button class="btn btn-primary" onclick="showContactModal('${company.companyId}')">
                        <i class="fas fa-phone"></i> 联系
                    </button>
                    <button class="btn btn-secondary" onclick="analyzeCurrentCompany()">
                        <i class="fas fa-robot"></i> AI分析
                    </button>
                </div>
            </div>
            
            <div class="detail-tabs">
                <button class="tab-btn active" onclick="switchTab('info')">基本信息</button>
                <button class="tab-btn" onclick="switchTab('contacts')">联系人</button>
                <button class="tab-btn" onclick="switchTab('similar')">相似企业</button>
            </div>
            
            <div id="infoTab" class="tab-content active">
                <div class="info-grid">
                    <div class="info-item">
                        <label><i class="fas fa-globe"></i> 网站</label>
                        <div class="value">
                            ${company.website ? 
                                `<a href="${company.website}" target="_blank">${company.website}</a>` : 
                                '暂无'}
                        </div>
                    </div>
                    <div class="info-item">
                        <label><i class="fas fa-envelope"></i> 邮箱</label>
                        <div class="value">${company.email || '暂无'}</div>
                    </div>
                    <div class="info-item">
                        <label><i class="fas fa-phone"></i> 电话</label>
                        <div class="value">${company.phone || '暂无'}</div>
                    </div>
                    <div class="info-item">
                        <label><i class="fas fa-box"></i> 主要产品</label>
                        <div class="value">${company.mainProducts || '暂无'}</div>
                    </div>
                    <div class="info-item" style="grid-column: 1 / -1;">
                        <label><i class="fas fa-info-circle"></i> 公司描述</label>
                        <div class="value">${company.description || '暂无描述'}</div>
                    </div>
                </div>
            </div>
            
            <div id="contactsTab" class="tab-content">
                <div class="contacts-list">
                    ${company.contacts && company.contacts.length > 0 ? 
                        company.contacts.map(contact => `
                            <div class="contact-item">
                                <div class="contact-info">
                                    <h4>${contact.fullName || '未命名'}</h4>
                                    <div class="contact-details">
                                        ${contact.position ? `<span><i class="fas fa-briefcase"></i> ${contact.position}</span>` : ''}
                                        ${contact.email ? `<span><i class="fas fa-envelope"></i> ${contact.email}</span>` : ''}
                                        ${contact.phone ? `<span><i class="fas fa-phone"></i> ${contact.phone}</span>` : ''}
                                    </div>
                                </div>
                            </div>
                        `).join('') : 
                        '<p style="color: #909399; text-align: center; padding: 2rem;">暂无联系人信息</p>'}
                </div>
            </div>
            
            <div id="similarTab" class="tab-content">
                <div id="similarCompaniesList" class="similar-companies">
                    <div style="text-align: center; padding: 2rem; color: #909399;">
                        <i class="fas fa-spinner fa-spin"></i> 加载相似企业中...
                    </div>
                </div>
            </div>
        </div>
    `;
    
    // 加载相似企业
    loadSimilarCompanies(company.companyId);
}

// 切换标签页
function switchTab(tabName) {
    // 更新按钮状态
    document.querySelectorAll('.tab-btn').forEach(btn => {
        btn.classList.remove('active');
    });
    event.target.classList.add('active');
    
    // 更新内容显示
    document.querySelectorAll('.tab-content').forEach(content => {
        content.classList.remove('active');
    });
    document.getElementById(tabName + 'Tab').classList.add('active');
}

// 加载相似企业
async function loadSimilarCompanies(companyId) {
    try {
        let similarCompanies;
        try {
            const result = await api.getSimilarCompanies(companyId);
            similarCompanies = result.data || [];
        } catch {
            // 模拟数据
            similarCompanies = [
                { companyId: 101, companyName: '上海机械制造', country: 'China', industry: '机械设备' },
                { companyId: 102, companyName: '浙江工业设备', country: 'China', industry: '机械设备' },
                { companyId: 103, companyName: '江苏机械科技', country: 'China', industry: '机械设备' }
            ];
        }
        
        const container = document.getElementById('similarCompaniesList');
        if (similarCompanies.length === 0) {
            container.innerHTML = '<p style="color: #909399; text-align: center; padding: 2rem;">暂无相似企业</p>';
            return;
        }
        
        container.innerHTML = similarCompanies.map(company => `
            <div class="similar-company" onclick="showCompanyDetail(${company.companyId})">
                <h4>${company.companyName}</h4>
                <p><i class="fas fa-map-marker-alt"></i> ${company.country || '未知'}</p>
                <p><i class="fas fa-industry"></i> ${company.industry || '未分类'}</p>
            </div>
        `).join('');
    } catch (error) {
        console.error('加载相似企业失败:', error);
        document.getElementById('similarCompaniesList').innerHTML = 
            '<p style="color: #f56c6c; text-align: center; padding: 2rem;">加载失败</p>';
    }
}

// 返回列表
function goBackToList() {
    document.getElementById('companyDetail').style.display = 'none';
    document.getElementById('searchPage').style.display = 'block';
    currentCompanyDetail = null;
}

// 显示联系方式模态框
function showContactModal(companyId) {
    // 这里可以创建一个联系方式模态框
    alert('联系方式功能待开发');
}

// 分析当前公司
async function analyzeCurrentCompany() {
    if (!currentCompanyDetail) return;
    
    const analyzeBtn = event.target;
    const originalText = analyzeBtn.innerHTML;
    
    try {
        analyzeBtn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> 分析中...';
        analyzeBtn.disabled = true;
        
        const companyInfo = `
            公司名称：${currentCompanyDetail.companyName}
            所在国家：${currentCompanyDetail.country}
            所在城市：${currentCompanyDetail.city}
            行业分类：${currentCompanyDetail.industry}
            主要产品：${currentCompanyDetail.mainProducts}
            公司描述：${currentCompanyDetail.description}
        `;
        
        const result = await window.GlobalLeadAPI.analyze(companyInfo);
        
        if (result.success) {
            // 创建一个模态框显示分析结果
            showAnalysisModal(result.analysis);
        } else {
            alert('分析失败: ' + (result.message || '未知错误'));
        }
    } catch (error) {
        console.error('AI分析失败:', error);
        alert('AI分析服务暂时不可用');
    } finally {
        analyzeBtn.innerHTML = originalText;
        analyzeBtn.disabled = false;
    }
}

// 显示分析结果模态框
function showAnalysisModal(analysis) {
    const modal = document.createElement('div');
    modal.className = 'modal';
    modal.style.display = 'flex';
    modal.onclick = (e) => {
        if (e.target === modal) modal.remove();
    };
    
    modal.innerHTML = `
        <div class="modal-content" style="max-width: 600px;">
            <div class="modal-header">
                <h3><i class="fas fa-robot"></i> AI分析结果</h3>
                <button class="close-btn" onclick="this.parentElement.parentElement.parentElement.remove()">&times;</button>
            </div>
            <div class="modal-body">
                <div class="ai-result">
                    <div class="analysis-content">
                        <pre style="white-space: pre-wrap; font-family: inherit;">${analysis}</pre>
                    </div>
                </div>
            </div>
            <div class="modal-footer">
                <button class="btn btn-primary" onclick="this.parentElement.parentElement.parentElement.remove()">关闭</button>
            </div>
        </div>
    `;
    
    document.body.appendChild(modal);
}

// 导出结果
function exportResults(format) {
    const data = {
        format: format,
        searchParams: currentSearchParams,
        timestamp: new Date().toISOString()
    };
    
    // 这里应该调用API导出，这里简单模拟
    const filename = `GlobalLead_${format}_${Date.now()}.${format}`;
    
    if (format === 'json') {
        const blob = new Blob([JSON.stringify(data, null, 2)], { type: 'application/json' });
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = filename;
        a.click();
    } else {
        alert(`${format.toUpperCase()}导出功能待开发`);
    }
}

// 清空搜索
function clearSearch() {
    document.getElementById('mainSearchInput').value = '';
    document.getElementById('mainCountryFilter').value = '';
    document.getElementById('mainIndustryFilter').value = '';
    
    document.getElementById('noResults').style.display = 'none';
    document.getElementById('searchResults').style.display = 'none';
    
    localStorage.removeItem('last_search');
}

// 显示联系方式
function showContact(companyId) {
    event.stopPropagation();
    alert('联系功能待开发\n公司ID: ' + companyId);
}

// 分析公司
async function analyzeCompany(companyId) {
    event.stopPropagation();
    
    try {
        const result = await api.analyzeCompany(companyId);
        if (result.success) {
            showAnalysisModal(result.analysis);
        }
    } catch (error) {
        console.error('AI分析失败:', error);
        showAnalysisModal('【模拟分析结果】\n\n这是一个示例分析，请配置真实AI服务获取详细分析。');
    }
}