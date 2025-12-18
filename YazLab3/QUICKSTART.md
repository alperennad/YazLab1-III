# Quick Start Rehberi

## 1. Veritabanı Oluştur ve Backend'i Çalıştır

```bash
cd backend
dotnet ef database update
dotnet run
```

Backend `http://localhost:5000` adresinde çalışacaktır.

## 2. Frontend'i Çalıştır (Yeni Terminal)

```bash
cd frontend
npm install
npm start
```

Frontend `http://localhost:3000` adresinde açılacaktır.

## 3. Örnek API İstekleri

### İstasyonları Getir
```bash
curl -X GET http://localhost:5000/api/stations
```

### Yeni Kargo Ekle
```bash
curl -X POST http://localhost:5000/api/cargos \
  -H "Content-Type: application/json" \
  -d '{
    "stationId": 1,
    "weight": 100,
    "quantity": 5,
    "userId": "user_demo"
  }'
```

### Rota Planla
```bash
curl -X POST http://localhost:5000/api/routes/plan \
  -H "Content-Type: application/json" \
  -d '{
    "vehicleId": 1,
    "stationIds": [1, 2, 3, 4],
    "plannedDate": "2025-12-20"
  }'
```

### Rotaları Getir
```bash
curl -X GET http://localhost:5000/api/routes
```

## 4. Admin Panelinde Temel İşlemler

### Senaryo 1: Tüm İstasyonlardan Kargo Topla

1. **Admin Dashboard** → Tüm istatistikleri görüntüle
2. **Rota Planla** → 
   - Araç: Vehicle 1 veya Vehicle 2 seçin
   - İstasyonlar: Tüm istasyonları seçin
   - Tarih: Bugünkü tarihi seçin
   - Rotayı Planla'ya tıklayın
3. **Rotalar** → Oluşturulan rotaları görüntüleyin
4. **Harita** → Tüm rotaları harita üzerinde görüntüleyin

### Senaryo 2: Belirli İstasyonlardan Optimize Rota

1. **Rota Planla** →
   - Araç: Vehicle 3 seçin (1000 kg kapasite)
   - İstasyonlar: Senaryo 3 istasyonlarını seçin:
     - Çayırova
     - Dilovası
     - Gebze
     - İzmit
   - Rotayı Planla'ya tıklayın
2. **Rotalar** → Mesafe ve maliyeti kontrol edin

### Senaryo 3: Kullanıcı Kargo Gönderi

1. **User Paneline Git** → Kullanıcı paneline geçin
2. **Kargo Gönder** →
   - İstasyon: Başiskele seçin
   - Ağırlık: 50 kg girin
   - Miktar: 10 girin
   - Kargo Gönder'e tıklayın
3. **Admin Paneline Dön** → Yeni kargo **Kargolar** sekmesinde görünecektir
4. **Rota Planla** → Bu kargosunu içeren rota planlayın

## 5. Doğrulama Kontrol Listesi

- [ ] Backend başarıyla çalışıyor (`http://localhost:5000/api/stations` çalışıyor)
- [ ] Frontend başarıyla çalışıyor (`http://localhost:3000` açılıyor)
- [ ] 12 istasyon veritabanında bulunuyor
- [ ] 3 araç bulunuyor
- [ ] Admin Dashboard istatistikleri gösteriyor
- [ ] Rota planlama başarıyla çalışıyor
- [ ] Harita rotaları gösteriyor
- [ ] Kullanıcı kargo gönderebiliyor

## 6. Hata Ayıklama

### Backend Hatası: "database is locked"
```bash
# Veritabanını sıfırla
cd backend
rm cargo_system.db
dotnet ef database update
dotnet run
```

### Frontend Hatası: "Cannot find module"
```bash
cd frontend
rm -rf node_modules package-lock.json
npm install
npm start
```

### CORS Hatası
- Backend'in CORS yapılandırması kontrol edin
- Frontend port'u (3000) backend'in whitelist'inde olmalı

## 7. Senaryo Veri Girdileri

Senaryo 1 kargolarını manuel olarak eklemek için:

```javascript
// Console'da çalıştırabilirsiniz (Browser DevTools)
const stations = [1,2,3,4,5,6,7,8,9,10,11,12];
const cargos = [
  {stationId: 1, weight: 120, quantity: 10},
  {stationId: 2, weight: 80, quantity: 8},
  {stationId: 3, weight: 200, quantity: 15},
  // ... devamı
];
```

## 8. Performans İpuçları

- **Büyük Rotalar**: 15+ istasyon ile rota planlama birkaç saniye sürebilir
- **Veritabanı Optimize**: SQLite varsayılan ayarları kullanılmaktadır
- **Frontend Performans**: Modern tarayıcı kullanın (Chrome, Firefox, Safari)

## İlk Defa Çalıştırma Kontrol Listesi

```bash
# 1. Backend setup
cd backend
dotnet restore
dotnet ef database update

# 2. Backend çalıştır
dotnet run
# Terminal'de "Now listening on: https://localhost:5001" göreceksiniz

# 3. Yeni terminal aç
cd frontend
npm install

# 4. Frontend çalıştır
npm start
# Tarayıcı otomatik olarak açılacaktır
```

## Sonraki Adımlar

- Admin panelinde senaryo testlerini çalıştırın
- Farklı istasyon kombinasyonları deneyin
- Rota maliyetlerini karşılaştırın
- API'yi Postman'da test edin
