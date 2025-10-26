// Configuración de la API
const API_BASE_URL = 'https://localhost:44370/api';

// Elementos del DOM
const loginForm = document.getElementById('loginForm');
const emailInput = document.getElementById('email');
const passwordInput = document.getElementById('password');
const rememberCheckbox = document.getElementById('remember');

// Inicialización
document.addEventListener('DOMContentLoaded', function() {
    initializeApp();
});

function initializeApp() {
    // Verificar si hay un token guardado
    const token = localStorage.getItem('authToken');
    if (token && validateStoredToken()) {
        redirectToDashboard();
        return;
    }

    // Configurar evento del formulario
    loginForm.addEventListener('submit', handleLogin);
    
    // Configurar eventos de los botones sociales
    setupSocialButtons();
    
    // Configurar tema
    initializeTheme();
}

async function handleLogin(e) {
    e.preventDefault();
    
    const email = emailInput.value.trim();
    const password = passwordInput.value;
    const remember = rememberCheckbox.checked;
    
    if (!email || !password) {
        showNotification('Por favor, completa todos los campos', 'error');
        return;
    }
    
    try {
        setLoadingState(true);
        
        const response = await fetch(`${API_BASE_URL}/auth/login`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({
                email: email,
                contrasena: password
            })
        });
        
        if (!response.ok) {
            if (response.status === 401) {
                throw new Error('Credenciales incorrectas');
            }
            throw new Error('Error en el servidor');
        }
        
        const data = await response.json();
        
        // Guardar token y datos del usuario
        if (remember) {
            localStorage.setItem('authToken', data.token);
            localStorage.setItem('userData', JSON.stringify(data.usuario));
        } else {
            sessionStorage.setItem('authToken', data.token);
            sessionStorage.setItem('userData', JSON.stringify(data.usuario));
        }
        
        showNotification('¡Inicio de sesión exitoso!', 'success');
        
        // Redirigir después de un breve delay
        setTimeout(() => {
            redirectToDashboard();
        }, 1000);
        
    } catch (error) {
        console.error('Error en login:', error);
        showNotification(error.message, 'error');
    } finally {
        setLoadingState(false);
    }
}

function setupSocialButtons() {
    const googleBtn = document.querySelector('.google-btn');
    const microsoftBtn = document.querySelector('.microsoft-btn');
    
    googleBtn.addEventListener('click', () => {
        showNotification('Inicio de sesión con Google próximamente', 'info');
    });
    
    microsoftBtn.addEventListener('click', () => {
        showNotification('Inicio de sesión con Microsoft próximamente', 'info');
    });
}

function initializeTheme() {
    // Verificar tema guardado o usar tema del sistema
    const savedTheme = localStorage.getItem('theme');
    const systemTheme = window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
    const theme = savedTheme || systemTheme;
    
    document.documentElement.setAttribute('data-theme', theme);
}

function validateStoredToken() {
    const token = localStorage.getItem('authToken') || sessionStorage.getItem('authToken');
    if (!token) return false;
    
    try {
        // Verificar si el token no ha expirado
        const payload = JSON.parse(atob(token.split('.')[1]));
        const currentTime = Math.floor(Date.now() / 1000);
        
        if (payload.exp < currentTime) {
            // Token expirado, limpiar almacenamiento
            localStorage.removeItem('authToken');
            localStorage.removeItem('userData');
            sessionStorage.removeItem('authToken');
            sessionStorage.removeItem('userData');
            return false;
        }
        
        return true;
    } catch (error) {
        console.error('Error validando token:', error);
        return false;
    }
}

function redirectToDashboard() {
    window.location.href = 'dashboard.html';
}

function setLoadingState(loading) {
    const loginBtn = document.querySelector('.login-btn');
    const form = document.getElementById('loginForm');
    
    if (loading) {
        form.classList.add('loading');
        loginBtn.innerHTML = '<i class="fas fa-spinner"></i> Iniciando sesión...';
    } else {
        form.classList.remove('loading');
        loginBtn.innerHTML = '<span>Iniciar Sesión</span><i class="fas fa-arrow-right"></i>';
    }
}

function togglePassword() {
    const passwordInput = document.getElementById('password');
    const toggleBtn = document.querySelector('.toggle-password i');
    
    if (passwordInput.type === 'password') {
        passwordInput.type = 'text';
        toggleBtn.classList.remove('fa-eye');
        toggleBtn.classList.add('fa-eye-slash');
    } else {
        passwordInput.type = 'password';
        toggleBtn.classList.remove('fa-eye-slash');
        toggleBtn.classList.add('fa-eye');
    }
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
        box-shadow: var(--shadow);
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
            document.body.removeChild(notification);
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
`;
document.head.appendChild(notificationStyles);
