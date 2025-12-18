# Kurulum Rehberi

## Sistem Gereksinimleri

- .NET 8 SDK
- Node.js 16+ ve npm
- SQLite3 (opsiyonel, Entity Framework dahildir)

## Adım 1: Backend Kurulumu

### 1. Backend klasörüne girin
```bash
cd backend
```

### 2. Paketleri yükleyin (otomatik)
```bash
dotnet restore
```

### 3. Veritabanı migrasyonlarını uygulayın
```bash
dotnet ef database update
```

Bu, SQLite veritabanını oluşturacak ve tabloları oluşturacaktır.

### 4. Backend'i çalıştırın
```bash
dotnet run
```

Backend, `https://localhost:5001` veya `http://localhost:5000` adresinde çalışacaktır.

## Adım 2: Frontend Kurulumu

### 1. Frontend klasörüne girin (yeni terminal)
```bash
cd frontend
```

### 2. Bağımlılıkları yükleyin
```bash
npm install
```

### 3. Frontend'i geliştirme modunda çalıştırın
```bash
npm start
```

Frontend otomatik olarak `http://localhost:3000` adresinde açılacaktır.

## Adım 3: Uygulamayı Test Edin

### Ana Sayfa
- `http://localhost:3000` - Ana sayfa (Admin/Kullanıcı seçim)

### Admin Paneli
- Admin Paneline Git'e tıklayın veya `http://localhost:3000/admin/dashboard` adresine gidin

#### Admin İşlemlerine Örnek:
1. **İstasyonlar**: Yeni istasyon ekleyin (koordinatlar halihazırda tanımlıdır)
2. **Araçlar**: Yeni araç kiralayın (isteğe bağlı)
3. **Kargolar**: Sistem tarafından oluşturulan kargolar görüntülenebilir
4. **Rota Planla**: 
   - Araç seçin
   - İstasyonlar seçin
   - Rotayı planlayın (algoritma otomatik olarak çalışacak)
5. **Harita**: Tüm rotaları harita üzerinde görüntüleyin

### Kullanıcı Paneli
- Kullanıcı Paneline Git'e tıklayın veya `http://localhost:3000/user/dashboard` adresine gidin

#### Kullanıcı İşlemlerine Örnek:
1. **Kargo Gönder**: Yeni kargo gönderin
   - İstasyon seçin
   - Ağırlık ve miktar girin
2. **Kargolarım**: Gönderilen kargolarını takip edin

## Veritabanı Bilgisi

### Dosya Konumu
```
backend/cargo_system.db
```

### Önceden Tanımlanmış Veriler

#### İstasyonlar (12 adet - Kocaeli İlçeleri)
- Başiskele: 40.7732, 29.6833
- Çayırova: 40.8245, 29.7567
- Darıca: 40.7833, 29.8667
- Derince: 40.7342, 29.7667
- Dilovası: 40.9167, 29.9500
- Gebze: 40.8950, 29.4500
- Gölcük: 40.6667, 29.6333
- Kandıra: 41.2833, 29.5833
- Karamürsel: 40.9500, 29.5500
- Kartepe: 40.7500, 29.4333
- Körfez: 40.6500, 29.8333
- İzmit: 40.7667, 29.9333

#### Araçlar (3 adet - Varsayılan)
- Vehicle 1: 500 kg kapasite, Şirkete ait
- Vehicle 2: 750 kg kapasite, Şirkete ait
- Vehicle 3: 1000 kg kapasite, Şirkete ait

## Senaryo Testleri

### Senaryo 1: Dengeli Dağılım (Tüm istasyonlar)
```
Toplam Ağırlık: 1445 kg
Toplam Kargo: 113
Beklenen: 3 araç ile tamamlanabilir
```

### Senaryo 2: Az İstasyon, Yüksek Yoğunluk
```
Toplam Ağırlık: 905 kg
Toplam Kargo: 118
Beklenen: 2-3 araç
```

### Senaryo 3: Kapasite Aşımı
```
Toplam Ağırlık: 2700 kg
Toplam Kargo: 17
Beklenen: 4. araç kiralanması gerekebilir
```

### Senaryo 4: Düşük Yoğunluk, Dağıtılmış
```
Toplam Ağırlık: 1150 kg
Toplam Kargo: 88
Beklenen: 2-3 araç
```

## API Endpoints Referansı

### Base URL: `http://localhost:5000/api`

#### İstasyonlar
- `GET /stations` - Tümünü getir
- `GET /stations/{id}` - Detayı getir
- `POST /stations` - Yeni ekle
- `PUT /stations/{id}` - Güncelle
- `DELETE /stations/{id}` - Sil

#### Araçlar
- `GET /vehicles` - Tümünü getir
- `POST /vehicles` - Yeni ekle
- `DELETE /vehicles/{id}` - Sil

#### Kargolar
- `GET /cargos` - Tümünü getir
- `GET /cargos/station/{stationId}` - İstasyondaki kargolar
- `GET /cargos/user/{userId}` - Kullanıcı kargoları
- `POST /cargos` - Yeni ekle
- `PUT /cargos/{id}/status/{status}` - Durum güncelle

#### Rotalar
- `GET /routes` - Tümünü getir
- `GET /routes/vehicle/{vehicleId}` - Araç rotaları
- `POST /routes/plan` - Rota planla
- `GET /routes/statistics` - İstatistikler

## Sorun Giderme

### Backend Bağlantı Hatası
```
"Failed to connect to localhost:5000"
```
**Çözüm**: Backend'in çalıştığından emin olun. Terminal'de `dotnet run` komutunu çalıştırmış olun.

### CORS Hatası
```
"Access to XMLHttpRequest blocked by CORS policy"
```
**Çözüm**: Backend'in CORS yapılandırması kontrol edin. Frontend URL'i frontend port'una (3000) eklenmeli.

### Veritabanı Hatası
```
"Database locked"
```
**Çözüm**: Diğer pencerelerden veritabanına erişim kapatın veya `cargo_system.db` dosyasını silin.

### Npm Paketleri Yüklenemedi
```
npm ERR! code ERESOLVE
```
**Çözüm**: 
```bash
npm install --legacy-peer-deps
```

## Daha Fazla İşlem

### Frontend Build Etme
```bash
cd frontend
npm run build
```

### Backend Publish Etme
```bash
cd backend
dotnet publish -c Release
```

### Veritabanını Sıfırla
```bash
cd backend
# Veritabanını silin
rm cargo_system.db
# Yeni migration uygulayın
dotnet ef database update
```

## Geliştirme Ipuçları

- **Hot Reload**: Frontend otomatik olarak yenilenir
- **API Testing**: Postman veya VS Code REST Client kullanabilirsiniz
- **Debug**: VS Code'de `launch.json` yapılandırması ekleyerek debug edebilirsiniz
- **Logs**: Backend logs'ları konsola yazdırılır

## İletişim ve Destek

Sorularınız için:
- edestek2.kocaeli.edu.tr forumunu kullanın
- Araştırma Görevlileri: İbrahim Şahan, Neslihan Bengisu Çolak
