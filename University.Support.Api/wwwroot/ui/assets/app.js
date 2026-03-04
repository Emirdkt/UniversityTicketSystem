// Üniversite Ticket Sistemi - Core Application Logic
(() => {
  /** @const {string} API_BASE - Base URL for API calls */
  const API_BASE = window.location.origin;

  /** @const {Object} KEYS - Standardized localStorage keys */
  const KEYS = {
    THEME: "uts_theme",
    USER: "uts_user",
    ROLE: "uts_role"
  };

  /** @const {Object} ROLES - Available user roles */
  const ROLES = {
    ADMIN: "Admin",
    IT: "IT",
    PERSONEL: "Personel",
    AKADEMISYEN: "Akademisyen"
  };

  /**
   * Get current theme from localStorage
   * @returns {string} Theme name ('light' or 'dark')
   */
  const getTheme = () => localStorage.getItem(KEYS.THEME) || "light";

  /**
   * Set theme and apply to DOM
   * @param {string} theme - Theme name ('light' or 'dark')
   */
  const setTheme = (theme) => {
    localStorage.setItem(KEYS.THEME, theme);
    document.documentElement.setAttribute("data-theme", theme);
  };

  // Initialize theme
  setTheme(getTheme());

  /**
   * Get current user from localStorage
   * @returns {string|null} Username
   */
  const getUser = () => localStorage.getItem(KEYS.USER);

  /**
   * Get current user role from localStorage
   * @returns {string|null} User role
   */
  const getRole = () => localStorage.getItem(KEYS.ROLE);

  /**
   * Generate headers for API requests
   * @param {Object} extra - Additional headers
   * @returns {Object} Headers object
   */
  const H = (extra) => Object.assign({
    "X-User": getUser() || "localuser",
    "X-Role": getRole() || "Guest"
  }, extra || {});

  /** @const {string} toastRootId - ID for toast container */
  const toastRootId = "toastRoot";

  /**
   * Ensure toast root element exists
   * @returns {HTMLElement} Toast container element
   */
  const ensureToastRoot = () => {
    let el = document.getElementById(toastRootId);
    if(!el){
      el = document.createElement("div");
      el.id = toastRootId;
      el.className = "toast";
      document.body.appendChild(el);
    }
    return el;
  };

  /**
   * Show toast notification
   * @param {string} msg - Message to display
   * @param {string} type - Toast type ('ok', 'error', 'warn', 'info')
   * @param {number} duration - Auto-hide duration in ms
   */
  const toast = (msg, type="ok", duration=2600) => {
    const root = ensureToastRoot();
    const t = document.createElement("div");
    t.className = `t ${type}`;
    t.innerHTML = `<div class="toast-icon">${getToastIcon(type)}</div><div class="toast-content">${msg}</div><button class="toast-close" onclick="this.parentElement.remove()">&times;</button>`;
    root.appendChild(t);
    if(duration > 0) setTimeout(() => t.remove(), duration);
  };

  /**
   * Get toast icon SVG for type
   * @param {string} type - Toast type
   * @returns {string} SVG icon HTML
   */
  const getToastIcon = (type) => {
    const icons = {
      ok: '<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><polyline points="20,6 9,17 4,12"/></svg>',
      error: '<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><circle cx="12" cy="12" r="10"/><line x1="15" y1="9" x2="9" y2="15"/><line x1="9" y1="9" x2="15" y2="15"/></svg>',
      warn: '<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M10.29 3.86L1.82 18a2 2 0 0 0 1.71 3h16.94a2 2 0 0 0 1.71-3L13.71 3.86a2 2 0 0 0-3.42 0z"/><line x1="12" y1="9" x2="12" y2="13"/><line x1="12" y1="17" x2="12" y2="17"/></svg>',
      info: '<svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><circle cx="12" cy="12" r="10"/><path d="M12 16v-4"/><path d="M12 8h.01"/></svg>'
    };
    return icons[type] || icons.info;
  };

  /**
   * Read response as text
   * @param {Response} res - Fetch response
   * @returns {Promise<string>} Response text
   */
  const readText = async (res) => { try { return await res.text(); } catch { return ""; } };

  /**
   * Read response as JSON
   * @param {Response} res - Fetch response
   * @returns {Promise<Object|null>} Parsed JSON or null
   */
  const readJson = async (res) => {
    const t = await readText(res);
    try { return JSON.parse(t); } catch { return null; }
  };

  /**
   * Make API request with auth headers
   * @param {string} path - API endpoint path
   * @param {Object} opts - Fetch options
   * @param {Object} config - Configuration options
   * @param {string|HTMLElement} config.loadingElement - Element to show loading in
   * @param {string} config.loadingText - Loading text
   * @param {boolean} config.handleErrors - Whether to handle errors automatically
   * @param {string} config.errorContext - Context for error messages
   * @returns {Promise<Response>} Fetch response
   */
  const api = async (path, opts, config = {}) => {
    const url = path.startsWith("http") ? path : (API_BASE + path);
    const o = Object.assign({}, opts || {});
    o.headers = H(o.headers || {});

    // Show loading if element specified
    if (config.loadingElement) {
      showLoading(config.loadingElement, config.loadingText || "Yükleniyor...");
    }

    try {
      const response = await fetch(url, o);

      // Hide loading if element specified
      if (config.loadingElement) {
        hideLoading(config.loadingElement);
      }

      // Handle errors if requested
      if (config.handleErrors && !response.ok) {
        handleApiError(response, config.errorContext);
      }

      return response;
    } catch (error) {
      // Hide loading if element specified
      if (config.loadingElement) {
        hideLoading(config.loadingElement);
      }

      // Handle errors if requested
      if (config.handleErrors) {
        handleError(error, config.errorContext);
      }

      throw error;
    }
  };

  /**
   * Enhanced API call with automatic loading states and error handling
   * @param {string} path - API endpoint path
   * @param {Object} opts - Fetch options
   * @param {Object} config - Configuration options
   * @param {string|HTMLElement} config.loadingElement - Element to show loading in
   * @param {string} config.loadingText - Loading text
   * @param {boolean} config.handleErrors - Whether to handle errors automatically (default: true)
   * @param {string} config.errorContext - Context for error messages
   * @param {boolean} config.returnJson - Whether to return parsed JSON (default: false)
   * @returns {Promise<Response|Object>} Fetch response or parsed JSON
   */
  const apiCall = async (path, opts = {}, config = {}) => {
    const defaultConfig = {
      handleErrors: true,
      returnJson: false,
      ...config
    };

    const response = await api(path, opts, defaultConfig);

    if (defaultConfig.returnJson) {
      return await readJson(response);
    }

    return response;
  };

  /**
   * Check user authentication and role-based access
   * @param {string|Array} allowedRoles - Allowed roles or null for auth check only
   * @returns {boolean} True if access granted
   */
  const guard = async (allowedRoles) => {
    let user = getUser(), role = getRole();

    // If not authenticated, try to authenticate via API
    if(!user || !role) {
      try {
        const authUser = await apiCall('/api/auth/me', {}, { returnJson: true, handleErrors: false });
        if(authUser) {
          localStorage.setItem(KEYS.USER, authUser.upn || authUser.displayName);
          localStorage.setItem(KEYS.ROLE, authUser.role);
          user = authUser.upn || authUser.displayName;
          role = authUser.role;
        }
      } catch (error) {
        // Authentication failed, redirect to login
        window.location.href = "/ui/index.html";
        return false;
      }
    }

    if(!user || !role){ window.location.href = "/ui/index.html"; return false; }
    if(!allowedRoles) return true;
    const allowed = Array.isArray(allowedRoles) ? allowedRoles : [allowedRoles];
    if(!allowed.includes(role)){ window.location.href = "/ui/unauthorized.html"; return false; }
    return true;
  };

  /**
   * Set active navigation item
   * @param {string} key - Navigation key
   */
  const setActiveNav = (key) => {
    document.querySelectorAll("[data-nav]").forEach(a => {
      a.classList.toggle("active", a.dataset.nav === key);
    });
  };

  /**
   * Show loading spinner in element
   * @param {string|HTMLElement} element - Target element
   * @param {string} text - Loading text
   */
  const showLoading = (element, text = "Yükleniyor...") => {
    if(typeof element === 'string') element = document.querySelector(element);
    if(!element) return;
    element.innerHTML = `<div class="loading-spinner"><svg width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2"><path d="M21 12a9 9 0 1 1-6.219-8.56"/></svg><span>${text}</span></div>`;
  };

  /**
   * Hide loading spinner from element
   * @param {string|HTMLElement} element - Target element
   */
  const hideLoading = (element) => {
    if(typeof element === 'string') element = document.querySelector(element);
    if(!element) return;
    element.innerHTML = '';
  };

  /**
   * Toggle between light and dark theme
   */
  const toggleTheme = () => {
    const next = getTheme() === "light" ? "dark" : "light";
    setTheme(next);
    initThemeIcon();
    toast(`Tema ${next === "dark" ? "koyu" : "açık"} moda geçirildi`, "info");
  };

  /**
   * Initialize theme toggle icon based on current theme
   */
  const initThemeIcon = () => {
    const themeIcon = document.getElementById('themeIcon');
    if(themeIcon && window.UTS?.icon){
      themeIcon.innerHTML = getTheme() === 'dark' ? window.UTS.icon('sun') : window.UTS.icon('moon');
    }
  };

  /**
   * Generate role-based sidebar navigation
   * @param {string} role - User role
   * @param {string} currentPage - Current page identifier
   * @returns {string} Sidebar HTML
   */
  function generateSidebar(role, currentPage) {
    if (!window.UTS?.icon) {
      console.error('UTS.icon not available');
      return '';
    }

    const baseMenus = {
      admin: [
        { page: 'admin', icon: 'dashboard', label: 'Dashboard', url: '/ui/admin.html' },
        { page: 'inventory', icon: 'assets', label: 'Envanter', url: '/ui/inventory.html' },
        { page: 'assignments', icon: 'assignments', label: 'Zimmet', url: '/ui/assignments.html' },
        { page: 'it', icon: 'tickets', label: 'Ticket Yönetimi', url: '/ui/it.html' }
      ],
      it: [
        { page: 'it', icon: 'dashboard', label: 'Dashboard', url: '/ui/it.html' },
        { page: 'inventory', icon: 'assets', label: 'Envanter', url: '/ui/inventory.html' },
        { page: 'assignments', icon: 'assignments', label: 'Zimmet', url: '/ui/assignments.html' },
        { page: 'it', icon: 'tickets', label: 'Ticket Havuzu', url: '/ui/it.html#tickets' },
        { page: 'it', icon: 'chart', label: 'Raporlar', url: '/ui/it.html#reports' }
      ],
      user: [
        { page: 'personel', icon: 'dashboard', label: 'Dashboard', url: '/ui/personel.html' },
        { page: 'personel', icon: 'add', label: 'Talep Oluştur', url: '/ui/personel.html#create' },
        { page: 'personel', icon: 'tickets', label: 'Taleplerim', url: '/ui/personel.html#my-tickets' }
      ]
    };

    const roleMap = {
      [ROLES.ADMIN]: 'admin',
      [ROLES.IT]: 'it',
      [ROLES.PERSONEL]: 'user',
      [ROLES.AKADEMISYEN]: 'user'
    };

    const menuKey = roleMap[role] || 'user';
    const items = baseMenus[menuKey];
    const user = getUser() || 'Kullanıcı';
    const roleBadgeClass = `role-${role.toLowerCase()}` || 'role-default';

    const sidebarHTML = `
      <div class="sb-brand">
        <div class="sb-logo">UTS</div>
        <div>
          <div class="sb-title">Üniversite Ticket Sistemi</div>
          <div class="sb-sub">${user}</div>
          <div class="sb-role ${roleBadgeClass}">${role}</div>
        </div>
      </div>
      <nav class="sb-nav">
        ${items.map(item => `
          <a class="sb-link ${currentPage === item.page ? 'active' : ''}" href="${item.url}" data-nav="${item.page}">
            <span class="sb-icon">${window.UTS.icon(item.icon)}</span>
            ${item.label}
          </a>
        `).join('')}
        <div class="sb-divider"></div>
        <a class="sb-link" href="/ui/index.html" onclick="localStorage.clear()">
          <span class="sb-icon">${window.UTS.icon('logout')}</span>
          Çıkış
        </a>
      </nav>
    `;

    const sidebar = document.getElementById('sidebar');
    if (sidebar) sidebar.innerHTML = sidebarHTML;
    return sidebarHTML;
  }

  /**
   * Initialize user info in header elements
   */
  function initUserInfo() {
    const user = getUser() || 'Kullanıcı';
    const role = getRole() || 'Misafir';
    const elements = {
      userName: user,
      userAvatar: user.charAt(0).toUpperCase(),
      userRole: role
    };
    Object.entries(elements).forEach(([id, value]) => {
      const el = document.getElementById(id);
      if (el) el.textContent = value;
    });
  }

  // ✅ Get home page based on role
  function getHomePage(role) {
    const homePages = new Map([
      ['Admin', '/ui/admin.html'],
      ['IT', '/ui/it.html'],
      ['Personel', '/ui/personel.html'],
      ['Akademisyen', '/ui/akademisyen.html']
    ]);
    return homePages.get(role) || '/ui/index.html';
  }

  // Logout function
  async function logout() {
    try {
      await University.apiCall('/api/auth/logout', { method: 'POST' }, { handleErrors: false });
    } catch (error) {
      // Ignore logout API errors
    }
    localStorage.clear();
    window.location.href = '/ui/index.html';
  }

  /**
   * Handle general errors with toast notification
   * @param {Error|string} error - Error object or message
   * @param {string} context - Error context
   */
  const handleError = (error, context = '') => {
    console.error('Error:', error, context);
    let message = typeof error === 'string' ? error : error?.message || error?.status ? `HTTP ${error.status}: ${error.statusText || 'Bilinmeyen hata'}` : 'Bir hata oluştu';
    if (context) message = `${context}: ${message}`;
    toast(message, 'error');
  };

  /**
   * Handle API response errors with toast notification
   * @param {Response} response - Fetch response
   * @param {string} context - Error context
   */
  const handleApiError = (response, context = '') => {
    const statusMessages = {
      400: 'Geçersiz istek',
      401: 'Yetkilendirme hatası',
      403: 'Erişim reddedildi',
      404: 'Bulunamadı',
      500: 'Sunucu hatası'
    };
    let message = statusMessages[response?.status] || `HTTP ${response?.status || 'Bilinmeyen'}`;
    if (context) message = `${context}: ${message}`;
    toast(message, 'error');
  };

  /**
   * Show success toast notification
   * @param {string} message - Success message
   * @param {string} context - Message context
   */
  const showSuccess = (message, context = '') => toast(context ? `${context}: ${message}` : message, 'ok');

  /**
   * Show warning toast notification
   * @param {string} message - Warning message
   * @param {string} context - Message context
   */
  const showWarning = (message, context = '') => toast(context ? `${context}: ${message}` : message, 'warn');

  /**
   * Show info toast notification
   * @param {string} message - Info message
   * @param {string} context - Message context
   */
  const showInfo = (message, context = '') => toast(context ? `${context}: ${message}` : message, 'info');

  // expose global
  window.University = {
    API_BASE,
    KEYS,
    ROLES,
    H,
    api,
    apiCall,
    readText,
    readJson,
    toast,
    guard,
    setActiveNav,
    showLoading,
    hideLoading,
    toggleTheme,
    getTheme,
    generateSidebar,
    initThemeIcon,
    initUserInfo,
    getUser,
    getRole,
    getHomePage,
    logout,
    handleError,
    handleApiError,
    showSuccess,
    showWarning,
    showInfo
  };

  // Auto-initialize theme icon when DOM is ready
  if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', () => {
      initThemeIcon();
      initUserInfo();
    });
  } else {
    initThemeIcon();
    initUserInfo();
  }
})();
