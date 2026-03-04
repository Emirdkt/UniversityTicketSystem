// Breadcrumb Navigation Component
(() => {
  /**
   * Generate breadcrumb navigation HTML
   * @param {Array} crumbs - Array of breadcrumb items {label, url, active}
   * @returns {string} HTML string for breadcrumb navigation
   */
  const generateBreadcrumb = (crumbs) => {
    if (!crumbs || crumbs.length === 0) return '';

    const breadcrumbHTML = `
      <nav class="breadcrumb" aria-label="Breadcrumb">
        <ol class="breadcrumb-list">
          ${crumbs.map((crumb, index) => {
            const isLast = index === crumbs.length - 1;
            const isActive = crumb.active || isLast;

            return `
              <li class="breadcrumb-item ${isActive ? 'active' : ''}">
                ${isActive ?
                  `<span class="breadcrumb-current">${crumb.label}</span>` :
                  `<a href="${crumb.url || '#'}" class="breadcrumb-link">${crumb.label}</a>`
                }
              </li>
            `;
          }).join('')}
        </ol>
      </nav>
    `;

    return breadcrumbHTML;
  };

  /**
   * Initialize breadcrumb for current page
   * @param {string} currentPage - Current page identifier
   */
  const initBreadcrumb = (currentPage) => {
    const breadcrumbConfig = {
      'admin': [
        { label: 'Dashboard', url: '/ui/admin.html', active: currentPage === 'admin' }
      ],
      'staff': [
        { label: 'Dashboard', url: '/ui/staff.html', active: currentPage === 'staff' }
      ],
      'it': [
        { label: 'Dashboard', url: '/ui/it.html', active: currentPage === 'it' }
      ],
      'personel': [
        { label: 'Dashboard', url: '/ui/personel.html', active: currentPage === 'personel' }
      ],
      'akademisyen': [
        { label: 'Dashboard', url: '/ui/akademisyen.html', active: currentPage === 'akademisyen' }
      ],
      'inventory': [
        { label: 'Dashboard', url: '/ui/admin.html' },
        { label: 'Envanter', active: true }
      ],
      'assignments': [
        { label: 'Dashboard', url: '/ui/admin.html' },
        { label: 'Zimmet', active: true }
      ]
    };

    const crumbs = breadcrumbConfig[currentPage];
    if (crumbs) {
      const breadcrumbContainer = document.getElementById('breadcrumb');
      if (breadcrumbContainer) {
        breadcrumbContainer.innerHTML = generateBreadcrumb(crumbs);
      }
    }
  };

  // Expose functions globally
  window.UTS_Breadcrumb = {
    generateBreadcrumb,
    initBreadcrumb
  };
})();
