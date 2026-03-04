# 📋 MANUEL TEST KILAVUZU
## Üniversite Ticket Sistemi - Envanter & Zimmet Modülü

---

## ✅ ÖN HAZIRLIK

### 1. Projeyi Çalıştırın
```bash
cd University.Support.Api
dotnet run
```

### 2. Tarayıcıda Açın
```
http://localhost:5000/ui/index.html
```

---

## 🧪 TEST SENARYOLARI

### TEST 1: Admin Girişi ve Dashboard

**Adımlar:**
1. Login sayfasında (index.html):
   - Kullanıcı Adı: `admin`
   - Rol: `Admin` seçin
   - "Giriş Yap" butonuna tıklayın

**Beklenen Sonuç:**
- ✅ Admin paneline yönlendirilmeli (`/ui/admin.html`)
- ✅ Sidebar'da "UTS" logosu görünmeli
- ✅ Kullanıcı adı "admin" ve rol "Admin" görünmeli
- ✅ Dashboard istatistikleri yüklenmeli:
  - Toplam Kullanıcı: 4
  - Toplam Ticket: 0
  - Toplam Varlık: 5
  - Aktif Zimmet: 1
- ✅ "Hızlı İşlemler" butonları görünmeli
- ✅ "Son Aktiviteler" bölümünde 1 zimmet aktivitesi görünmeli

---

### TEST 2: Envanter Modülü - Listeleme

**Adımlar:**
1. Admin panelinde "📦 Envanter Yönetimi" butonuna tıklayın
2. VEYA Sidebar'dan "Envanter" linkine tıklayın

**Beklenen Sonuç:**
- ✅ `/ui/inventory.html` sayfası açılmalı
- ✅ Sayfa başlığı: "Envanter Yönetimi"
- ✅ Arama kutusu, filtreler ve "Yeni Varlık Ekle" butonu görünmeli
- ✅ Tabloda 5 adet seed varlık listelenmeli:
  - AST-001: Dell Latitude 5420 (Boşta)
  - AST-002: HP EliteDesk 800 G6 (Zimmetli)
  - AST-003: Canon Pixma G3020 (Boşta)
  - AST-004: Logitech MK270 (Boşta)
  - AST-005: TP-Link Router (Serviste)
- ✅ Her satırda "Düzenle" butonu görünmeli
- ✅ "Boşta" durumundaki varlıklarda "Zimmet Ver" butonu görünmeli

---

### TEST 3: Envanter Modülü - Arama ve Filtreleme

**Adımlar:**
1. Arama kutusuna "Dell" yazın

**Beklenen Sonuç:**
- ✅ Sadece "Dell Latitude 5420" görünmeli

**Adımlar:**
2. Arama kutusunu temizleyin
3. "Durum" filtresinden "Boşta" seçin

**Beklenen Sonuç:**
- ✅ Sadece 3 varlık görünmeli (AST-001, AST-003, AST-004)

**Adımlar:**
4. "Kategori" filtresinden "Laptop" seçin

**Beklenen Sonuç:**
- ✅ Sadece "Dell Latitude 5420" görünmeli

---

### TEST 4: Envanter Modülü - Yeni Varlık Ekleme

**Adımlar:**
1. "Yeni Varlık Ekle" butonuna tıklayın
2. Modal açılmalı, formu doldurun:
   - Varlık Kodu: `AST-006` (otomatik dolu)
   - Ürün Adı: `Lenovo ThinkPad X1`
   - Seri Numarası: `LNV-X1-2024-006`
   - Kategori: `Laptop`
   - Durum: `Boşta`
   - Lokasyon: `IT Deposu`
   - Satın Alma Tarihi: Bugünün tarihi
   - Notlar: `Test varlık`
3. "Kaydet" butonuna tıklayın

**Beklenen Sonuç:**
- ✅ Modal kapanmalı
- ✅ "Varlık eklendi" toast mesajı görünmeli
- ✅ Tabloda yeni varlık görünmeli (toplam 6 varlık)
- ✅ Yeni varlık en altta listelenmeli

---

### TEST 5: Envanter Modülü - Varlık Düzenleme

**Adımlar:**
1. AST-006 satırında "Düzenle" butonuna tıklayın
2. Modal açılmalı, "Lokasyon" alanını değiştirin: `Mühendislik Fakültesi`
3. "Kaydet" butonuna tıklayın

**Beklenen Sonuç:**
- ✅ Modal kapanmalı
- ✅ "Varlık güncellendi" toast mesajı görünmeli
- ✅ Tabloda lokasyon güncellenmiş olmalı

---

### TEST 6: Zimmet Modülü - Listeleme

**Adımlar:**
1. Sidebar'dan "Zimmet" linkine tıklayın
2. VEYA Admin panelinden "📋 Zimmet Yönetimi" butonuna tıklayın

**Beklenen Sonuç:**
- ✅ `/ui/assignments.html` sayfası açılmalı
- ✅ Sayfa başlığı: "Zimmet Yönetimi"
- ✅ "Zimmet Ver" butonu görünmeli
- ✅ "Aktif Zimmetler" tablosunda 1 zimmet görünmeli:
  - ZMT-001: AST-002 - HP EliteDesk 800 G6
  - Teslim Alan: Dr. Ahmet Yılmaz
  - Sicil: AKD-2024-001
  - Birim: Mühendislik Fakültesi
- ✅ Her satırda "Çıktı Al" ve "Geri Al" butonları görünmeli

---

### TEST 7: Zimmet Modülü - Yeni Zimmet Verme

**Adımlar:**
1. "Zimmet Ver" butonuna tıklayın
2. Modal açılmalı, formu doldurun:
   - Varlık Seç: `AST-006 - Lenovo ThinkPad X1`
   - Teslim Alan: `Prof. Dr. Mehmet Demir`
   - Sicil/ID: `AKD-2024-002`
   - Birim: `Bilgisayar Mühendisliği`
   - E-posta: `mehmet.demir@universite.edu.tr`
   - Zimmet Tarihi: Bugünün tarihi (otomatik)
   - Notlar: `Ders için laptop`
3. "Zimmet Ver" butonuna tıklayın

**Beklenen Sonuç:**
- ✅ Modal kapanmalı
- ✅ "Zimmet başarıyla verildi" toast mesajı görünmeli
- ✅ Tabloda yeni zimmet görünmeli (toplam 2 zimmet)
- ✅ Zimmet No otomatik oluşturulmuş olmalı (ZMT-...)

---

### TEST 8: Zimmet Modülü - Envanter Durumu Kontrolü

**Adımlar:**
1. Sidebar'dan "Envanter" linkine tıklayın
2. AST-006 varlığını bulun

**Beklenen Sonuç:**
- ✅ AST-006 durumu "Zimmetli" olmalı
- ✅ "Zimmet Ver" butonu görünmemeli (çünkü zimmetli)

---

### TEST 9: Zimmet Modülü - Çıktı Alma (PRINT)

**Adımlar:**
1. Zimmet sayfasına dönün (`/ui/assignments.html`)
2. ZMT-001 veya yeni oluşturduğunuz zimmet satırında "Çıktı Al" butonuna tıklayın
3. Önizleme modalı açılmalı

**Beklenen Sonuç:**
- ✅ Modal açılmalı
- ✅ A4 formatında zimmet formu görünmeli:
  - Başlık: "ÜNİVERSİTE TİCKET SİSTEMİ - Varlık Zimmet Formu"
  - Zimmet Bilgileri bölümü (No, Tarih, Teslim Eden)
  - Varlık Bilgileri bölümü (Kod, Ürün, Seri No)
  - Teslim Alan Bilgileri bölümü (Ad, Sicil, Birim, Email)
  - İmza alanları (Teslim Alan / Teslim Eden)
  - Footer: Oluşturulma tarihi
- ✅ "Yazdır / PDF Kaydet" butonu görünmeli

**Adımlar:**
4. "Yazdır / PDF Kaydet" butonuna tıklayın

**Beklenen Sonuç:**
- ✅ Tarayıcı yazdırma dialogu açılmalı
- ✅ Önizlemede sadece form görünmeli (sidebar/header gizli)
- ✅ "PDF olarak kaydet" seçeneği ile PDF oluşturulabilmeli

---

### TEST 10: Zimmet Modülü - Zimmet Geri Alma

**Adımlar:**
1. Zimmet sayfasında ZMT-001 satırında "Geri Al" butonuna tıklayın
2. Onay dialogunda "Tamam" seçin

**Beklenen Sonuç:**
- ✅ "Zimmet geri alındı" toast mesajı görünmeli
- ✅ ZMT-001 tablodan kaybolmalı (sadece aktif zimmetler gösteriliyor)
- ✅ Toplam zimmet sayısı 1'e düşmeli

**Adımlar:**
3. Envanter sayfasına gidin
4. AST-002 varlığını bulun

**Beklenen Sonuç:**
- ✅ AST-002 durumu "Boşta" olmalı
- ✅ "Zimmet Ver" butonu tekrar görünmeli

---

### TEST 11: Rol Tabanlı Erişim Kontrolü - IT Kullanıcısı

**Adımlar:**
1. Çıkış yapın (Sidebar'dan "Çıkış" linki)
2. Login sayfasında:
   - Kullanıcı Adı: `it_user`
   - Rol: `IT` seçin
   - "Giriş Yap" butonuna tıklayın

**Beklenen Sonuç:**
- ✅ IT paneline yönlendirilmeli (`/ui/it.html`)
- ✅ Sidebar'da "Envanter" ve "Zimmet" linkleri görünmeli
- ✅ Envanter ve Zimmet sayfalarına erişebilmeli
- ✅ Tüm işlemler (ekleme, düzenleme, zimmet verme) çalışmalı

---

### TEST 12: Rol Tabanlı Erişim Kontrolü - Personel Kullanıcısı

**Adımlar:**
1. Çıkış yapın
2. Login sayfasında:
   - Kullanıcı Adı: `personel_user`
   - Rol: `Personel` seçin
   - "Giriş Yap" butonuna tıklayın

**Beklenen Sonuç:**
- ✅ Personel paneline yönlendirilmeli (`/ui/personel.html`)
- ✅ Sidebar'da "Envanter" ve "Zimmet" linkleri GÖRÜNMEMELI

**Adımlar:**
3. Tarayıcı adres çubuğuna manuel olarak yazın: `http://localhost:5000/ui/inventory.html`

**Beklenen Sonuç:**
- ✅ Unauthorized sayfasına yönlendirilmeli (`/ui/unauthorized.html`)
- ✅ "Yetkisiz Erişim" mesajı görünmeli
- ✅ "Panelime Dön" butonu ile `/ui/personel.html`'e dönebilmeli

---

### TEST 13: Tema Değiştirme

**Adımlar:**
1. Herhangi bir sayfada (örn: Admin paneli)
2. Sağ üstteki tema değiştirme butonuna (🌙/☀️) tıklayın

**Beklenen Sonuç:**
- ✅ Tema dark/light arasında geçiş yapmalı
- ✅ Icon değişmeli (dark'ta ☀️, light'ta 🌙)
- ✅ "Tema koyu/açık moda geçirildi" toast mesajı görünmeli
- ✅ Sayfa yenilendiğinde tema korunmalı (localStorage)

---

### TEST 14: Sidebar Navigasyon

**Adımlar:**
1. Admin olarak giriş yapın
2. Sidebar'daki her linke tıklayın:
   - Dashboard → `/ui/admin.html`
   - Envanter → `/ui/inventory.html`
   - Zimmet → `/ui/assignments.html`
   - Ticket Yönetimi → `/ui/it.html`

**Beklenen Sonuç:**
- ✅ Her link doğru sayfaya yönlendirmeli
- ✅ Aktif sayfa sidebar'da vurgulanmalı (active class)
- ✅ Her sayfada sidebar ve header tutarlı görünmeli

---

### TEST 15: LocalStorage Veri Kalıcılığı

**Adımlar:**
1. Envanter sayfasında yeni bir varlık ekleyin
2. Zimmet sayfasında yeni bir zimmet verin
3. Tarayıcıyı tamamen kapatın
4. Tarayıcıyı tekrar açın ve login yapın
5. Envanter ve Zimmet sayfalarını kontrol edin

**Beklenen Sonuç:**
- ✅ Eklediğiniz varlık hala listede olmalı
- ✅ Verdiğiniz zimmet hala aktif olmalı
- ✅ Tüm veriler localStorage'da kalıcı olmalı

---

## 🎯 BAŞARI KRİTERLERİ

### ✅ Tamamlanması Gerekenler:

- [x] **Envanter Modülü**
  - [x] Liste görüntüleme (5 seed varlık)
  - [x] Arama ve filtreleme
  - [x] Yeni varlık ekleme
  - [x] Varlık düzenleme
  - [x] Durum yönetimi (Boşta/Zimmetli/Serviste)
  - [x] Empty state (varlık yoksa)

- [x] **Zimmet Modülü**
  - [x] Aktif zimmetleri listeleme
  - [x] Yeni zimmet verme
  - [x] Zimmet geri alma
  - [x] Envanter durumu otomatik güncelleme
  - [x] Çıktı alma (Print/PDF)
  - [x] A4 formatında zimmet formu
  - [x] İmza alanları

- [x] **Navigasyon & Routing**
  - [x] Admin panelinden doğru linkler
  - [x] Sidebar menü çalışıyor
  - [x] Tüm sayfalar açılıyor
  - [x] Aktif sayfa vurgulanıyor

- [x] **Rol Tabanlı Erişim**
  - [x] Admin: Tüm sayfalara erişim
  - [x] IT: Envanter + Zimmet erişimi
  - [x] Personel/Akademisyen: Envanter + Zimmet ERİŞEMEZ
  - [x] Unauthorized redirect çalışıyor

- [x] **UI/UX**
  - [x] Boş sayfa yok
  - [x] Empty state mesajları
  - [x] Toast bildirimleri
  - [x] Modal'lar çalışıyor
  - [x] Tema değiştirme
  - [x] Responsive tasarım

- [x] **Veri Yönetimi**
  - [x] LocalStorage store
  - [x] Seed data
  - [x] CRUD operasyonları
  - [x] Veri kalıcılığı

---

## 📊 TEST SONUÇLARI

Test tamamlandığında bu bölümü doldurun:

| Test No | Test Adı | Durum | Notlar |
|---------|----------|-------|--------|
| 1 | Admin Girişi | ⬜ | |
| 2 | Envanter Listeleme | ⬜ | |
| 3 | Envanter Filtreleme | ⬜ | |
| 4 | Varlık Ekleme | ⬜ | |
| 5 | Varlık Düzenleme | ⬜ | |
| 6 | Zimmet Listeleme | ⬜ | |
| 7 | Zimmet Verme | ⬜ | |
| 8 | Envanter Durum Kontrolü | ⬜ | |
| 9 | Çıktı Alma | ⬜ | |
| 10 | Zimmet Geri Alma | ⬜ | |
| 11 | IT Erişim | ⬜ | |
| 12 | Personel Erişim Engeli | ⬜ | |
| 13 | Tema Değiştirme | ⬜ | |
| 14 | Sidebar Navigasyon | ⬜ | |
| 15 | Veri Kalıcılığı | ⬜ | |

**Durum:** ✅ Başarılı | ❌ Başarısız | ⬜ Test Edilmedi

---

## 🐛 HATA RAPORLAMA

Hata bulursanız:

1. Test numarasını not edin
2. Hatanın adımını belirtin
3. Beklenen ve gerçekleşen sonucu yazın
4. Tarayıcı console'unda hata var mı kontrol edin (F12)
5. Screenshot alın

---

## 📝 NOTLAR

- Tüm testler Chrome/Edge tarayıcısında yapılmalı
- LocalStorage temizlemek için: F12 → Application → Local Storage → Clear
- Seed data tekrar yüklemek için: LocalStorage'ı temizleyin ve sayfayı yenileyin

---

**Test Tarihi:** _____________  
**Test Eden:** _____________  
**Sonuç:** ⬜ Tüm testler başarılı | ⬜ Bazı testler başarısız | ⬜ Test tamamlanmadı
