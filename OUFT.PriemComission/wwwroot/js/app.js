// ============== Глобальные переменные ==============
const API_BASE = '/api';
let token = localStorage.getItem('token');
let isSaving = false;
let isSavingApp = false;
let isSavingSpecialty = false;
let isCalculating = false;
let isGenerating = false;
let isDeleting = false;

// ============== ПРОВЕРКА РОЛИ ==============
function getCurrentUserRole() {
    return localStorage.getItem('userRole') || 'Employee';
}

function isAdmin() {
    return getCurrentUserRole() === 'Admin';
}

function isEmployee() {
    return getCurrentUserRole() === 'Employee';
}

// ============== Инициализация ==============
document.addEventListener('DOMContentLoaded', function () {
    checkAuth();
});

// ============== Функции авторизации ==============
async function login(username, password) {
    try {
        const response = await fetch(`${API_BASE}/auth/login`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ username, password })
        });

        if (!response.ok) {
            const error = await response.json();
            throw new Error(error.message || 'Неверный логин или пароль');
        }

        const data = await response.json();
        localStorage.setItem('token', data.token);
        localStorage.setItem('username', data.username);

        const isAdminUser = data.roles && data.roles.includes('Admin');
        localStorage.setItem('userRole', isAdminUser ? 'Admin' : 'Employee');
        localStorage.setItem('isLoggedIn', 'true');
        token = data.token;

        return data;
    } catch (error) {
        throw error;
    }
}

function getAuthHeaders() {
    const token = localStorage.getItem('token');
    return {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${token}`
    };
}

function logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('username');
    localStorage.removeItem('userRole');
    localStorage.removeItem('isLoggedIn');
    token = null;
    location.reload();
}

// ============== Проверка авторизации ==============
function checkAuth() {
    const isLoggedIn = localStorage.getItem('isLoggedIn');
    const token = localStorage.getItem('token');

    if (!isLoggedIn || !token) {
        showLoginDialog();
    } else {
        const username = localStorage.getItem('username') || 'Сотрудник';
        document.getElementById('userDisplay').textContent = username;
        loadAllData();
    }
}

function showLoginDialog() {
    const login = prompt('Введите логин:');
    if (login === null) return;

    const password = prompt('Введите пароль:');
    if (password === null) return;

    loginUser(login, password);
}

async function loginUser(username, password) {
    try {
        const data = await login(username, password);
        document.getElementById('userDisplay').textContent = data.username;
        showSuccess(`Добро пожаловать, ${data.username}!`);
        await loadAllData();
    } catch (error) {
        alert(`Ошибка входа: ${error.message}`);
        showLoginDialog();
    }
}

async function loadAllData() {
    await loadAbiturients();
    await loadApplications();
    await loadSpecialties();
    await loadSpecialtiesForSelects();
    await updateStats();
    await loadReports();
    await loadAuditLogs();

    hideElementsForEmployee();

    setupEventListeners();
}

// ============== СКРЫТИЕ ЭЛЕМЕНТОВ ДЛЯ СОТРУДНИКОВ ==============
function hideElementsForEmployee() {
    if (isEmployee()) {
        const addSpecialtyBtn = document.getElementById('addSpecialtyBtn');
        if (addSpecialtyBtn) addSpecialtyBtn.style.display = 'none';

        const clearAllBtn = document.querySelector('[onclick="clearAllData()"]');
        if (clearAllBtn) clearAllBtn.style.display = 'none';

        const clearAuditBtn = document.getElementById('clearAuditBtn');
        if (clearAuditBtn) clearAuditBtn.style.display = 'none';

        document.querySelectorAll('#specialtiesBody .btn-outline-primary, #specialtiesBody .btn-outline-danger')
            .forEach(btn => btn.style.display = 'none');
    }
}

// ============== Выход ==============
document.getElementById('logoutBtn')?.addEventListener('click', function () {
    logout();
});

// ============== Загрузка данных ==============
async function loadAbiturients() {
    try {
        const response = await fetch(`${API_BASE}/abiturients`, {
            headers: getAuthHeaders()
        });
        if (!response.ok) throw new Error('Ошибка загрузки');
        const data = await response.json();
        renderAbiturients(data);
    } catch (error) {
        console.error('Ошибка:', error);
        showError('Не удалось загрузить список абитуриентов');
    }
}

async function loadApplications() {
    try {
        const response = await fetch(`${API_BASE}/applications`, {
            headers: getAuthHeaders()
        });
        if (!response.ok) throw new Error('Ошибка загрузки');
        const data = await response.json();
        renderApplications(data);
    } catch (error) {
        console.error('Ошибка:', error);
        showError('Не удалось загрузить список заявлений');
    }
}

async function loadSpecialties() {
    try {
        const response = await fetch(`${API_BASE}/specialties`, {
            headers: getAuthHeaders()
        });
        if (!response.ok) throw new Error('Ошибка загрузки');
        const data = await response.json();
        renderSpecialties(data);
    } catch (error) {
        console.error('Ошибка:', error);
        showError('Не удалось загрузить список специальностей');
    }
}

async function loadSpecialtiesForSelects() {
    try {
        const response = await fetch(`${API_BASE}/specialties`, {
            headers: getAuthHeaders()
        });
        if (!response.ok) throw new Error('Ошибка загрузки');
        const data = await response.json();

        const select = document.getElementById('appSpecialtySelect');
        if (select) {
            select.innerHTML = '<option value="">Выберите специальность</option>';
            data.forEach(s => {
                const option = document.createElement('option');
                option.value = s.id;
                const departmentLabel = s.department === 'Бюджетное отделение' ? '📗' : '📘';
                option.textContent = `${departmentLabel} ${s.code} - ${s.name} (${s.studyForm})`;
                select.appendChild(option);
            });
        }

        const ratingSelect = document.getElementById('ratingSpecialtySelect');
        if (ratingSelect) {
            ratingSelect.innerHTML = '<option value="">Выберите специальность</option>';
            data.forEach(s => {
                const option = document.createElement('option');
                option.value = s.id;
                option.textContent = `${s.code} - ${s.name}`;
                ratingSelect.appendChild(option);
            });
        }
    } catch (error) {
        console.error('Ошибка:', error);
    }
}

async function loadAbiturientsForSelect() {
    try {
        const response = await fetch(`${API_BASE}/abiturients`, {
            headers: getAuthHeaders()
        });
        if (!response.ok) throw new Error('Ошибка загрузки');
        const data = await response.json();

        const select = document.getElementById('appAbiturientSelect');
        if (select) {
            select.innerHTML = '<option value="">Выберите абитуриента</option>';
            data.forEach(a => {
                const option = document.createElement('option');
                option.value = a.id;
                option.textContent = a.fullName || `${a.lastName} ${a.firstName}`;
                select.appendChild(option);
            });
        }
    } catch (error) {
        console.error('Ошибка:', error);
    }
}

// ============== Обновление данных ==============
function refreshData() {
    showSuccess('Обновление данных...');
    loadAllData();
}

function refreshSpecialties() {
    showSuccess('Обновление специальностей...');
    loadSpecialties();
    loadSpecialtiesForSelects();
    updateStats();
}

// ============== Отрисовка данных ==============
function renderAbiturients(data) {
    const tbody = document.getElementById('abiturientsBody');
    if (!tbody) return;

    if (!data || data.length === 0) {
        tbody.innerHTML = '<tr><td colspan="5" class="text-center py-4 text-muted"><i class="bi bi-inbox fs-3 d-block mb-2"></i>Нет добавленных абитуриентов</td></tr>';
        return;
    }

    tbody.innerHTML = data.map((item, index) => `
        <tr>
            <td>${index + 1}</td>
            <td><span class="fw-medium">${item.fullName || item.lastName + ' ' + item.firstName}</span></td>
            <td>${item.phone || '-'}</td>
            <td><span class="badge bg-primary bg-opacity-10 text-primary fw-bold">${item.applicationsCount || 0}</span></td>
            <td>
                <button class="btn btn-outline-primary btn-sm me-1" onclick="viewAbiturient(${item.id})" title="Просмотр">
                    <i class="bi bi-eye"></i>
                </button>
                <button class="btn btn-outline-danger btn-sm" onclick="deleteAbiturient(${item.id})" title="Удалить">
                    <i class="bi bi-trash3"></i>
                </button>
            </td>
        </tr>
    `).join('');
}

function renderApplications(data) {
    const tbody = document.getElementById('applicationsBody');
    if (!tbody) return;

    if (!data || data.length === 0) {
        tbody.innerHTML = '<tr><td colspan="8" class="text-center py-4 text-muted"><i class="bi bi-inbox fs-3 d-block mb-2"></i>Нет добавленных заявлений</td></tr>';
        return;
    }

    tbody.innerHTML = data.map((item, index) => {
        const hasBenefits = item.benefits && item.benefits.length > 0;
        const benefitCount = hasBenefits ? item.benefits.length : 0;

        let benefitsHtml = '';
        if (hasBenefits) {
            const benefitNames = item.benefits.map(b => b.benefitCategoryName || 'Без названия').join(', ');
            benefitsHtml = `<button class="btn btn-warning btn-sm" onclick="manageBenefits(${item.id})" title="Управление льготами: ${benefitNames}" style="border-radius: 6px;">
                <i class="bi bi-star-fill"></i>
                <span class="badge bg-dark text-white ms-1" style="font-size: 0.7rem;">${benefitCount}</span>
            </button>`;
        } else {
            benefitsHtml = `<button class="btn btn-outline-secondary btn-sm" onclick="manageBenefits(${item.id})" title="Добавить льготы" style="border-radius: 6px;">
                <i class="bi bi-star"></i>
            </button>`;
        }

        return `
            <tr>
                <td>${index + 1}</td>
                <td><span class="fw-medium">${item.abiturientFullName || 'Не указан'}</span></td>
                <td>${item.specialtyName}</td>
                <td>${item.studyForm}</td>
                <td>${new Date(item.applicationDate).toLocaleDateString()}</td>
                <td>
                    <span class="badge ${item.hasOriginalCertificate ? 'bg-success' : 'bg-warning text-dark'}">
                        ${item.hasOriginalCertificate ? '✅ Оригинал' : '📄 Копия'}
                    </span>
                </td>
                <td>${benefitsHtml}</td>
                <td>
                    <button class="btn btn-outline-primary btn-sm me-1" onclick="editApplication(${item.id})" title="Редактировать" style="border-radius: 6px;">
                        <i class="bi bi-pencil"></i>
                    </button>
                    <button class="btn btn-outline-danger btn-sm" onclick="deleteApplication(${item.id})" title="Удалить" style="border-radius: 6px;">
                        <i class="bi bi-trash3"></i>
                    </button>
                </td>
            </tr>
        `;
    }).join('');
}

function renderSpecialties(data) {
    const tbody = document.getElementById('specialtiesBody');
    if (!tbody) return;

    if (!data || data.length === 0) {
        tbody.innerHTML = '<tr><td colspan="7" class="text-center py-4 text-muted"><i class="bi bi-inbox fs-3 d-block mb-2"></i>Нет добавленных специальностей</td></tr>';
        return;
    }

    const isAdminUser = isAdmin();

    tbody.innerHTML = data.map(item => {
        const isBudget = item.department === 'Бюджетное отделение';
        const isCommercial = item.department === 'Коммерческое отделение';
        const isDistance = item.studyForm === 'Заочная';

        let departmentBadge = '';
        if (isBudget) {
            departmentBadge = '<span class="badge bg-success"><i class="bi bi-check-circle me-1"></i>Бюджет</span>';
        } else if (isCommercial) {
            departmentBadge = '<span class="badge bg-warning text-dark"><i class="bi bi-coin me-1"></i>Коммерция</span>';
        }

        let formBadge = '';
        if (isDistance) {
            formBadge = '<span class="badge bg-info text-dark"><i class="bi bi-clock me-1"></i>Заочная</span>';
        } else {
            formBadge = '<span class="badge bg-primary"><i class="bi bi-sun me-1"></i>Очная</span>';
        }

        let actionsHtml = '';
        if (isAdminUser) {
            actionsHtml = `
                <button class="btn btn-outline-primary btn-sm me-1" onclick="editSpecialty(${item.id})" title="Редактировать">
                    <i class="bi bi-pencil"></i>
                </button>
                <button class="btn btn-outline-danger btn-sm" onclick="deleteSpecialty(${item.id})" title="Удалить">
                    <i class="bi bi-trash3"></i>
                </button>
            `;
        } else {
            actionsHtml = '<span class="text-muted" style="font-size: 0.8rem;">—</span>';
        }

        return `
            <tr>
                <td><code class="fw-bold">${item.code}</code></td>
                <td><span class="fw-medium">${item.name}</span></td>
                <td>${departmentBadge}</td>
                <td>${formBadge}</td>
                <td class="text-center">
                    ${item.budgetPlaces > 0
                ? `<span class="badge bg-success bg-opacity-10 text-success fw-bold fs-6">${item.budgetPlaces}</span>`
                : '<span class="text-muted">—</span>'}
                </td>
                <td class="text-center">
                    ${item.paidPlaces > 0
                ? `<span class="badge bg-warning bg-opacity-10 text-warning fw-bold fs-6">${item.paidPlaces}</span>`
                : '<span class="text-muted">—</span>'}
                </td>
                <td class="text-center">${actionsHtml}</td>
            </tr>
        `;
    }).join('');
}

function renderRating(data) {
    const tbody = document.getElementById('ratingBody');
    if (!tbody) return;

    if (!data || data.length === 0) {
        tbody.innerHTML = '<tr><td colspan="5" class="text-center py-4 text-muted"><i class="bi bi-inbox fs-3 d-block mb-2"></i>Нет данных для отображения</td></tr>';
        return;
    }

    tbody.innerHTML = data.map(item => `
        <tr class="${item.isRecommended ? 'table-success' : ''}">
            <td><strong>${item.place}</strong></td>
            <td><span class="fw-medium">${item.fullName}</span></td>
            <td><span class="fw-bold">${(item.totalScore || 0).toFixed(2)}</span></td>
            <td>${item.isOriginal ? '✅' : '❌'}</td>
            <td>
                <span class="badge ${item.isRecommended ? 'bg-success' : 'bg-secondary'}">
                    ${item.isRecommended ? '✅ Рекомендован' : '❌ Не рекомендован'}
                </span>
            </td>
        </tr>
    `).join('');
}

function renderReportSpecialties(data) {
    const tbody = document.getElementById('reportSpecialtyBody');
    if (!tbody) return;

    if (!data || data.length === 0) {
        tbody.innerHTML = '<tr><td colspan="6" class="text-center">Нет данных</td></tr>';
        return;
    }

    tbody.innerHTML = data.map(item => `
        <tr>
            <td><code>${item.code}</code></td>
            <td>${item.name}</td>
            <td class="text-center"><span class="badge bg-primary">${item.applicationsCount}</span></td>
            <td class="text-center"><span class="badge bg-info">${item.recommendedCount}</span></td>
            <td class="text-center"><span class="badge bg-success">${item.enrolledCount}</span></td>
            <td class="text-center"><span class="badge bg-danger">${item.rejectedCount}</span></td>
        </tr>
    `).join('');
}

function renderAuditLogs(data) {
    const tbody = document.getElementById('auditBody');
    if (!tbody) return;

    if (!data || data.length === 0) {
        tbody.innerHTML = '<tr><td colspan="6" class="text-center">Журнал действий пуст</td></tr>';
        return;
    }

    tbody.innerHTML = data.map(item => `
        <tr>
            <td style="font-size: 0.85rem;">${new Date(item.timestamp).toLocaleString()}</td>
            <td><span class="badge bg-primary">${item.userName}</span></td>
            <td><span class="badge ${getActionBadgeClass(item.action)}">${item.action}</span></td>
            <td>${item.entityType || '-'}</td>
            <td>${item.entityId || '-'}</td>
            <td style="font-size: 0.85rem;">${item.details || '-'}</td>
        </tr>
    `).join('');
}

function getActionBadgeClass(action) {
    const map = {
        'Добавление': 'bg-success',
        'Редактирование': 'bg-warning text-dark',
        'Удаление': 'bg-danger',
        'Просмотр': 'bg-info text-dark',
        'Вход': 'bg-primary',
        'Выход': 'bg-secondary',
        'Создание приказа': 'bg-success',
        'Экспорт': 'bg-info text-dark',
        'Очистка': 'bg-danger'
    };
    return map[action] || 'bg-secondary';
}

// ============== Вспомогательные функции ==============
function getStatusBadgeClass(status) {
    const map = {
        'Active': 'bg-primary',
        'Enrolled': 'bg-success',
        'Rejected': 'bg-danger',
        'Recommended': 'bg-info'
    };
    return map[status] || 'bg-secondary';
}

function getStatusText(status) {
    const map = {
        'Active': 'Активное',
        'Enrolled': 'Зачислен',
        'Rejected': 'Отказ',
        'Recommended': 'Рекомендован'
    };
    return map[status] || status;
}

// ============== Уведомления (TOAST) ==============
function showToast(message, type = 'success') {
    const oldToasts = document.querySelectorAll('.toast-notification');
    oldToasts.forEach(t => t.remove());

    let container = document.getElementById('toastContainer');
    if (!container) {
        container = document.createElement('div');
        container.id = 'toastContainer';
        container.style.cssText = `
            position: fixed;
            top: 20px;
            right: 20px;
            z-index: 9999;
            display: flex;
            flex-direction: column;
            gap: 10px;
            max-width: 400px;
            width: 100%;
            pointer-events: none;
        `;
        document.body.appendChild(container);
    }

    const toast = document.createElement('div');
    toast.className = 'toast-notification';

    const isSuccess = type === 'success';
    const bgColor = isSuccess ? '#28a745' : '#dc3545';
    const icon = isSuccess ? 'bi-check-circle-fill' : 'bi-x-circle-fill';

    toast.style.cssText = `
        background: white;
        border-radius: 12px;
        padding: 16px 20px;
        box-shadow: 0 8px 30px rgba(0,0,0,0.15);
        border-left: 5px solid ${bgColor};
        display: flex;
        align-items: center;
        gap: 12px;
        animation: slideInRight 0.4s ease forwards;
        pointer-events: auto;
        font-size: 0.95rem;
        font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
    `;

    toast.innerHTML = `
        <i class="bi ${icon}" style="color: ${bgColor}; font-size: 1.5rem; flex-shrink: 0;"></i>
        <span style="flex: 1; color: #333; line-height: 1.4;">${message}</span>
        <button onclick="this.parentElement.remove()" style="
            background: none;
            border: none;
            font-size: 1.2rem;
            color: #999;
            cursor: pointer;
            padding: 0 4px;
            flex-shrink: 0;
        ">&times;</button>
    `;

    container.appendChild(toast);

    setTimeout(() => {
        if (toast.parentNode) {
            toast.style.animation = 'slideOutRight 0.3s ease forwards';
            setTimeout(() => {
                if (toast.parentNode) toast.remove();
            }, 300);
        }
    }, 4000);
}

function showSuccess(message) {
    showToast(message, 'success');
}

function showError(message) {
    showToast(message, 'error');
}

// ============== СТАТИСТИКА ==============
async function updateStats() {
    try {
        const abiturientsResponse = await fetch(`${API_BASE}/abiturients`, {
            headers: getAuthHeaders()
        });
        if (abiturientsResponse.ok) {
            const abiturients = await abiturientsResponse.json();
            const badge1 = document.getElementById('statAbiturientsBadge');
            if (badge1) badge1.textContent = abiturients.length || 0;
        }

        const applicationsResponse = await fetch(`${API_BASE}/applications`, {
            headers: getAuthHeaders()
        });
        if (applicationsResponse.ok) {
            const applications = await applicationsResponse.json();
            const badge2 = document.getElementById('statApplicationsBadge');
            if (badge2) badge2.textContent = applications.length || 0;
        }

        const specialtiesResponse = await fetch(`${API_BASE}/specialties`, {
            headers: getAuthHeaders()
        });
        if (specialtiesResponse.ok) {
            const specialties = await specialtiesResponse.json();
            const badge3 = document.getElementById('statSpecialtiesBadge');
            if (badge3) badge3.textContent = specialties.length || 0;
        }

    } catch (error) {
        console.warn('Не удалось загрузить статистику:', error.message);
    }
}

// ============== АУДИТ (ЖУРНАЛ ДЕЙСТВИЙ) ==============
async function loadAuditLogs() {
    try {
        const response = await fetch(`${API_BASE}/audit`, {
            headers: getAuthHeaders()
        });
        if (!response.ok) {
            if (response.status === 403) {
                const tbody = document.getElementById('auditBody');
                if (tbody) {
                    tbody.innerHTML = '<tr><td colspan="6" class="text-center text-muted">⛔ Доступ запрещен. Требуются права администратора.</td></tr>';
                }
                return;
            }
            throw new Error('Ошибка загрузки');
        }
        const data = await response.json();
        renderAuditLogs(data);

        const count = document.getElementById('auditCount');
        if (count) count.textContent = data.length || 0;

        const clearBtn = document.getElementById('clearAuditBtn');
        if (clearBtn) {
            clearBtn.style.display = isAdmin() ? 'inline-block' : 'none';
        }
    } catch (error) {
        console.error('Ошибка:', error);
        if (error.message !== 'Ошибка загрузки') {
            showError('Не удалось загрузить журнал действий');
        }
    }
}

async function addAuditLog(action, entityType, entityId, details) {
    try {
        const username = localStorage.getItem('username') || 'Неизвестный';
        const data = {
            userName: username,
            action: action,
            entityType: entityType || null,
            entityId: entityId || null,
            details: details || null
        };

        await fetch(`${API_BASE}/audit`, {
            method: 'POST',
            headers: getAuthHeaders(),
            body: JSON.stringify(data)
        });
    } catch (error) {
        console.error('Ошибка логирования:', error);
    }
}

async function clearAuditLogs() {
    if (!confirm('Очистить журнал действий?')) return;

    try {
        const response = await fetch(`${API_BASE}/audit/clear`, {
            method: 'DELETE',
            headers: getAuthHeaders()
        });
        if (!response.ok) throw new Error('Ошибка очистки');
        showSuccess('Журнал очищен');
        await loadAuditLogs();
    } catch (error) {
        console.error('Ошибка:', error);
        showError('Не удалось очистить журнал');
    }
}

// ============== ОБРАБОТЧИКИ ==============
function setupEventListeners() {
    document.getElementById('searchInput')?.addEventListener('input', function (e) {
        const query = e.target.value.trim();
        if (query.length >= 2) {
            searchAbiturients(query);
        } else if (query.length === 0) {
            loadAbiturients();
        }
    });

    const saveBtn = document.getElementById('saveAbiturientBtn');
    if (saveBtn) {
        const newSaveBtn = saveBtn.cloneNode(true);
        saveBtn.parentNode.replaceChild(newSaveBtn, saveBtn);
        newSaveBtn.addEventListener('click', function (e) {
            e.preventDefault();
            saveAbiturient();
        });
    }

    const saveAppBtn = document.getElementById('saveApplicationBtn');
    if (saveAppBtn) {
        const newSaveAppBtn = saveAppBtn.cloneNode(true);
        saveAppBtn.parentNode.replaceChild(newSaveAppBtn, saveAppBtn);
        newSaveAppBtn.addEventListener('click', function (e) {
            e.preventDefault();
            saveApplication();
        });
    }

    const saveSpecialtyBtn = document.getElementById('saveSpecialtyBtn');
    if (saveSpecialtyBtn) {
        const newBtn = saveSpecialtyBtn.cloneNode(true);
        saveSpecialtyBtn.parentNode.replaceChild(newBtn, saveSpecialtyBtn);
        newBtn.addEventListener('click', function (e) {
            e.preventDefault();
            saveSpecialty();
        });
    }

    const saveEditAppBtn = document.getElementById('saveEditApplicationBtn');
    if (saveEditAppBtn) {
        const newBtn = saveEditAppBtn.cloneNode(true);
        saveEditAppBtn.parentNode.replaceChild(newBtn, saveEditAppBtn);
        newBtn.addEventListener('click', function (e) {
            e.preventDefault();
            saveEditApplication();
        });
    }

    document.getElementById('addBenefitBtn')?.addEventListener('click', function () {
        addBenefit();
    });

    document.getElementById('benefitModal')?.addEventListener('show.bs.modal', function () {
        loadBenefitCategories();
    });

    const calcBtn = document.getElementById('calculateRatingBtn');
    if (calcBtn) {
        const newCalcBtn = calcBtn.cloneNode(true);
        calcBtn.parentNode.replaceChild(newCalcBtn, calcBtn);
        newCalcBtn.addEventListener('click', function () {
            calculateRating();
        });
    }

    const genBtn = document.getElementById('generateOrderBtn');
    if (genBtn) {
        const newGenBtn = genBtn.cloneNode(true);
        genBtn.parentNode.replaceChild(newGenBtn, genBtn);
        newGenBtn.addEventListener('click', function () {
            generateOrder();
        });
    }

    document.getElementById('abiturientModal')?.addEventListener('show.bs.modal', function () {
        document.getElementById('abiturientForm').reset();
    });

    document.getElementById('applicationModal')?.addEventListener('show.bs.modal', function () {
        loadAbiturientsForSelect();
    });

    document.getElementById('specialtyModal')?.addEventListener('show.bs.modal', function () {
        if (!this.dataset.editMode) {
            document.getElementById('specialtyForm').reset();
            document.getElementById('editSpecialtyId').value = 0;
            document.getElementById('specialtyModalTitle').textContent = 'Добавление специальности';
            document.getElementById('specialtyBudgetPlaces').value = 0;
            document.getElementById('specialtyPaidPlaces').value = 0;
        }
    });

    document.getElementById('specialtyModal')?.addEventListener('hidden.bs.modal', function () {
        this.dataset.editMode = '';
        document.getElementById('editSpecialtyId').value = 0;
    });

    document.getElementById('editApplicationModal')?.addEventListener('hidden.bs.modal', function () {
        document.getElementById('editApplicationId').value = 0;
        document.getElementById('editApplicationForm').reset();
    });
}

// ============== API ВЫЗОВЫ ==============
async function searchAbiturients(query) {
    try {
        const response = await fetch(`${API_BASE}/abiturients/search?q=${encodeURIComponent(query)}`, {
            headers: getAuthHeaders()
        });
        if (!response.ok) throw new Error('Ошибка поиска');
        const data = await response.json();
        renderAbiturients(data);
    } catch (error) {
        console.error('Ошибка:', error);
        showError('Ошибка при поиске');
    }
}

// ============== СОХРАНЕНИЕ АБИТУРИЕНТА ==============
async function saveAbiturient() {
    if (isSaving) return;
    isSaving = true;

    try {
        const data = {
            lastName: document.getElementById('lastName').value.trim(),
            firstName: document.getElementById('firstName').value.trim(),
            patronymic: document.getElementById('patronymic').value.trim() || null,
            birthDate: document.getElementById('birthDate').value || null,
            phone: document.getElementById('phone').value.trim() || null,
            email: document.getElementById('email').value.trim() || null,
            passportSeries: document.getElementById('passportSeries').value.trim() || null,
            passportNumber: document.getElementById('passportNumber').value.trim() || null,
            passportIssuedBy: document.getElementById('passportIssuedBy').value.trim() || null,
            passportIssueDate: document.getElementById('passportIssueDate').value || null,
            registrationAddress: document.getElementById('registrationAddress').value.trim() || null,
            snils: document.getElementById('snils').value.trim() || null,
            note: document.getElementById('note').value.trim() || null
        };

        if (!data.lastName || !data.firstName) {
            alert('Фамилия и Имя обязательны для заполнения');
            isSaving = false;
            return;
        }

        if (!data.birthDate) {
            alert('Дата рождения обязательна для заполнения');
            isSaving = false;
            return;
        }

        const response = await fetch(`${API_BASE}/abiturients`, {
            method: 'POST',
            headers: getAuthHeaders(),
            body: JSON.stringify(data)
        });

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(`Ошибка сервера: ${response.status} - ${errorText}`);
        }

        showSuccess('Абитуриент успешно добавлен');
        document.getElementById('abiturientModal').querySelector('.btn-close').click();
        document.getElementById('abiturientForm').reset();

        addAuditLog('Добавление', 'Абитуриент', null, `${data.lastName} ${data.firstName}`);

        await loadAbiturients();
        await updateStats();
        await loadReports();

    } catch (error) {
        console.error('Ошибка:', error);
        showError(`Ошибка при сохранении: ${error.message}`);
    } finally {
        isSaving = false;
    }
}

// ============== СОХРАНЕНИЕ ЗАЯВЛЕНИЯ ==============
async function saveApplication() {
    if (isSavingApp) return;
    isSavingApp = true;

    try {
        const abiturientId = document.getElementById('appAbiturientSelect').value;
        const specialtyId = document.getElementById('appSpecialtySelect').value;
        const averageScore = document.getElementById('appAverageScore').value;
        const egeScore = document.getElementById('appEgeScore').value;
        const achievements = document.getElementById('appAchievements').value || 0;
        const isOriginal = document.getElementById('appIsOriginal').value === 'true';
        const certificateSeries = document.getElementById('appCertificateSeries')?.value?.trim() || null;
        const certificateNumber = document.getElementById('appCertificateNumber')?.value?.trim() || null;
        const certificateIssuedBy = document.getElementById('appCertificateIssuedBy')?.value?.trim() || null;
        const certificateIssueDate = document.getElementById('appCertificateIssueDate')?.value || null;

        if (!abiturientId || !specialtyId) {
            alert('Выберите абитуриента и специальность');
            isSavingApp = false;
            return;
        }

        const data = {
            abiturientId: parseInt(abiturientId),
            specialtyId: parseInt(specialtyId),
            averageScore: averageScore ? parseFloat(averageScore) : null,
            egeTotalScore: egeScore ? parseInt(egeScore) : null,
            individualAchievements: parseInt(achievements),
            hasOriginalCertificate: isOriginal,
            certificateSeries: certificateSeries,
            certificateNumber: certificateNumber,
            certificateIssuedBy: certificateIssuedBy,
            certificateIssueDate: certificateIssueDate
        };

        const response = await fetch(`${API_BASE}/applications`, {
            method: 'POST',
            headers: getAuthHeaders(),
            body: JSON.stringify(data)
        });

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(`Ошибка сервера: ${response.status} - ${errorText}`);
        }

        showSuccess('Заявление успешно добавлено');
        document.getElementById('applicationModal').querySelector('.btn-close').click();

        addAuditLog('Добавление', 'Заявление', null, `Абитуриент ID: ${abiturientId}, Специальность ID: ${specialtyId}`);

        await loadApplications();
        await loadAbiturients();
        await updateStats();
        await loadReports();

    } catch (error) {
        console.error('Ошибка:', error);
        showError(`Ошибка при сохранении заявления: ${error.message}`);
    } finally {
        isSavingApp = false;
    }
}

// ============== РЕДАКТИРОВАНИЕ ЗАЯВЛЕНИЯ ==============
async function editApplication(id) {
    try {
        const response = await fetch(`${API_BASE}/applications/${id}`, {
            headers: getAuthHeaders()
        });
        if (!response.ok) throw new Error('Ошибка загрузки');
        const data = await response.json();

        document.getElementById('editApplicationId').value = data.id;

        const abiturientsResponse = await fetch(`${API_BASE}/abiturients`, {
            headers: getAuthHeaders()
        });
        const abiturients = await abiturientsResponse.json();
        const abiturientSelect = document.getElementById('editAppAbiturientSelect');
        abiturientSelect.innerHTML = '<option value="">Выберите абитуриента</option>';
        abiturients.forEach(a => {
            const option = document.createElement('option');
            option.value = a.id;
            option.textContent = a.fullName || `${a.lastName} ${a.firstName}`;
            if (a.id === data.abiturientId) option.selected = true;
            abiturientSelect.appendChild(option);
        });

        const specialtiesResponse = await fetch(`${API_BASE}/specialties`, {
            headers: getAuthHeaders()
        });
        const specialties = await specialtiesResponse.json();
        const specialtySelect = document.getElementById('editAppSpecialtySelect');
        specialtySelect.innerHTML = '<option value="">Выберите специальность</option>';
        specialties.forEach(s => {
            const option = document.createElement('option');
            option.value = s.id;
            option.textContent = `${s.code} - ${s.name} (${s.studyForm})`;
            if (s.id === data.specialtyId) option.selected = true;
            specialtySelect.appendChild(option);
        });

        document.getElementById('editAppAverageScore').value = data.averageScore || '';
        document.getElementById('editAppEgeScore').value = data.egeTotalScore || '';
        document.getElementById('editAppAchievements').value = data.individualAchievements || 0;
        document.getElementById('editAppIsOriginal').value = data.hasOriginalCertificate ? 'true' : 'false';

        const modal = new bootstrap.Modal(document.getElementById('editApplicationModal'));
        modal.show();

        addAuditLog('Редактирование', 'Заявление', id, 'Загрузка данных для редактирования');

    } catch (error) {
        console.error('Ошибка:', error);
        showError('Ошибка при загрузке данных заявления');
    }
}

async function saveEditApplication() {
    if (isSavingApp) return;
    isSavingApp = true;

    try {
        const id = document.getElementById('editApplicationId').value;
        const abiturientId = document.getElementById('editAppAbiturientSelect').value;
        const specialtyId = document.getElementById('editAppSpecialtySelect').value;
        const averageScore = document.getElementById('editAppAverageScore').value;
        const egeScore = document.getElementById('editAppEgeScore').value;
        const achievements = document.getElementById('editAppAchievements').value || 0;
        const isOriginal = document.getElementById('editAppIsOriginal').value === 'true';

        if (!abiturientId || !specialtyId) {
            alert('Выберите абитуриента и специальность');
            isSavingApp = false;
            return;
        }

        const data = {
            abiturientId: parseInt(abiturientId),
            specialtyId: parseInt(specialtyId),
            averageScore: averageScore ? parseFloat(averageScore) : null,
            egeTotalScore: egeScore ? parseInt(egeScore) : null,
            individualAchievements: parseInt(achievements),
            hasOriginalCertificate: isOriginal
        };

        const response = await fetch(`${API_BASE}/applications/${id}`, {
            method: 'PUT',
            headers: getAuthHeaders(),
            body: JSON.stringify(data)
        });

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(`Ошибка сервера: ${response.status} - ${errorText}`);
        }

        showSuccess('Заявление успешно обновлено');
        document.getElementById('editApplicationModal').querySelector('.btn-close').click();

        addAuditLog('Редактирование', 'Заявление', id, 'Обновлены данные заявления');

        await loadApplications();
        await loadAbiturients();
        await updateStats();
        await loadReports();

    } catch (error) {
        console.error('Ошибка:', error);
        showError(`Ошибка при сохранении: ${error.message}`);
    } finally {
        isSavingApp = false;
    }
}

// ============== УПРАВЛЕНИЕ СПЕЦИАЛЬНОСТЯМИ ==============

async function saveSpecialty() {
    if (isSavingSpecialty) return;

    try {
        const id = document.getElementById('editSpecialtyId').value;
        const code = document.getElementById('specialtyCode').value.trim();
        const name = document.getElementById('specialtyName').value.trim();
        const department = document.getElementById('specialtyDepartment').value;
        const studyForm = document.getElementById('specialtyStudyForm').value;
        const budgetPlaces = parseInt(document.getElementById('specialtyBudgetPlaces').value) || 0;
        const paidPlaces = parseInt(document.getElementById('specialtyPaidPlaces').value) || 0;

        if (!code || !name || !department || !studyForm) {
            alert('Заполните все обязательные поля!');
            return;
        }

        const checkResponse = await fetch(`${API_BASE}/specialties`, {
            headers: getAuthHeaders()
        });
        const specialties = await checkResponse.json();
        const duplicate = specialties.find(s => s.code === code && s.id != id);
        if (duplicate) {
            alert(`Специальность с кодом "${code}" уже существует!`);
            return;
        }

        isSavingSpecialty = true;

        const data = { code, name, department, studyForm, budgetPlaces, paidPlaces };
        const url = id && parseInt(id) > 0 ? `${API_BASE}/specialties/${id}` : `${API_BASE}/specialties`;
        const method = id && parseInt(id) > 0 ? 'PUT' : 'POST';

        const response = await fetch(url, {
            method: method,
            headers: getAuthHeaders(),
            body: JSON.stringify(data)
        });

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(`Ошибка сервера: ${response.status} - ${errorText}`);
        }

        showSuccess(id && parseInt(id) > 0 ? 'Специальность обновлена' : 'Специальность добавлена');

        const modal = document.getElementById('specialtyModal');
        const closeBtn = modal?.querySelector('.btn-close');
        if (closeBtn) closeBtn.click();

        document.getElementById('specialtyForm').reset();
        document.getElementById('editSpecialtyId').value = 0;
        document.getElementById('specialtyModalTitle').textContent = 'Добавление специальности';

        addAuditLog(id && parseInt(id) > 0 ? 'Редактирование' : 'Добавление', 'Специальность', id, `${code} - ${name}`);

        await loadSpecialties();
        await loadSpecialtiesForSelects();
        await updateStats();
        await loadReports();

    } catch (error) {
        console.error('Ошибка:', error);
        showError(`Ошибка при сохранении: ${error.message}`);
    } finally {
        isSavingSpecialty = false;
    }
}

async function editSpecialty(id) {
    try {
        const response = await fetch(`${API_BASE}/specialties/${id}`, {
            headers: getAuthHeaders()
        });
        if (!response.ok) throw new Error('Ошибка загрузки');
        const data = await response.json();

        document.getElementById('editSpecialtyId').value = data.id;
        document.getElementById('specialtyCode').value = data.code;
        document.getElementById('specialtyName').value = data.name;
        document.getElementById('specialtyDepartment').value = data.department;
        document.getElementById('specialtyStudyForm').value = data.studyForm;
        document.getElementById('specialtyBudgetPlaces').value = data.budgetPlaces || 0;
        document.getElementById('specialtyPaidPlaces').value = data.paidPlaces || 0;
        document.getElementById('specialtyModalTitle').textContent = 'Редактирование специальности';

        const modal = document.getElementById('specialtyModal');
        modal.dataset.editMode = 'true';

        const bsModal = new bootstrap.Modal(modal);
        bsModal.show();

        addAuditLog('Редактирование', 'Специальность', id, `Загрузка данных для редактирования`);

    } catch (error) {
        console.error('Ошибка:', error);
        showError('Ошибка при загрузке данных специальности');
    }
}

async function deleteSpecialty(id) {
    if (isDeleting) return;
    if (!confirm('Удалить специальность? Это действие нельзя отменить.')) return;

    isDeleting = true;

    try {
        const response = await fetch(`${API_BASE}/specialties/${id}`, {
            method: 'DELETE',
            headers: getAuthHeaders()
        });

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(`Ошибка сервера: ${response.status} - ${errorText}`);
        }

        showSuccess('Специальность удалена');

        addAuditLog('Удаление', 'Специальность', id, 'Удалена специальность');

        await loadSpecialties();
        await loadSpecialtiesForSelects();
        await updateStats();
        await loadReports();
    } catch (error) {
        console.error('Ошибка:', error);
        showError(`Ошибка при удалении: ${error.message}`);
    } finally {
        isDeleting = false;
    }
}

// ============== РЕЙТИНГ И ПРИКАЗЫ ==============

async function calculateRating() {
    if (isCalculating) return;
    isCalculating = true;

    try {
        const specialtyId = document.getElementById('ratingSpecialtySelect').value;
        if (!specialtyId) {
            alert('Выберите специальность');
            isCalculating = false;
            return;
        }

        const response = await fetch(`${API_BASE}/rating/calculate/${specialtyId}`, {
            headers: getAuthHeaders()
        });

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(`Ошибка сервера: ${response.status} - ${errorText}`);
        }

        const data = await response.json();
        console.log('Рейтинг рассчитан:', data); // 👈 Для отладки
        renderRating(data);
        showSuccess('Рейтинг рассчитан с учетом всех льгот!');
    } catch (error) {
        console.error('Ошибка:', error);
        showError(`Ошибка при расчете рейтинга: ${error.message}`);
    } finally {
        isCalculating = false;
    }
}
async function generateOrder() {
    if (isGenerating) return;

    const specialtyId = document.getElementById('ratingSpecialtySelect').value;
    if (!specialtyId) {
        alert('Выберите специальность');
        return;
    }

    if (!confirm('Создать приказ о зачислении?')) return;

    isGenerating = true;

    try {
        const response = await fetch(`${API_BASE}/rating/generate-order/${specialtyId}`, {
            method: 'POST',
            headers: getAuthHeaders()
        });

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(`Ошибка сервера: ${response.status} - ${errorText}`);
        }

        const result = await response.json();
        const fileName = result.fileName || 'приказ.docx';
        const fileUrl = result.fileUrl || `/documents/orders/${fileName}`;

        showSuccess(`Приказ о зачислении создан! Файл: ${fileName}`);

        addAuditLog('Создание приказа', 'Приказ', null, `Специальность ID: ${specialtyId}, Файл: ${fileName}`);

        await calculateRating();
        await updateStats();
        await loadReports();

        try {
            const downloadResponse = await fetch(fileUrl, {
                headers: getAuthHeaders()
            });

            if (downloadResponse.ok) {
                const blob = await downloadResponse.blob();
                const downloadUrl = URL.createObjectURL(blob);
                const link = document.createElement('a');
                link.href = downloadUrl;
                link.download = fileName;
                document.body.appendChild(link);
                link.click();
                document.body.removeChild(link);
                URL.revokeObjectURL(downloadUrl);
                showSuccess(`Файл "${fileName}" автоматически скачан!`);
            } else {
                showError('Приказ создан, но не удалось скачать файл. Проверьте папку с приказами.');
            }
        } catch (downloadError) {
            console.error('Ошибка скачивания:', downloadError);
            showError('Приказ создан, но не удалось скачать файл.');
        }

    } catch (error) {
        console.error('Ошибка:', error);
        showError(`Ошибка при создании приказа: ${error.message}`);
    } finally {
        isGenerating = false;
    }
}

// ============== ЭКСПОРТ В EXCEL ==============
async function exportToExcel() {
    try {
        showSuccess('Подготовка Excel файла...');

        const response = await fetch(`${API_BASE}/abiturients/export-excel`, {
            headers: getAuthHeaders()
        });

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(`Ошибка: ${response.status} - ${errorText}`);
        }

        const blob = await response.blob();
        const url = window.URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = `Абитуриенты_${new Date().toISOString().slice(0, 10)}.xlsx`;
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
        window.URL.revokeObjectURL(url);

        addAuditLog('Экспорт', 'Excel', null, 'Экспорт данных в Excel');
        showSuccess('Excel файл успешно скачан!');
    } catch (error) {
        console.error('Ошибка:', error);
        showError(`Ошибка экспорта: ${error.message}`);
    }
}

// ============== ОТЧЕТЫ ==============
async function loadReports() {
    try {
        const response = await fetch(`${API_BASE}/reports/statistics`, {
            headers: getAuthHeaders()
        });
        if (!response.ok) throw new Error('Ошибка загрузки отчетов');
        const data = await response.json();
        renderReportSpecialties(data.specialtyStats || []);
    } catch (error) {
        console.error('Ошибка:', error);
        showError('Не удалось загрузить отчеты');
    }
}

// ============== УПРАВЛЕНИЕ ЛЬГОТАМИ ==============

async function loadBenefitCategories() {
    try {
        console.log('Загрузка категорий льгот...');

        const response = await fetch(`${API_BASE}/benefits/categories`, {
            headers: getAuthHeaders()
        });

        if (!response.ok) {
            throw new Error(`Ошибка сервера: ${response.status}`);
        }

        const data = await response.json();
        console.log('Получены категории:', data);

        const select = document.getElementById('benefitCategorySelect');
        if (!select) {
            console.error('Элемент benefitCategorySelect не найден');
            return;
        }

        select.innerHTML = '<option value="">📋 Выберите категорию льготы</option>';

        if (!data || data.length === 0) {
            select.innerHTML += '<option value="" disabled>⚠️ Нет доступных категорий</option>';
            showError('Нет доступных категорий льгот. Обратитесь к администратору.');
            return;
        }

        data.forEach(cat => {
            const option = document.createElement('option');
            option.value = cat.id;

            let icon = '⭐';
            if (cat.code && cat.code.includes('HEROES')) icon = '🦸';
            else if (cat.code && cat.code.includes('SI')) icon = '👶';
            else if (cat.code && cat.code.includes('DISABLED')) icon = '♿';
            else if (cat.code && cat.code.includes('OLYMPIAD')) icon = '🏆';
            else if (cat.code && cat.code.includes('GTO')) icon = '💪';
            else if (cat.code && cat.code.includes('VOLUNTEERS')) icon = '🤝';
            else if (cat.code && cat.code.includes('TARGET')) icon = '🎯';

            let displayName = cat.name || 'Без названия';
            if (displayName.length > 40) {
                displayName = displayName.substring(0, 40) + '...';
            }

            option.textContent = `${icon} ${displayName} (+${cat.bonusPoints || 0} баллов)`;
            option.title = cat.description || cat.name || '';
            select.appendChild(option);
        });

    } catch (error) {
        console.error('Ошибка загрузки категорий:', error);
        showError('Не удалось загрузить льготные категории: ' + error.message);
    }
}

async function manageBenefits(applicationId) {
    console.log('manageBenefits вызвана с ID:', applicationId);

    if (!applicationId) {
        showError('ID заявления не указан');
        return;
    }

    // Проверяем, что элемент существует
    const inputField = document.getElementById('benefitApplicationId');
    if (!inputField) {
        console.error('Элемент benefitApplicationId не найден в DOM!');
        showError('Ошибка: элемент для хранения ID не найден. Обновите страницу.');
        return;
    }

    // Устанавливаем значение
    inputField.value = applicationId;
    console.log('Установлен ID заявления в поле:', inputField.value);

    // Загружаем категории и льготы
    await loadBenefitCategories();
    await loadApplicationBenefits(applicationId);

    // Показываем модальное окно
    const modalElement = document.getElementById('benefitModal');
    if (modalElement) {
        const modal = new bootstrap.Modal(modalElement);
        modal.show();
    } else {
        showError('Модальное окно не найдено');
    }
}
async function loadApplicationBenefits(applicationId) {
    try {
        console.log('Загрузка льгот для заявления ID:', applicationId);

        const response = await fetch(`${API_BASE}/benefits/application/${applicationId}`, {
            headers: getAuthHeaders()
        });

        if (!response.ok) {
            throw new Error(`Ошибка сервера: ${response.status}`);
        }

        const data = await response.json();
        console.log('Получены льготы:', data);

        renderApplicationBenefits(data);
    } catch (error) {
        console.error('Ошибка загрузки льгот:', error);
        showError('Не удалось загрузить льготы: ' + error.message);
    }
}

function renderApplicationBenefits(data) {
    const tbody = document.getElementById('benefitListBody');
    if (!tbody) {
        console.error('Элемент benefitListBody не найден');
        return;
    }

    const countBadge = document.getElementById('benefitCount');
    if (countBadge) countBadge.textContent = data?.length || 0;

    if (!data || data.length === 0) {
        tbody.innerHTML = `
            <tr>
                <td colspan="3" class="text-center text-muted py-4">
                    <i class="bi bi-inbox fs-2 d-block mb-2"></i>
                    Нет добавленных льгот
                </td>
            </tr>
        `;
        return;
    }

    tbody.innerHTML = data.map(item => {
        let icon = '⭐';
        const name = item.benefitCategoryName || 'Без названия';
        if (name.includes('Герой')) icon = '🦸';
        else if (name.includes('сирот')) icon = '👶';
        else if (name.includes('инвалид')) icon = '♿';
        else if (name.includes('олимпиад')) icon = '🏆';
        else if (name.includes('ГТО')) icon = '💪';
        else if (name.includes('Волонтер')) icon = '🤝';
        else if (name.includes('Целевое')) icon = '🎯';

        return `
            <tr>
                <td style="padding: 10px 16px;">
                    <span class="fw-medium">${icon} ${name}</span>
                </td>
                <td style="padding: 10px 16px; text-align: center;">
                    <span class="badge bg-success rounded-pill px-3">+${item.bonusPoints || 0}</span>
                </td>
                <td style="padding: 10px 16px; text-align: center;">
                    <button class="btn btn-outline-danger btn-sm" onclick="removeBenefit(${item.id})" title="Удалить льготу" style="border-radius: 6px; padding: 4px 10px;">
                        <i class="bi bi-trash3"></i>
                    </button>
                </td>
            </tr>
        `;
    }).join('');
}

async function addBenefit() {
    const applicationId = document.getElementById('benefitApplicationId')?.value;
    const categoryId = document.getElementById('benefitCategorySelect')?.value;

    if (!applicationId || applicationId === '0') {
        showError('Заявление не выбрано');
        return;
    }

    if (!categoryId) {
        alert('Выберите льготную категорию');
        return;
    }

    try {
        const response = await fetch(`${API_BASE}/benefits/application`, {
            method: 'POST',
            headers: getAuthHeaders(),
            body: JSON.stringify({
                applicationId: parseInt(applicationId),
                benefitCategoryId: parseInt(categoryId)
            })
        });

        if (!response.ok) {
            const error = await response.text();
            throw new Error(error);
        }

        showSuccess('Льгота добавлена! Бонусные баллы учтены в рейтинге.');
        await loadApplicationBenefits(parseInt(applicationId));
        document.getElementById('benefitCategorySelect').value = '';
        await loadApplications();

        // Обновляем рейтинг, если он открыт
        const ratingBody = document.getElementById('ratingBody');
        if (ratingBody && ratingBody.children.length > 0) {
            await calculateRating();
        }
    } catch (error) {
        console.error('Ошибка:', error);
        showError(`Ошибка при добавлении льготы: ${error.message}`);
    }
}
async function removeBenefit(benefitId) {
    if (!confirm('Удалить льготу?')) return;

    try {
        const response = await fetch(`${API_BASE}/benefits/application/${benefitId}`, {
            method: 'DELETE',
            headers: getAuthHeaders()
        });

        if (!response.ok) {
            throw new Error('Ошибка удаления');
        }

        showSuccess('Льгота удалена');
        const applicationId = document.getElementById('benefitApplicationId').value;
        await loadApplicationBenefits(parseInt(applicationId));
        await loadApplications();
    } catch (error) {
        console.error('Ошибка:', error);
        showError('Ошибка при удалении льготы');
    }
}

// ============== ПРОСМОТР И УДАЛЕНИЕ ==============
async function viewAbiturient(id) {
    try {
        const response = await fetch(`${API_BASE}/abiturients/${id}`, {
            headers: getAuthHeaders()
        });
        if (!response.ok) throw new Error('Ошибка загрузки');
        const data = await response.json();

        addAuditLog('Просмотр', 'Абитуриент', id, `Просмотр данных абитуриента ${data.fullName}`);

        let html = `
            <div class="row">
                <div class="col-md-6">
                    <div class="card mb-3">
                        <div class="card-header bg-light">
                            <strong>👤 Личные данные</strong>
                        </div>
                        <div class="card-body">
                            <p><strong>ФИО:</strong> ${data.fullName}</p>
                            <p><strong>Дата рождения:</strong> ${data.birthDate ? new Date(data.birthDate).toLocaleDateString() : '-'}</p>
                            <p><strong>Телефон:</strong> ${data.phone || '-'}</p>
                            <p><strong>Email:</strong> ${data.email || '-'}</p>
                            <p><strong>СНИЛС:</strong> ${data.snils || '-'}</p>
                        </div>
                    </div>
                </div>
                <div class="col-md-6">
                    <div class="card mb-3">
                        <div class="card-header bg-light">
                            <strong>📄 Паспортные данные</strong>
                        </div>
                        <div class="card-body">
                            <p><strong>Серия/Номер:</strong> ${data.passportSeries || ''} ${data.passportNumber || ''}</p>
                            <p><strong>Кем выдан:</strong> ${data.passportIssuedBy || '-'}</p>
                            <p><strong>Дата выдачи:</strong> ${data.passportIssueDate ? new Date(data.passportIssueDate).toLocaleDateString() : '-'}</p>
                            <p><strong>Адрес:</strong> ${data.registrationAddress || '-'}</p>
                        </div>
                    </div>
                </div>
            </div>
            <div class="card">
                <div class="card-header bg-light">
                    <strong>📋 Примечание</strong>
                </div>
                <div class="card-body">
                    <p>${data.note || 'Нет примечаний'}</p>
                </div>
            </div>
        `;

        if (data.applications && data.applications.length > 0) {
            html += `
                <div class="card mt-3">
                    <div class="card-header bg-success text-white">
                        <strong>📄 Заявления (${data.applications.length})</strong>
                    </div>
                    <div class="card-body p-0">
                        <div class="table-responsive">
                            <table class="table table-striped mb-0">
                                <thead>
                                    <tr>
                                        <th>#</th>
                                        <th>Специальность</th>
                                        <th>Форма</th>
                                        <th>Ср. балл</th>
                                        <th>Рейтинг</th>
                                        <th>Статус</th>
                                        <th>Оригинал</th>
                                    </tr>
                                </thead>
                                <tbody>
            `;

            data.applications.forEach((app, index) => {
                html += `
                    <tr>
                        <td>${index + 1}</td>
                        <td>${app.specialtyName || 'Не указана'}</td>
                        <td>${app.studyForm || '-'}</td>
                        <td>${app.averageScore || '-'}</td>
                        <td>${app.totalRatingScore || '-'}</td>
                        <td><span class="badge ${getStatusBadgeClass(app.status)}">${getStatusText(app.status)}</span></td>
                        <td><span class="badge ${app.hasOriginalCertificate ? 'bg-success' : 'bg-warning text-dark'}">${app.hasOriginalCertificate ? 'Оригинал' : 'Копия'}</span></td>
                    </tr>
                `;
            });

            html += `
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
            `;
        } else {
            html += `
                <div class="alert alert-info mt-3">
                    <i class="bi bi-info-circle"></i> У абитуриента нет заявлений
                </div>
            `;
        }

        document.getElementById('viewAbiturientBody').innerHTML = html;
        const modal = new bootstrap.Modal(document.getElementById('viewAbiturientModal'));
        modal.show();

    } catch (error) {
        console.error('Ошибка:', error);
        showError('Ошибка при загрузке данных');
    }
}

async function deleteAbiturient(id) {
    if (isDeleting) return;
    if (!confirm('Удалить абитуриента?')) return;

    isDeleting = true;

    try {
        const response = await fetch(`${API_BASE}/abiturients/${id}`, {
            method: 'DELETE',
            headers: getAuthHeaders()
        });

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(`Ошибка сервера: ${response.status} - ${errorText}`);
        }

        showSuccess('Абитуриент удален');
        addAuditLog('Удаление', 'Абитуриент', id, 'Удален абитуриент');

        await loadAbiturients();
        await updateStats();
        await loadReports();
    } catch (error) {
        console.error('Ошибка:', error);
        showError(`Ошибка при удалении: ${error.message}`);
    } finally {
        isDeleting = false;
    }
}

async function deleteApplication(id) {
    if (isDeleting) return;
    if (!confirm('Удалить заявление?')) return;

    isDeleting = true;

    try {
        const response = await fetch(`${API_BASE}/applications/${id}`, {
            method: 'DELETE',
            headers: getAuthHeaders()
        });

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(`Ошибка сервера: ${response.status} - ${errorText}`);
        }

        showSuccess('Заявление удалено');
        addAuditLog('Удаление', 'Заявление', id, 'Удалено заявление');

        await loadApplications();
        await loadAbiturients();
        await updateStats();
        await loadReports();
    } catch (error) {
        console.error('Ошибка:', error);
        showError(`Ошибка при удалении: ${error.message}`);
    } finally {
        isDeleting = false;
    }
}

// ============== ОЧИСТКА ВСЕХ ДАННЫХ ==============
async function clearAllData() {
    if (isDeleting) return;

    if (!confirm('⚠️ ВНИМАНИЕ! Это действие удалит ВСЕ данные (абитуриентов, заявления, документы).\n\nПродолжить?')) return;
    if (!confirm('Вы уверены? Данные будут удалены безвозвратно!')) return;

    isDeleting = true;

    try {
        const response = await fetch(`${API_BASE}/abiturients/clear-all`, {
            method: 'DELETE',
            headers: getAuthHeaders()
        });

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(`Ошибка: ${response.status} - ${errorText}`);
        }

        showSuccess('Все данные успешно очищены');
        addAuditLog('Очистка', 'Все данные', null, 'Полная очистка базы данных');

        await loadAllData();
    } catch (error) {
        console.error('Ошибка:', error);
        showError(`Ошибка при очистке: ${error.message}`);
    } finally {
        isDeleting = false;
    }
}