// Üniversite Ticket Sistemi - LocalStorage Mock Store
(() => {
  const STORE_KEYS = {
    ASSETS: 'uts_assets',
    ASSIGNMENTS: 'uts_assignments',
    TICKETS: 'uts_tickets'
  };

  // ✅ ASSET STORE
  const AssetStore = {
    getAll() {
      const data = localStorage.getItem(STORE_KEYS.ASSETS);
      return data ? JSON.parse(data) : this.seedAssets();
    },

    getById(id) {
      const assets = this.getAll();
      return assets.find(a => a.id === id);
    },

    save(assets) {
      localStorage.setItem(STORE_KEYS.ASSETS, JSON.stringify(assets));
    },

    add(asset) {
      const assets = this.getAll();
      const newAsset = {
        id: Date.now(),
        assetTag: asset.assetTag || `AST-${Date.now()}`,
        productName: asset.productName,
        serialNumber: asset.serialNumber,
        category: asset.category || 'Diğer',
        status: asset.status || 'Boşta',
        location: asset.location || '',
        purchaseDate: asset.purchaseDate || new Date().toISOString().split('T')[0],
        notes: asset.notes || '',
        createdAt: new Date().toISOString(),
        updatedAt: new Date().toISOString()
      };
      assets.push(newAsset);
      this.save(assets);
      return newAsset;
    },

    update(id, updates) {
      const assets = this.getAll();
      const index = assets.findIndex(a => a.id === id);
      if (index !== -1) {
        assets[index] = { ...assets[index], ...updates, updatedAt: new Date().toISOString() };
        this.save(assets);
        return assets[index];
      }
      return null;
    },

    delete(id) {
      const assets = this.getAll();
      const filtered = assets.filter(a => a.id !== id);
      this.save(filtered);
      return true;
    },

    updateStatus(id, status) {
      return this.update(id, { status });
    },

    seedAssets() {
      const seedData = [
        {
          id: 1,
          assetTag: 'AST-001',
          productName: 'Dell Latitude 5420',
          serialNumber: 'DL5420-2024-001',
          category: 'Laptop',
          status: 'Boşta',
          location: 'IT Deposu',
          purchaseDate: '2024-01-15',
          notes: 'i5-11. nesil, 16GB RAM, 512GB SSD',
          createdAt: '2024-01-15T10:00:00Z',
          updatedAt: '2024-01-15T10:00:00Z'
        },
        {
          id: 2,
          assetTag: 'AST-002',
          productName: 'HP EliteDesk 800 G6',
          serialNumber: 'HP800-2024-002',
          category: 'Masaüstü',
          status: 'Zimmetli',
          location: 'Mühendislik Fakültesi',
          purchaseDate: '2024-02-10',
          notes: 'i7-10. nesil, 32GB RAM, 1TB SSD',
          createdAt: '2024-02-10T10:00:00Z',
          updatedAt: '2024-02-10T10:00:00Z'
        },
        {
          id: 3,
          assetTag: 'AST-003',
          productName: 'Canon Pixma G3020',
          serialNumber: 'CNG3020-2024-003',
          category: 'Yazıcı',
          status: 'Boşta',
          location: 'IT Deposu',
          purchaseDate: '2024-03-05',
          notes: 'Renkli tanklı yazıcı',
          createdAt: '2024-03-05T10:00:00Z',
          updatedAt: '2024-03-05T10:00:00Z'
        },
        {
          id: 4,
          assetTag: 'AST-004',
          productName: 'Logitech MK270 Klavye-Mouse Set',
          serialNumber: 'LG270-2024-004',
          category: 'Aksesuar',
          status: 'Boşta',
          location: 'IT Deposu',
          purchaseDate: '2024-03-20',
          notes: 'Kablosuz set',
          createdAt: '2024-03-20T10:00:00Z',
          updatedAt: '2024-03-20T10:00:00Z'
        },
        {
          id: 5,
          assetTag: 'AST-005',
          productName: 'TP-Link TL-WR841N Router',
          serialNumber: 'TPL841-2024-005',
          category: 'Ağ Cihazı',
          status: 'Serviste',
          location: 'Servis',
          purchaseDate: '2024-01-10',
          notes: 'Arızalı, serviste',
          createdAt: '2024-01-10T10:00:00Z',
          updatedAt: '2024-01-10T10:00:00Z'
        }
      ];
      this.save(seedData);
      return seedData;
    }
  };

  // ✅ ASSIGNMENT STORE
  const AssignmentStore = {
    getAll() {
      const data = localStorage.getItem(STORE_KEYS.ASSIGNMENTS);
      return data ? JSON.parse(data) : this.seedAssignments();
    },

    getById(id) {
      const assignments = this.getAll();
      return assignments.find(a => a.id === id);
    },

    getByAssetId(assetId) {
      const assignments = this.getAll();
      return assignments.filter(a => a.assetId === assetId && a.status === 'Aktif');
    },

    save(assignments) {
      localStorage.setItem(STORE_KEYS.ASSIGNMENTS, JSON.stringify(assignments));
    },

    add(assignment) {
      const assignments = this.getAll();
      const newAssignment = {
        id: Date.now(),
        assignmentNo: `ZMT-${Date.now()}`,
        assetId: assignment.assetId,
        assetTag: assignment.assetTag,
        assetName: assignment.assetName,
        assignedTo: assignment.assignedTo,
        employeeId: assignment.employeeId,
        department: assignment.department,
        email: assignment.email,
        assignedDate: assignment.assignedDate || new Date().toISOString().split('T')[0],
        assignedBy: assignment.assignedBy || 'Admin',
        status: 'Aktif',
        notes: assignment.notes || '',
        createdAt: new Date().toISOString()
      };
      assignments.push(newAssignment);
      this.save(assignments);

      // Update asset status
      AssetStore.updateStatus(assignment.assetId, 'Zimmetli');

      return newAssignment;
    },

    returnAssignment(id) {
      const assignments = this.getAll();
      const index = assignments.findIndex(a => a.id === id);
      if (index !== -1) {
        assignments[index].status = 'İade Edildi';
        assignments[index].returnedDate = new Date().toISOString().split('T')[0];
        this.save(assignments);

        // Update asset status back to available
        AssetStore.updateStatus(assignments[index].assetId, 'Boşta');

        return assignments[index];
      }
      return null;
    },

    seedAssignments() {
      const seedData = [
        {
          id: 1,
          assignmentNo: 'ZMT-001',
          assetId: 2,
          assetTag: 'AST-002',
          assetName: 'HP EliteDesk 800 G6',
          assignedTo: 'Dr. Ahmet Yılmaz',
          employeeId: 'AKD-2024-001',
          department: 'Mühendislik Fakültesi',
          email: 'ahmet.yilmaz@universite.edu.tr',
          assignedDate: '2024-02-15',
          assignedBy: 'Admin',
          status: 'Aktif',
          notes: 'Ofis kullanımı için',
          createdAt: '2024-02-15T10:00:00Z'
        }
      ];
      this.save(seedData);
      return seedData;
    }
  };

  // ✅ TICKET STORE (for future use)
  const TicketStore = {
    getAll() {
      const data = localStorage.getItem(STORE_KEYS.TICKETS);
      return data ? JSON.parse(data) : [];
    },

    save(tickets) {
      localStorage.setItem(STORE_KEYS.TICKETS, JSON.stringify(tickets));
    }
  };

  // Expose to global
  window.UTS_Store = {
    Assets: AssetStore,
    Assignments: AssignmentStore,
    Tickets: TicketStore
  };
})();
