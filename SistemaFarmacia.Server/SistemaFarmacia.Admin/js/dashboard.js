// Configuración de la API
const API_BASE_URL = 'https://localhost:44370/api';

// Variables globales
let currentUser = null;
let authToken = null;
let salesChart = null;
let productsChart = null;

// Elementos del DOM
const sidebar = document.getElementById('sidebar');
const sidebarToggle = document.getElementById('sidebarToggle');
const mobileMenuBtn = document.getElementById('mobileMenuBtn');
const themeToggle = document.getElementById('themeToggle');
const logoutBtn = document.getElementById('logoutBtn');
const pageTitle = document.getElementById('pageTitle');
const pageContent = document.getElementById('pageContent');
const searchInput = document.getElementById('searchInput');

// Inicialización
document.addEventListener('DOMContentLoaded', function() {
    initializeApp();
});

async function initializeApp() {
    // Verificar autenticación
    if (!await checkAuthentication()) {
        redirectToLogin();
        return;
    }

    // Cargar datos del usuario
    loadUserData();
    
    // Configurar eventos
    setupEventListeners();
    
    // Cargar dashboard
    await loadDashboard();
    
    // Inicializar tema
    initializeTheme();
}

async function checkAuthentication() {
    authToken = localStorage.getItem('authToken') || sessionStorage.getItem('authToken');
    
    if (!authToken) {
        return false;
    }

    try {
        const response = await fetch(`${API_BASE_URL}/auth/validate`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${authToken}`
            },
            body: JSON.stringify(authToken)
        });

        return response.ok;
    } catch (error) {
        console.error('Error verificando autenticación:', error);
        return false;
    }
}

function loadUserData() {
    const userData = localStorage.getItem('userData') || sessionStorage.getItem('userData');
    if (userData) {
        currentUser = JSON.parse(userData);
        document.getElementById('userName').textContent = currentUser.nombreUsuario;
        document.getElementById('userRole').textContent = currentUser.nombreRol;
    }
}

function setupEventListeners() {
    // Sidebar toggle
    sidebarToggle.addEventListener('click', toggleSidebar);
    mobileMenuBtn.addEventListener('click', toggleSidebar);

    // Theme toggle
    themeToggle.addEventListener('click', toggleTheme);

    // Logout
    logoutBtn.addEventListener('click', handleLogout);

    // Navigation
    document.querySelectorAll('.nav-link').forEach(link => {
        link.addEventListener('click', handleNavigation);
    });

    // Search
    searchInput.addEventListener('input', handleSearch);

    // Quick actions
    document.querySelectorAll('.action-btn').forEach(btn => {
        btn.addEventListener('click', handleQuickAction);
    });

    // Modal events
    setupModalEvents();
}

function toggleSidebar() {
    sidebar.classList.toggle('open');
}

function toggleTheme() {
    const currentTheme = document.documentElement.getAttribute('data-theme');
    const newTheme = currentTheme === 'dark' ? 'light' : 'dark';
    
    document.documentElement.setAttribute('data-theme', newTheme);
    localStorage.setItem('theme', newTheme);
    
    // Actualizar botón de tema
    const themeIcon = themeToggle.querySelector('i');
    const themeText = themeToggle.querySelector('span');
    
    if (newTheme === 'dark') {
        themeIcon.className = 'fas fa-sun';
        themeText.textContent = 'Modo Claro';
    } else {
        themeIcon.className = 'fas fa-moon';
        themeText.textContent = 'Modo Oscuro';
    }
}

function initializeTheme() {
    const savedTheme = localStorage.getItem('theme') || 'light';
    document.documentElement.setAttribute('data-theme', savedTheme);
    
    const themeIcon = themeToggle.querySelector('i');
    const themeText = themeToggle.querySelector('span');
    
    if (savedTheme === 'dark') {
        themeIcon.className = 'fas fa-sun';
        themeText.textContent = 'Modo Claro';
    }
}

async function handleNavigation(e) {
    e.preventDefault();
    
    const link = e.currentTarget;
    const page = link.getAttribute('data-page');
    
    // Actualizar navegación activa
    document.querySelectorAll('.nav-item').forEach(item => {
        item.classList.remove('active');
    });
    link.parentElement.classList.add('active');
    
    // Actualizar título de página
    pageTitle.textContent = getPageTitle(page);
    
    // Cargar contenido de la página
    await loadPage(page);
}

function getPageTitle(page) {
    const titles = {
        dashboard: 'Dashboard',
        usuarios: 'Usuarios',
        productos: 'Productos',
        pedidos: 'Pedidos',
        reportes: 'Reportes',
        configuracion: 'Configuración'
    };
    return titles[page] || 'Dashboard';
}

async function loadPage(page) {
    // Ocultar todas las páginas
    document.querySelectorAll('.page').forEach(p => {
        p.style.display = 'none';
    });
    
    // Mostrar página seleccionada
    const targetPage = document.getElementById(`${page}Page`);
    if (targetPage) {
        targetPage.style.display = 'block';
        
        // Cargar datos específicos de la página
        switch (page) {
            case 'dashboard':
                await loadDashboard();
                break;
            case 'usuarios':
                await loadUsuarios();
                break;
            case 'productos':
                await loadProductos();
                break;
            case 'pedidos':
                await loadPedidos();
                break;
            case 'reportes':
                await loadReportes();
                break;
            case 'configuracion':
                await loadConfiguracion();
                break;
        }
    }
}

async function loadDashboard() {
    try {
        // Cargar estadísticas
        const statsResponse = await fetch(`${API_BASE_URL}/reportes/dashboard-stats`, {
            headers: {
                'Authorization': `Bearer ${authToken}`
            }
        });
        
        if (statsResponse.ok) {
            const stats = await statsResponse.json();
            updateDashboardStats(stats);
        }
        
        // Cargar gráficos
        await loadCharts();
        
        // Cargar actividad reciente
        loadRecentActivity();
        
    } catch (error) {
        console.error('Error cargando dashboard:', error);
        showNotification('Error cargando el dashboard', 'error');
    }
}

function updateDashboardStats(stats) {
    document.getElementById('totalUsuarios').textContent = stats.totalUsuarios || 0;
    document.getElementById('totalProductos').textContent = stats.totalProductos || 0;
    document.getElementById('totalPedidos').textContent = stats.totalPedidos || 0;
    document.getElementById('totalVentas').textContent = `$${(stats.totalVentas || 0).toLocaleString()}`;
}

async function loadCharts() {
    try {
        // Gráfico de ventas
        const salesResponse = await fetch(`${API_BASE_URL}/reportes/ventas-por-mes`, {
            headers: {
                'Authorization': `Bearer ${authToken}`
            }
        });
        
        if (salesResponse.ok) {
            const salesData = await salesResponse.json();
            createSalesChart(salesData);
        }
        
        // Gráfico de productos
        const productsResponse = await fetch(`${API_BASE_URL}/reportes/productos-mas-vendidos`, {
            headers: {
                'Authorization': `Bearer ${authToken}`
            }
        });
        
        if (productsResponse.ok) {
            const productsData = await productsResponse.json();
            createProductsChart(productsData);
        }
        
    } catch (error) {
        console.error('Error cargando gráficos:', error);
    }
}

function createSalesChart(data) {
    const ctx = document.getElementById('salesChart').getContext('2d');
    
    if (salesChart) {
        salesChart.destroy();
    }
    
    salesChart = new Chart(ctx, {
        type: 'line',
        data: {
            labels: data.map(item => item.mes),
            datasets: [{
                label: 'Ventas',
                data: data.map(item => item.totalVentas),
                borderColor: '#E8B4F0',
                backgroundColor: 'rgba(232, 180, 240, 0.1)',
                borderWidth: 3,
                fill: true,
                tension: 0.4
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: {
                    display: false
                }
            },
            scales: {
                y: {
                    beginAtZero: true,
                    grid: {
                        color: 'rgba(0, 0, 0, 0.1)'
                    }
                },
                x: {
                    grid: {
                        display: false
                    }
                }
            }
        }
    });
}

function createProductsChart(data) {
    const ctx = document.getElementById('productsChart').getContext('2d');
    
    if (productsChart) {
        productsChart.destroy();
    }
    
    productsChart = new Chart(ctx, {
        type: 'doughnut',
        data: {
            labels: data.slice(0, 5).map(item => item.nombreProducto),
            datasets: [{
                data: data.slice(0, 5).map(item => item.cantidadVendida),
                backgroundColor: [
                    '#E8B4F0',
                    '#B8E6F0',
                    '#F0B8E8',
                    '#8B5A9F',
                    '#5A8B9F'
                ],
                borderWidth: 0
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: {
                    position: 'bottom',
                    labels: {
                        padding: 20,
                        usePointStyle: true
                    }
                }
            }
        }
    });
}

function loadRecentActivity() {
    const activityList = document.getElementById('activityList');
    const activities = [
        {
            icon: 'fas fa-user-plus',
            title: 'Nuevo usuario registrado',
            time: 'Hace 2 horas'
        },
        {
            icon: 'fas fa-shopping-cart',
            title: 'Pedido #1234 completado',
            time: 'Hace 4 horas'
        },
        {
            icon: 'fas fa-box',
            title: 'Producto agregado al inventario',
            time: 'Hace 6 horas'
        },
        {
            icon: 'fas fa-chart-line',
            title: 'Reporte mensual generado',
            time: 'Ayer'
        }
    ];
    
    activityList.innerHTML = activities.map(activity => `
        <div class="activity-item">
            <div class="activity-icon">
                <i class="${activity.icon}"></i>
            </div>
            <div class="activity-content">
                <div class="activity-title">${activity.title}</div>
                <div class="activity-time">${activity.time}</div>
            </div>
        </div>
    `).join('');
}

async function loadUsuarios() {
    try {
        const response = await fetch(`${API_BASE_URL}/usuarios`, {
            headers: {
                'Authorization': `Bearer ${authToken}`
            }
        });
        
        if (response.ok) {
            const usuarios = await response.json();
            populateUsuariosTable(usuarios);
        }
    } catch (error) {
        console.error('Error cargando usuarios:', error);
        showNotification('Error cargando usuarios', 'error');
    }
}

function populateUsuariosTable(usuarios) {
    const tbody = document.querySelector('#usuariosTable tbody');
    tbody.innerHTML = usuarios.map(usuario => `
        <tr>
            <td>${usuario.idUsuario}</td>
            <td>${usuario.nombreUsuario}</td>
            <td>${usuario.email}</td>
            <td>${usuario.nombreRol}</td>
            <td>
                <span class="status-badge ${usuario.activo ? 'active' : 'inactive'}">
                    ${usuario.activo ? 'Activo' : 'Inactivo'}
                </span>
            </td>
            <td>${new Date(usuario.fechaCreacion).toLocaleDateString()}</td>
            <td>
                <button class="btn-action edit" onclick="editUsuario(${usuario.idUsuario})">
                    <i class="fas fa-edit"></i>
                </button>
                <button class="btn-action delete" onclick="deleteUsuario(${usuario.idUsuario})">
                    <i class="fas fa-trash"></i>
                </button>
            </td>
        </tr>
    `).join('');
}

function setupModalEvents() {
    const modal = document.getElementById('userModal');
    const modalClose = document.getElementById('modalClose');
    const cancelBtn = document.getElementById('cancelBtn');
    const saveBtn = document.getElementById('saveBtn');
    const addUserBtn = document.getElementById('addUserBtn');
    
    modalClose.addEventListener('click', closeModal);
    cancelBtn.addEventListener('click', closeModal);
    addUserBtn.addEventListener('click', openAddUserModal);
    saveBtn.addEventListener('click', saveUsuario);
    
    // Cerrar modal al hacer clic fuera
    modal.addEventListener('click', (e) => {
        if (e.target === modal) {
            closeModal();
        }
    });
}

function openAddUserModal() {
    const modal = document.getElementById('userModal');
    const modalTitle = document.getElementById('modalTitle');
    const userForm = document.getElementById('userForm');
    
    modalTitle.textContent = 'Agregar Usuario';
    userForm.reset();
    modal.classList.add('active');
}

function closeModal() {
    const modal = document.getElementById('userModal');
    modal.classList.remove('active');
}

async function saveUsuario() {
    const form = document.getElementById('userForm');
    const formData = new FormData(form);
    
    const usuarioData = {
        nombreUsuario: formData.get('nombreUsuario'),
        email: formData.get('email'),
        contrasena: formData.get('contrasena'),
        idRol: parseInt(formData.get('idRol'))
    };
    
    try {
        const response = await fetch(`${API_BASE_URL}/usuarios`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${authToken}`
            },
            body: JSON.stringify(usuarioData)
        });
        
        if (response.ok) {
            showNotification('Usuario creado exitosamente', 'success');
            closeModal();
            await loadUsuarios();
        } else {
            throw new Error('Error creando usuario');
        }
    } catch (error) {
        console.error('Error guardando usuario:', error);
        showNotification('Error guardando usuario', 'error');
    }
}

function handleQuickAction(e) {
    const action = e.currentTarget.getAttribute('data-action');
    
    switch (action) {
        case 'new-user':
            openAddUserModal();
            break;
        case 'new-product':
            showNotification('Funcionalidad próximamente', 'info');
            break;
        case 'new-order':
            showNotification('Funcionalidad próximamente', 'info');
            break;
        case 'generate-report':
            showNotification('Funcionalidad próximamente', 'info');
            break;
    }
}

function handleSearch(e) {
    const query = e.target.value.toLowerCase();
    // Implementar búsqueda según la página actual
    console.log('Búsqueda:', query);
}

function handleLogout() {
    // Limpiar almacenamiento
    localStorage.removeItem('authToken');
    localStorage.removeItem('userData');
    sessionStorage.removeItem('authToken');
    sessionStorage.removeItem('userData');
    
    // Redirigir al login
    redirectToLogin();
}

function redirectToLogin() {
    window.location.href = 'login.html';
}

function showNotification(message, type = 'info') {
    // Crear elemento de notificación
    const notification = document.createElement('div');
    notification.className = `notification notification-${type}`;
    notification.innerHTML = `
        <div class="notification-content">
            <i class="fas fa-${getNotificationIcon(type)}"></i>
            <span>${message}</span>
        </div>
    `;
    
    // Agregar estilos
    notification.style.cssText = `
        position: fixed;
        top: 20px;
        right: 20px;
        background: var(--surface-color);
        border: 2px solid var(--border-color);
        border-radius: 12px;
        padding: 1rem 1.5rem;
        box-shadow: var(--shadow-lg);
        z-index: 1000;
        animation: slideInRight 0.3s ease-out;
        max-width: 400px;
    `;
    
    // Agregar al DOM
    document.body.appendChild(notification);
    
    // Remover después de 5 segundos
    setTimeout(() => {
        notification.style.animation = 'slideOutRight 0.3s ease-in';
        setTimeout(() => {
            if (document.body.contains(notification)) {
                document.body.removeChild(notification);
            }
        }, 300);
    }, 5000);
}

function getNotificationIcon(type) {
    const icons = {
        success: 'check-circle',
        error: 'exclamation-circle',
        warning: 'exclamation-triangle',
        info: 'info-circle'
    };
    return icons[type] || 'info-circle';
}

// Funciones placeholder para otras páginas
async function loadProductos() {
    console.log('Cargando productos...');
}

async function loadPedidos() {
    console.log('Cargando pedidos...');
}

async function loadReportes() {
    console.log('Cargando reportes...');
}

async function loadConfiguracion() {
    console.log('Cargando configuración...');
}

// Agregar estilos CSS para las notificaciones
const notificationStyles = document.createElement('style');
notificationStyles.textContent = `
    @keyframes slideInRight {
        from {
            transform: translateX(100%);
            opacity: 0;
        }
        to {
            transform: translateX(0);
            opacity: 1;
        }
    }
    
    @keyframes slideOutRight {
        from {
            transform: translateX(0);
            opacity: 1;
        }
        to {
            transform: translateX(100%);
            opacity: 0;
        }
    }
    
    .notification-content {
        display: flex;
        align-items: center;
        gap: 0.75rem;
        color: var(--text-primary);
    }
    
    .notification-success {
        border-color: #48BB78;
    }
    
    .notification-success .notification-content i {
        color: #48BB78;
    }
    
    .notification-error {
        border-color: #F56565;
    }
    
    .notification-error .notification-content i {
        color: #F56565;
    }
    
    .notification-warning {
        border-color: #ED8936;
    }
    
    .notification-warning .notification-content i {
        color: #ED8936;
    }
    
    .notification-info {
        border-color: var(--primary-color);
    }
    
    .notification-info .notification-content i {
        color: var(--primary-color);
    }
    
    .status-badge {
        padding: 0.25rem 0.75rem;
        border-radius: 20px;
        font-size: 0.8rem;
        font-weight: 500;
    }
    
    .status-badge.active {
        background: rgba(72, 187, 120, 0.1);
        color: #48BB78;
    }
    
    .status-badge.inactive {
        background: rgba(245, 101, 101, 0.1);
        color: #F56565;
    }
    
    .btn-action {
        background: none;
        border: none;
        padding: 0.5rem;
        border-radius: 6px;
        cursor: pointer;
        margin: 0 0.25rem;
        transition: all 0.3s ease;
    }
    
    .btn-action.edit {
        color: var(--primary-color);
    }
    
    .btn-action.edit:hover {
        background: rgba(232, 180, 240, 0.1);
    }
    
    .btn-action.delete {
        color: #F56565;
    }
    
    .btn-action.delete:hover {
        background: rgba(245, 101, 101, 0.1);
    }
`;
document.head.appendChild(notificationStyles);
