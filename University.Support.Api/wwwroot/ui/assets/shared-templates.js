// Shared Templates for Üniversite Ticket Sistemi
(() => {
  /**
   * Generate personel/akademisyen page template
   * @param {string} role - User role ('personel' or 'akademisyen')
   * @returns {string} HTML template
   */
  const generateUserPageTemplate = (role) => {
    const titleMap = {
      'personel': 'Personel Paneli',
      'akademisyen': 'Akademisyen Paneli'
    };

    const subtitleMap = {
      'personel': 'Talep oluştur ve taleplerinizi takip edin',
      'akademisyen': 'Talep oluştur ve taleplerinizi takip edin'
    };

    const guardRoles = ["Admin", "IT", "Personel", "Akademisyen"];

    return `<!doctype html>
<html lang="tr">
<head>
  <meta charset="utf-8" />
  <meta name="viewport" content="width=device-width,initial-scale=1" />
  <title>${titleMap[role]} | Üniversite Ticket Sistemi</title>
  <link rel="stylesheet" href="/ui/assets/theme.css" />
  <link rel="stylesheet" href="/ui/assets/app.css" />
  <script src="/ui/assets/icons.js"></script>
  <script src="/ui/assets/app.js"></script>
  <script src="/ui/assets/breadcrumb.js"></script>
  <script>
    // ✅ CRITICAL: ${role} role guard (Admin and IT can also access)
    if(!University.guard(${JSON.stringify(guardRoles)})) {
      // guard() will redirect to unauthorized.html
    }
  </script>
</head>
<body>
  <div class="app">
    <aside class="sidebar" id="sidebar">
      <!-- Sidebar will be generated dynamically -->
    </aside>

    <main class="content">
      <div id="breadcrumb"></div>
      <div class="topbar">
        <div class="hgroup">
          <div class="h1">${titleMap[role]}</div>
          <div class="h2">${subtitleMap[role]}</div>
        </div>
        <div class="flex-center">
          <div class="user-context">
            <div class="user-avatar" id="userAvatar"></div>
            <div class="user-info">
              <div class="user-name" id="userName"></div>
              <div class="user-role" id="userRole"></div>
            </div>
          </div>
          <button class="theme-toggle" onclick="University.toggleTheme()" title="Tema Değiştir">
            <span id="themeIcon"></span>
          </button>
          <button class="btn" onclick="University.logout()">Çıkış</button>
        </div>
      </div>

      <!-- Tabs -->
      <div class="tabs">
        <button class="tab active" onclick="switchTab('dashboard')">Dashboard</button>
        <button class="tab" onclick="switchTab('create')">Talep Oluştur</button>
        <button class="tab" onclick="switchTab('my-tickets')">Taleplerim</button>
      </div>

      <!-- Dashboard Tab -->
      <div id="tab_dashboard" class="tab-content active">
        <div class="card">
          <h2>Dashboard</h2>
          <p class="meta">Talep durumunuz ve istatistikler</p>

          <div class="grid-stats">
            <div class="stat-card">
              <div class="stat-icon" id="icon_total"></div>
              <div class="stat-value" id="stat_totalTickets">-</div>
              <div class="stat-label">Toplam Talebim</div>
            </div>
            <div class="stat-card">
              <div class="stat-icon" id="icon_open"></div>
              <div class="stat-value" id="stat_openTickets">-</div>
              <div class="stat-label">Açık Talepler</div>
            </div>
            <div class="stat-card">
              <div class="stat-icon" id="icon_progress"></div>
              <div class="stat-value" id="stat_inProgressTickets">-</div>
              <div class="stat-label">İşlemde</div>
            </div>
            <div class="stat-card">
              <div class="stat-icon" id="icon_closed"></div>
              <div class="stat-value" id="stat_closedTickets">-</div>
              <div class="stat-label">Kapalı</div>
            </div>
          </div>
        </div>
      </div>

      <!-- Create Ticket Tab -->
      <div id="tab_create" class="tab-content">
        <div class="card">
          <h2>Yeni Talep Oluştur</h2>
          <p class="meta">IT destek talebi oluşturun</p>

          <div class="form-grid-compact">
            <div>
              <label class="label">Konu *</label>
              <input type="text" class="inp" id="ticketSubject" placeholder="Talep konusu" />
            </div>

            <div>
              <label class="label">Kategori *</label>
              <select class="inp" id="ticketCategory">
                <option value="">Kategori seçin</option>
                <option value="Donanım">Donanım</option>
                <option value="Yazılım">Yazılım</option>
                <option value="Ağ">Ağ/İnternet</option>
                <option value="Hesap">Hesap/Erişim</option>
                <option value="Diğer">Diğer</option>
              </select>
            </div>

            <div>
              <label class="label">Lokasyon</label>
              <input type="text" class="inp" id="ticketLocation" placeholder="Bina/Oda numarası" />
            </div>

            <div>
              <label class="label">İlgili Seri No (varsa)</label>
              <input type="text" class="inp" id="ticketSerial" placeholder="Cihaz seri numarası" />
            </div>

            <div>
              <label class="label">Açıklama *</label>
              <textarea class="inp" id="ticketMessage" rows="5" placeholder="Sorununuzu detaylı açıklayın"></textarea>
            </div>

            <button class="btn" onclick="createTicket()">Talep Oluştur</button>
          </div>
        </div>
      </div>

      <!-- My Tickets Tab -->
      <div id="tab_my-tickets" class="tab-content">
        <div class="card">
          <h2>Taleplerim</h2>
          <p class="meta">Oluşturduğunuz tüm talepler</p>

          <div class="margin-top-16">
            <input type="text" class="inp" placeholder="Talep ara..." id="searchMyTickets" />
          </div>

          <div id="myTicketsList" class="margin-top-16">
            <p class="meta">Yükleniyor...</p>
          </div>
        </div>
      </div>
    </main>
  </div>

<script>
(function(){
  // ✅ Initialize UI
  University.initThemeIcon();
  University.initUserInfo();

  // ✅ Render icons
  if(window.UTS && window.UTS.icon) {
    document.getElementById('icon_total').innerHTML = window.UTS.icon('tickets', 32);
    document.getElementById('icon_open').innerHTML = window.UTS.icon('warning', 32);
    document.getElementById('icon_progress').innerHTML = window.UTS.icon('refresh', 32);
    document.getElementById('icon_closed').innerHTML = window.UTS.icon('check', 32);
  }

  // ✅ Generate dynamic sidebar
  const role = University.getRole();
  University.generateSidebar(role, '${role}');

  // ✅ Initialize breadcrumb
  if (window.UTS_Breadcrumb) {
    window.UTS_Breadcrumb.initBreadcrumb('${role}');
  }

  // Tab switching
  window.switchTab = function(tabName) {
    // Hide all tabs
    document.querySelectorAll('.tab-content').forEach(t => t.classList.remove('active'));
    document.querySelectorAll('.tab').forEach(t => t.classList.remove('active'));

    // Show selected tab
    document.getElementById('tab_' + tabName).classList.add('active');
    event.target.classList.add('active');
  };

  // Handle hash navigation
  function handleHash() {
    const hash = window.location.hash.substring(1);
    const validTabs = ['dashboard', 'create', 'my-tickets'];
    if (hash && validTabs.includes(hash)) {
      switchTab(hash);
    }
  }

  window.addEventListener('hashchange', handleHash);
  handleHash(); // Check on load

  // ✅ Load dashboard stats
  async function loadDashboard() {
    try {
      const res = await University.api('/api/tickets/my');
      if(!res.ok) {
        console.error('Failed to load my tickets');
        return;
      }
      const tickets = await University.readJson(res);

      const total = tickets.length;
      const open = tickets.filter(t => t.status === 'Open').length;
      const inProgress = tickets.filter(t => t.status === 'InProgress').length;
      const closed = tickets.filter(t => t.status === 'Closed').length;

      document.getElementById('stat_totalTickets').textContent = total;
      document.getElementById('stat_openTickets').textContent = open;
      document.getElementById('stat_inProgressTickets').textContent = inProgress;
      document.getElementById('stat_closedTickets').textContent = closed;
    } catch(e) {
      console.error('Dashboard load error:', e);
    }
  }

  // ✅ Load my tickets
  async function loadMyTickets() {
    try {
      const res = await University.api('/api/tickets/my');
      if(!res.ok) {
        document.getElementById('myTicketsList').innerHTML = '<p class="meta">Talepler yüklenemedi</p>';
        return;
      }
      const tickets = await University.readJson(res);

      if(!tickets || tickets.length === 0) {
        document.getElementById('myTicketsList').innerHTML = '<p class="meta">Henüz talep oluşturmadınız</p>';
        return;
      }

      const html = tickets.map(t => {
        const statusClass = t.status === 'Open' ? 'status-open' : t.status === 'InProgress' ? 'status-progress' : 'status-closed';
        return \`
          <div class="list-item">
            <div class="list-item">
              <div>
                <strong>#\${t.id} - \${t.subject || 'Başlıksız'}</strong>
                <div class="meta">Kategori: \${t.category || '-'} | Oluşturma: \${new Date(t.createdAt).toLocaleDateString()}</div>
              </div>
              <span class="pill \${statusClass}">\${t.status || '-'}</span>
            </div>
          </div>
        \`;
      }).join('');

      document.getElementById('myTicketsList').innerHTML = html;
    } catch(e) {
      console.error('My tickets load error:', e);
    }
  }

  // ✅ Create ticket
  window.createTicket = async function() {
    const subject = document.getElementById('ticketSubject').value.trim();
    const category = document.getElementById('ticketCategory').value;
    const location = document.getElementById('ticketLocation').value.trim();
    const serial = document.getElementById('ticketSerial').value.trim();
    const message = document.getElementById('ticketMessage').value.trim();

    if(!subject) {
      University.toast('Konu zorunludur', 'warn');
      return;
    }

    if(!category) {
      University.toast('Kategori seçiniz', 'warn');
      return;
    }

    if(!message) {
      University.toast('Açıklama zorunludur', 'warn');
      return;
    }

    try {
      const res = await University.api('/api/tickets', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          subject,
          category,
          location,
          relatedSerialNo: serial,
          message
        })
      });

      if(!res.ok) {
        University.toast('Talep oluşturulamadı', 'error');
        return;
      }

      University.toast('Talep başarıyla oluşturuldu', 'ok');

      // Clear form
      document.getElementById('ticketSubject').value = '';
      document.getElementById('ticketCategory').value = '';
      document.getElementById('ticketLocation').value = '';
      document.getElementById('ticketSerial').value = '';
      document.getElementById('ticketMessage').value = '';

      // Reload data
      loadDashboard();
      loadMyTickets();

      // Switch to my tickets tab
      switchTab('my-tickets');
    } catch(e) {
      console.error('Create ticket error:', e);
      University.toast('Talep oluşturulurken hata oluştu', 'error');
    }
  };

  // Initialize
  loadDashboard();
  loadMyTickets();
})();
</script>
</body>
</html>`;
  };

  // Expose template generator
  window.UTS_Templates = {
    generateUserPageTemplate
  };
})();
