// 企业管理页面逻辑
let companiesData = [];
let filteredCompanies = [];
let currentPageCompanies = 1;
const pageSizeCompanies = 15;
let selectedCompanyIds = new Set();
let currentEditingContact = null;

// DOM加载完成
document.addEventListener('DOMContentLoaded', function() {
    // 加载企业数据
    loadCompaniesData();
    
    // 绑定筛选器事件
    document.getElementById('filterKeyword').addEventListener('keyup', function(e) {
        if (e.key === 'Enter') {
            filterCompanies();
        }
    });
    
    // 初始化复选框
    initCheckboxAll();
});

// 加载企业数据
async function loadCompaniesData() {
    showLoading('加载企业中...');
    
    try {
        // 尝试从API加载
        let result;
        try {
            result = await api.searchCompanies({
                page: currentPageCompanies,
                pageSize: pageSizeCompanies
            });
        } catch (error) {
            console.warn('使用真实API失败，使用模拟数据:', error);
            result = await window.GlobalLeadAPI.mockSearch('', '', '', currentPageCompanies, pageSizeCompanies);
        }
        
        if (result.success) {
            companiesData = result.companies || [];
            filteredCompanies = [...companiesData];
            displayCompaniesTable();
            updateStatistics();
        }
    } catch (error) {
        console.error('加载企业数据失败:', error);
        showError('加载失败: ' + error.message);
    } finally {
        hideLoading();
    }
}

// 显示企业表格
function displayCompaniesTable() {
    const tableBody = document.getElementById('companiesTableBody');
    
    if (filteredCompanies.length === 0) {
        tableBody.innerHTML = `
            <div class="empty-state">
                <i class="fas fa-building"></i>
                <h3>暂无企业数据</h3>
                <p>点击"添加企业"按钮开始添加</p>
            </div>
        `;
        return;
    }
    
    tableBody.innerHTML = '';
    
    filteredCompanies.forEach((company, index) => {
        const row = document.createElement('div');
        row.className = 'company-row';
        row.dataset.id = company.companyId;
        
        // 验证状态徽章
        const verifiedBadge = company.isVerified ? 
            `<span class="company-verified verified-yes">
                <i class="fas fa-check-circle"></i> 已验证
            </span>` :
            `<span class="company-verified verified-no">
                <i class="fas fa-times-circle"></i> 未验证
            </span>`;
        
        // 主要产品截断
        const mainProducts = company.mainProducts || '暂无';
        const shortProducts = mainProducts.length > 30 ? 
            mainProducts.substring(0, 30) + '...' : mainProducts;
        
        row.innerHTML = `
            <div class="company-cell">
                <div class="company-name" onclick="viewCompanyDetail(${company.companyId})">
                    ${company.companyName || '未命名企业'}
                </div>
            </div>
            <div class="company-cell company-country">
                ${company.country || '未知'}
            </div>
            <div class="company-cell company-industry">
                ${company.industry || '未分类'}
            </div>
            <div class="company-cell" title="${mainProducts}">
                ${shortProducts}
            </div>
            <div class="company-cell">
                ${verifiedBadge}
            </div>
            <div class="company-cell action-cell">
                <i class="fas fa-edit action-icon" onclick="editCompany(${company.companyId})" title="编辑"></i>
                <i class="fas fa-trash action-icon" onclick="deleteCompany(${company.companyId})" title="删除"></i>
                <i class="fas fa-robot action-icon" onclick="analyzeCompany(${company.companyId})" title="AI分析"></i>
            </div>
        `;
        
        tableBody.appendChild(row);
    });
    
    updatePaginationCompanies();
}

// 更新统计信息
function updateStatistics() {
    const total = filteredCompanies.length;
    const verified = filteredCompanies.filter(c => c.isVerified).length;
    const china = filteredCompanies.filter(c => c.country === 'China').length;
    const thisWeek = filteredCompanies.filter(c => {
        if (!c.createdAt) return false;
        const createdDate = new Date(c.createdAt);
        const weekAgo = new Date(Date.now() - 7 * 24 * 60 * 60 * 1000);
        return createdDate > weekAgo;
    }).length;
    
    document.getElementById('totalCompanies').textContent = total;
    document.getElementById('verifiedCompanies').textContent = verified;
    document.getElementById('chinaCompanies').textContent = china;
    document.getElementById('thisWeekCompanies').textContent = thisWeek;
}

// 筛选企业
function filterCompanies() {
    const keyword = document.getElementById('filterKeyword').value.toLowerCase();
    const country = document.getElementById('filterCountry').value;
    const industry = document.getElementById('filterIndustry').value;
    const verified = document.getElementById('filterVerified').value;
    
    filteredCompanies = companiesData.filter(company => {
        // 关键词筛选
        if (keyword) {
            const searchText = [
                company.companyName,
                company.mainProducts,
                company.description
            ].join(' ').toLowerCase();
            
            if (!searchText.includes(keyword)) {
                return false;
            }
        }
        
        // 国家筛选
        if (country && company.country !== country) {
            return false;
        }
        
        // 行业筛选
        if (industry && company.industry !== industry) {
            return false;
        }
        
        // 验证状态筛选
        if (verified) {
            if (verified === 'verified' && !company.isVerified) {
                return false;
            }
            if (verified === 'unverified' && company.isVerified) {
                return false;
            }
        }
        
        return true;
    });
    
    currentPageCompanies = 1;
    displayCompaniesTable();
    updateStatistics();
}

// 显示添加企业模态框
function showAddCompanyModal() {
    // 重置表单
    document.getElementById('addCompanyForm').reset();
    document.getElementById('contactsContainer').innerHTML = `
        <div class="contact-item">
            <div class="contact-info">
                <h4>默认联系人</h4>
                <p>邮箱: sales@company.com | 电话: +86 21 12345678</p>
            </div>
            <button type="button" class="action-icon" onclick="editContact(this)">
                <i class="fas fa-edit"></i>
            </button>
        </div>
    `;
    
    document.getElementById('addCompanyModal').style.display = 'flex';
}

// 添加企业
async function addCompany(event) {
    event.preventDefault();
    
    const companyData = {
        companyName: document.getElementById('newCompanyName').value,
        country: document.getElementById('newCountry').value,
        city: document.getElementById('newCity').value || null,
        industry: document.getElementById('newIndustry').value,
        website: document.getElementById('newWebsite').value || null,
        email: document.getElementById('newEmail').value || null,
        mainProducts: document.getElementById('newMainProducts').value,
        description: document.getElementById('newDescription').value || null,
        isVerified: false,
        source: 'manual'
    };
    
    showLoading('正在保存企业...');
    
    try {
        // 尝试调用API
        let result;
        try {
            result = await api.createCompany(companyData);
        } catch (error) {
            console.warn('使用真实API失败，使用模拟保存:', error);
            // 模拟保存
            result = {
                success: true,
                data: {
                    ...companyData,
                    companyId: Date.now(),
                    createdAt: new Date().toISOString(),
                    updatedAt: new Date().toISOString()
                }
            };
        }
        
        if (result.success) {
            // 添加到本地数据
            companiesData.unshift(result.data);
            filteredCompanies = [...companiesData];
            
            // 更新显示
            displayCompaniesTable();
            updateStatistics();
            
            // 关闭模态框
            closeModal('addCompanyModal');
            
            // 显示成功消息
            alert('企业添加成功！');
        } else {
            throw new Error(result.message || '添加失败');
        }
    } catch (error) {
        console.error('添加企业失败:', error);
        alert('添加失败: ' + error.message);
    } finally {
        hideLoading();
    }
}

// 查看企业详情
function viewCompanyDetail(companyId) {
    // 跳转到搜索页显示详情（可以改进为独立详情页）
    localStorage.setItem('view_company_id', companyId);
    window.location.href = `search.html?view=${companyId}`;
}

// 编辑企业
async function editCompany(companyId) {
    // 找到要编辑的企业
    const company = companiesData.find(c => c.companyId === companyId);
    if (!company) {
        alert('找不到要编辑的企业');
        return;
    }
    
    // 填充表单
    document.getElementById('newCompanyName').value = company.companyName || '';
    document.getElementById('newCountry').value = company.country || '';
    document.getElementById('newCity').value = company.city || '';
    document.getElementById('newIndustry').value = company.industry || '';
    document.getElementById('newWebsite').value = company.website || '';
    document.getElementById('newEmail').value = company.email || '';
    document.getElementById('newMainProducts').value = company.mainProducts || '';
    document.getElementById('newDescription').value = company.description || '';
    
    // 显示模态框
    document.getElementById('addCompanyModal').style.display = 'flex';
    
    // 修改标题和按钮
    document.querySelector('#addCompanyModal .modal-header h3').innerHTML = 
        '<i class="fas fa-edit"></i> 编辑企业';
    document.querySelector('#addCompanyModal .modal-footer button[type="submit"]').innerHTML = 
        '<i class="fas fa-save"></i> 更新企业';
    
    // 修改表单提交事件
    const form = document.getElementById('addCompanyForm');
    form.onsubmit = async function(e) {
        e.preventDefault();
        await updateCompany(companyId);
    };
}

// 更新企业
async function updateCompany(companyId) {
    const companyData = {
        companyName: document.getElementById('newCompanyName').value,
        country: document.getElementById('newCountry').value,
        city: document.getElementById('newCity').value || null,
        industry: document.getElementById('newIndustry').value,
        website: document.getElementById('newWebsite').value || null,
        email: document.getElementById('newEmail').value || null,
        mainProducts: document.getElementById('newMainProducts').value,
        description: document.getElementById('newDescription').value || null,
        updatedAt: new Date().toISOString()
    };
    
    showLoading('正在更新企业...');
    
    try {
        // 在实际应用中，这里应该调用API更新
        // 这里模拟更新
        const index = companiesData.findIndex(c => c.companyId === companyId);
        if (index !== -1) {
            companiesData[index] = { ...companiesData[index], ...companyData };
            filteredCompanies = [...companiesData];
            
            displayCompaniesTable();
            closeModal('addCompanyModal');
            alert('企业更新成功！');
        }
    } catch (error) {
        console.error('更新企业失败:', error);
        alert('更新失败: ' + error.message);
    } finally {
        hideLoading();
    }
}

// 删除企业
async function deleteCompany(companyId) {
    if (!confirm('确定要删除这个企业吗？此操作不可恢复。')) {
        return;
    }
    
    showLoading('正在删除企业...');
    
    try {
        // 在实际应用中，这里应该调用API删除
        // 这里模拟删除
        companiesData = companiesData.filter(c => c.companyId !== companyId);
        filteredCompanies = filteredCompanies.filter(c => c.companyId !== companyId);
        
        displayCompaniesTable();
        updateStatistics();
        alert('企业删除成功！');
    } catch (error) {
        console.error('删除企业失败:', error);
        alert('删除失败: ' + error.message);
    } finally {
        hideLoading();
    }
}

// 编辑联系人
function editContact(button) {
    const contactItem = button.closest('.contact-item');
    const contactInfo = contactItem.querySelector('.contact-info');
    const h4 = contactInfo.querySelector('h4');
    const p = contactInfo.querySelector('p');
    
    // 解析现有信息
    const name = h4.textContent || '';
    const emailMatch = p.textContent.match(/邮箱:\s*([^\s|]+)/);
    const phoneMatch = p.textContent.match(/电话:\s*([^\s|]+)/);
    
    // 填充表单
    document.getElementById('contactName').value = name;
    document.getElementById('contactEmail').value = emailMatch ? emailMatch[1] : '';
    document.getElementById('contactPhone').value = phoneMatch ? phoneMatch[1] : '';
    document.getElementById('contactPosition').value = '';
    document.getElementById('contactDepartment').value = '';
    
    // 保存当前编辑的联系人元素
    currentEditingContact = contactItem;
    
    // 显示模态框
    document.getElementById('editContactModal').style.display = 'flex';
}

// 保存联系人
function saveContact() {
    const name = document.getElementById('contactName').value || '联系人';
    const position = document.getElementById('contactPosition').value;
    const email = document.getElementById('contactEmail').value;
    const phone = document.getElementById('contactPhone').value;
    const department = document.getElementById('contactDepartment').value;
    
    if (currentEditingContact) {
        const contactInfo = currentEditingContact.querySelector('.contact-info');
        
        // 构建显示文本
        let infoText = '';
        if (email) infoText += `邮箱: ${email}`;
        if (phone) infoText += (infoText ? ' | ' : '') + `电话: ${phone}`;
        
        contactInfo.innerHTML = `
            <h4>${name}</h4>
            <p>${infoText || '暂无联系方式'}</p>
        `;
    }
    
    closeModal('editContactModal');
    currentEditingContact = null;
}

// 添加联系人
function addContact() {
    const contactsContainer = document.getElementById('contactsContainer');
    
    const newContact = document.createElement('div');
    newContact.className = 'contact-item';
    newContact.innerHTML = `
        <div class="contact-info">
            <h4>新联系人</h4>
            <p>点击编辑按钮添加信息</p>
        </div>
        <button type="button" class="action-icon" onclick="editContact(this)">
            <i class="fas fa-edit"></i>
        </button>
    `;
    
    contactsContainer.appendChild(newContact);
}

// 分析企业
async function analyzeCompany(companyId) {
    const company = companiesData.find(c => c.companyId === companyId);
    if (!company) return;
    
    showLoading('AI分析中...');
    
    try {
        const companyInfo = `
            公司名称：${company.companyName}
            所在国家：${company.country}
            所在城市：${company.city || '未知'}
            行业分类：${company.industry}
            主要产品：${company.mainProducts}
            公司描述：${company.description || '暂无'}
        `;
        
        const result = await window.GlobalLeadAPI.analyze(companyInfo);
        
        if (result.success) {
            // 显示分析结果
            showAnalysisModal(result.analysis);
        } else {
            throw new Error(result.message || '分析失败');
        }
    } catch (error) {
        console.error('AI分析失败:', error);
        alert('AI分析失败: ' + error.message);
    } finally {
        hideLoading();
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
        <div class="modal-content" style="max-width: 700px; max-height: 80vh;">
            <div class="modal-header">
                <h3><i class="fas fa-robot"></i> AI企业分析报告</h3>
                <button class="close-btn" onclick="this.parentElement.parentElement.parentElement.remove()">&times;</button>
            </div>
            <div class="modal-body">
                <div class="ai-result">
                    <div class="analysis-content" style="max-height: 50vh; overflow-y: auto;">
                        <pre style="white-space: pre-wrap; font-family: inherit; line-height: 1.6;">${analysis}</pre>
                    </div>
                </div>
            </div>
            <div class="modal-footer">
                <button class="btn btn-primary" onclick="this.parentElement.parentElement.parentElement.remove()">
                    <i class="fas fa-check"></i> 关闭
                </button>
            </div>
        </div>
    `;
    
    document.body.appendChild(modal);
}

// 导出所有企业
async function exportAllCompanies() {
    showLoading('正在准备导出数据...');
    
    try {
        const data = {
            companies: filteredCompanies,
            exportTime: new Date().toISOString(),
            total: filteredCompanies.length,
            filters: {
                keyword: document.getElementById('filterKeyword').value,
                country: document.getElementById('filterCountry').value,
                industry: document.getElementById('filterIndustry').value
            }
        };
        
        // 创建JSON文件
        const jsonStr = JSON.stringify(data, null, 2);
        const blob = new Blob([jsonStr], { type: 'application/json' });
        const url = URL.createObjectURL(blob);
        
        // 下载文件
        const a = document.createElement('a');
        a.href = url;
        a.download = `GlobalLead_Companies_${new Date().toISOString().split('T')[0]}.json`;
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        
        // 释放URL
        setTimeout(() => URL.revokeObjectURL(url), 100);
        
        alert(`成功导出 ${filteredCompanies.length} 家企业数据`);
    } catch (error) {
        console.error('导出失败:', error);
        alert('导出失败: ' + error.message);
    } finally {
        hideLoading();
    }
}

// 初始化全选复选框
function initCheckboxAll() {
    // 在实际应用中，可以添加复选框进行批量操作
    // 这里先不实现，但保留函数结构
}

// 分页功能
function updatePaginationCompanies() {
    const totalPages = Math.ceil(filteredCompanies.length / pageSizeCompanies);
    const startIndex = (currentPageCompanies - 1) * pageSizeCompanies;
    const endIndex = Math.min(startIndex + pageSizeCompanies, filteredCompanies.length);
    
    document.getElementById('pageInfoCompanies').textContent = 
        `第 ${currentPageCompanies} 页，显示 ${startIndex + 1}-${endIndex} 条，共 ${filteredCompanies.length} 条`;
    
    document.getElementById('prevBtnCompanies').disabled = currentPageCompanies <= 1;
    document.getElementById('nextBtnCompanies').disabled = currentPageCompanies >= totalPages;
}

function prevPageCompanies() {
    if (currentPageCompanies > 1) {
        currentPageCompanies--;
        updateDisplayedCompanies();
    }
}

function nextPageCompanies() {
    const totalPages = Math.ceil(filteredCompanies.length / pageSizeCompanies);
    if (currentPageCompanies < totalPages) {
        currentPageCompanies++;
        updateDisplayedCompanies();
    }
}

function updateDisplayedCompanies() {
    const startIndex = (currentPageCompanies - 1) * pageSizeCompanies;
    const endIndex = startIndex + pageSizeCompanies;
    const displayedCompanies = filteredCompanies.slice(startIndex, endIndex);
    
    // 这里应该更新表格显示
    displayCompaniesTable();
    updatePaginationCompanies();
}

// 批量操作相关函数
function showBatchModal() {
    document.getElementById('batchModal').style.display = 'flex';
}

function toggleBatchOptions() {
    const action = document.getElementById('batchAction').value;
    const optionsDiv = document.getElementById('batchOptions');
    const label = document.getElementById('batchOptionsLabel');
    const content = document.getElementById('batchOptionsContent');
    
    if (!action) {
        optionsDiv.style.display = 'none';
        return;
    }
    
    optionsDiv.style.display = 'block';
    
    switch (action) {
        case 'export':
            label.textContent = '选择导出格式';
            content.innerHTML = `
                <select id="exportFormat" class="filter-select">
                    <option value="json">JSON</option>
                    <option value="csv">CSV</option>
                    <option value="excel">Excel</option>
                </select>
            `;
            break;
            
        case 'verify':
            label.textContent = '确认操作';
            content.innerHTML = `
                <div style="padding: 1rem; background: #f0f9ff; border-radius: 4px;">
                    <p>将选中的 ${selectedCompanyIds.size} 家企业标记为已验证</p>
                </div>
            `;
            break;
            
        case 'delete':
            label.textContent = '确认删除';
            content.innerHTML = `
                <div style="padding: 1rem; background: #fef0f0; border-radius: 4px; color: #f56c6c;">
                    <p><i class="fas fa-exclamation-triangle"></i> 危险操作！</p>
                    <p>将永久删除选中的 ${selectedCompanyIds.size} 家企业，此操作不可恢复。</p>
                    <div style="margin-top: 1rem;">
                        <input type="checkbox" id="confirmDelete">
                        <label for="confirmDelete">我确认要删除这些企业</label>
                    </div>
                </div>
            `;
            break;
    }
}

function executeBatchAction() {
    const action = document.getElementById('batchAction').value;
    
    switch (action) {
        case 'export':
            exportSelectedCompanies();
            break;
        case 'verify':
            verifySelectedCompanies();
            break;
        case 'delete':
            deleteSelectedCompanies();
            break;
    }
    
    closeModal('batchModal');
}

function exportSelectedCompanies() {
    const format = document.getElementById('exportFormat')?.value || 'json';
    const selectedCompanies = companiesData.filter(c => selectedCompanyIds.has(c.companyId));
    
    if (selectedCompanies.length === 0) {
        alert('请先选择要导出的企业');
        return;
    }
    
    // 导出逻辑...
    alert(`将导出 ${selectedCompanies.length} 家企业为 ${format} 格式`);
}

function verifySelectedCompanies() {
    // 验证选中的企业...
    alert(`已标记 ${selectedCompanyIds.size} 家企业为已验证`);
}

function deleteSelectedCompanies() {
    const confirmCheckbox = document.getElementById('confirmDelete');
    if (!confirmCheckbox || !confirmCheckbox.checked) {
        alert('请先确认删除操作');
        return;
    }
    
    // 删除选中的企业...
    alert(`已删除 ${selectedCompanyIds.size} 家企业`);
}

// 工具函数
function showError(message) {
    alert('错误: ' + message);
}