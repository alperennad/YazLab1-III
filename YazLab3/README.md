# Kargo İşletme Sistemi

Web tabanlı kargo yönetim ve rota optimizasyon sistemi. TypeScript, .NET ve SQLite kullanılarak geliştirilmiştir.

## Proje Yapısı

```
YazLab3/
├── backend/          # .NET Core API
│   ├── Models/       # Veri modelleri
│   ├── Services/     # İş mantığı ve servisler
│   ├── Controllers/  # API endpoints
│   ├── Data/         # Veritabanı context
│   ├── Dtos/         # Data transfer objects
│   └── Program.cs    # Ana uygulama
├── frontend/         # React + TypeScript SPA
│   ├── src/
│   │   ├── pages/    # Sayfa bileşenleri
│   │   ├── components/ # Yeniden kullanılabilir bileşenler
│   │   ├── api/      # API istemci
│   │   ├── types/    # TypeScript tipleri
│   │   └── styles/   # CSS dosyaları
│   └── public/       # Statik dosyalar
└── README.md
```

## Teknoloji Stack

- **Backend**: .NET 8 / ASP.NET Core
- **Frontend**: React 18 + TypeScript
- **Veritabanı**: SQLite
- **Haritalandırma**: Leaflet + OpenStreetMap

## Başlangıç

### Backend

```bash
cd backend
dotnet build
dotnet run
```

Backend, `http://localhost:5000` adresinde çalışacaktır.

### Frontend

```bash
cd frontend
npm install
npm start
```

Frontend, `http://localhost:3000` adresinde çalışacaktır.

## Özellikler

### Admin Paneli
- **Dashboard**: Genel istatistikler ve özet
- **İstasyonlar**: İstasyon yönetimi (CRUD)
- **Araçlar**: Araç yönetimi (CRUD)
- **Rota Planlama**: Sezgisel algoritma ile rota optimizasyonu
- **Kargolar**: Kargo takibi ve yönetimi
- **Harita**: Tüm rotaları görüntüle

### Kullanıcı Paneli
- **Dashboard**: Rota ve kargo özeti
- **Kargo Gönder**: Yeni kargo gönderimi
- **Kargolarım**: Gönderilen kargolarının takibi

## Rota Optimizasyon Algoritması

### Nearest Neighbor + 2-Opt
1. **Nearest Neighbor**: İlk rota oluşturma
2. **2-Opt**: Rota iyileştirme

Algoritma, minimum mesafe ve maliyeti hedefleyerek rotaları optimize eder.

## API Endpoints

### İstasyonlar
- `GET /api/stations` - Tüm istasyonlar
- `POST /api/stations` - Yeni istasyon ekle
- `PUT /api/stations/{id}` - İstasyon güncelle
- `DELETE /api/stations/{id}` - İstasyon sil

### Araçlar
- `GET /api/vehicles` - Tüm araçlar
- `POST /api/vehicles` - Yeni araç ekle

### Kargolar
- `GET /api/cargos` - Tüm kargolar
- `POST /api/cargos` - Yeni kargo ekle
- `GET /api/cargos/user/{userId}` - Kullanıcı kargoları

### Rotalar
- `GET /api/routes` - Tüm rotalar
- `POST /api/routes/plan` - Rota planla
- `GET /api/routes/statistics` - Rota istatistikleri

## Veri Modeli

### Station
```
- Id (PK)
- Name (Unique)
- Latitude
- Longitude
- CreatedAt
```

### Vehicle
```
- Id (PK)
- Name
- Capacity (kg)
- RentalCost
- IsRented
- CreatedAt
```

### Cargo
```
- Id (PK)
- StationId (FK)
- Weight (kg)
- Quantity
- UserId
- Status (Pending, Assigned, InTransit, Delivered)
- RouteId (FK, nullable)
- CreatedAt
```

### Route
```
- Id (PK)
- VehicleId (FK)
- TotalDistance (km)
- FuelCost
- RentalCost
- TotalCost
- TotalWeight (kg)
- Status (Planned, InProgress, Completed, Cancelled)
- PlannedDate
- CreatedAt
```

### RouteStop
```
- Id (PK)
- RouteId (FK)
- StationId (FK)
- Sequence
- DistanceFromPrevious (km)
- CreatedAt
```

## Önceden Tanımlanmış Veriler

### İstasyonlar (Kocaeli İlçeleri)
- Başiskele
- Çayırova
- Darıca
- Derince
- Dilovası
- Gebze
- Gölcük
- Kandıra
- Karamürsel
- Kartepe
- Körfez
- İzmit

### Araçlar
- Vehicle 1: 500 kg kapasite
- Vehicle 2: 750 kg kapasite
- Vehicle 3: 1000 kg kapasite

## Senaryolar

Proje, dört farklı senaryo için test edilmiştir:
- **Senaryo 1**: Dengeli kargo dağılımı
- **Senaryo 2**: Az sayıda istasyon, yüksek yoğunluk
- **Senaryo 3**: Kapasite aşımı gerektiren durum
- **Senaryo 4**: Sınırlı istasyonlar ile optimizasyon

## Geliştirici Notları

- CORS, frontend için yapılandırılmıştır
- Veritabanı otomatik olarak migrations ile oluşturulur
- Haversine formülü ile gerçekçi mesafe hesaplaması yapılır
- Rota çizimi algoritmik olarak yapılır (hazır harita servisleri kullanılmaz)

## Lisans

Bu proje, Kocaeli Üniversitesi yazılım mühendisliği laboratuvarı projesidir.
