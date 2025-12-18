# 🚚 Kargo İşletme Sistemi - Proje Özeti

## Proje Başarıyla Tamamlandı ✅

Kocaeli Üniversitesi yazılım mühendisliği laboratuvarı için geliştirilmiş, modern web tabanlı **Kargo İşletme ve Rota Optimizasyon Sistemi** oluşturulmuştur.

## Teknoloji Stack

| Bileşen | Teknoloji |
|---------|-----------|
| **Backend API** | .NET 8 / ASP.NET Core |
| **Frontend UI** | React 18 + TypeScript |
| **Veritabanı** | SQLite |
| **Haritalandırma** | Leaflet + OpenStreetMap |
| **HTTP Client** | Axios |
| **Routing** | React Router v6 |

## Proje Yapısı

```
YazLab3/
├── backend/                 # .NET Core Backend
│   ├── Models/             # Veri modelleri (Station, Vehicle, Cargo, Route, RouteStop)
│   ├── Services/           # İş mantığı
│   │   ├── StationService.cs
│   │   ├── VehicleService.cs
│   │   ├── CargoService.cs
│   │   ├── RouteService.cs
│   │   └── RoutingAlgorithm.cs (Nearest Neighbor + 2-Opt)
│   ├── Controllers/        # API Endpoints
│   ├── Data/              # DbContext ve Migrations
│   ├── Dtos/              # Data Transfer Objects
│   ├── Program.cs         # Ana uygulama
│   └── CargoSystem.csproj # Project file
│
├── frontend/               # React + TypeScript Frontend
│   ├── src/
│   │   ├── pages/         # Sayfa bileşenleri
│   │   │   ├── AdminDashboard.tsx
│   │   │   ├── StationsPage.tsx
│   │   │   ├── VehiclesPage.tsx
│   │   │   ├── RoutesPage.tsx
│   │   │   ├── PlanRoutePage.tsx
│   │   │   ├── CargosPage.tsx
│   │   │   ├── MapPage.tsx
│   │   │   ├── UserDashboard.tsx
│   │   │   ├── SendCargoPage.tsx
│   │   │   └── UserCargosPage.tsx
│   │   ├── components/    # Yeniden kullanılabilir bileşenler
│   │   │   ├── Navbar.tsx
│   │   │   ├── Alert.tsx
│   │   │   ├── RouteMap.tsx
│   │   │   └── StationChecklist.tsx
│   │   ├── api/          # API istemci
│   │   ├── types/        # TypeScript arayüzleri
│   │   ├── styles/       # CSS dosyaları
│   │   ├── App.tsx       # Ana uygulama
│   │   └── index.tsx     # Entry point
│   ├── package.json
│   ├── tsconfig.json
│   ├── vite.config.ts
│   └── index.html
│
├── README.md             # Proje bilgileri
├── KURULUM.md           # Kurulum rehberi
├── QUICKSTART.md        # Hızlı başlangıç
├── API_DOCS.md          # API belgeleri
└── readME.md.txt        # Orijinal proje gereksinimleri
```

## Özellikler

### Admin Paneli

#### 1. **Dashboard**
- Toplam rotalar, mesafe, maliyet istatistikleri
- Tamamlanan rotalar sayacı
- Toplam kargo ağırlığı monitörü
- Ortalama rota maliyeti

#### 2. **İstasyonlar Yönetimi**
- Tüm istasyonları listele (12 Kocaeli ilçesi önceden tanımlı)
- Yeni istasyon ekle (Latitude/Longitude ile)
- İstasyon sil
- Harita entegrasyonu

#### 3. **Araçlar Yönetimi**
- Mevcut araçları listele (3 adet varsayılan)
- Yeni araç kiralama (500kg kapasite, 200₺ maliyetle)
- Araç kapasitesi ve kiralama maliyeti yönetimi

#### 4. **Rota Planlama**
- **Algoritma**: Nearest Neighbor + 2-Opt optimizasyon
- İstasyon seçimi (Checkbox ile)
- Araç seçimi
- Tarih belirleme
- Otomatik maliyet hesaplama

#### 5. **Rotalar Görüntüleme**
- Tüm rotaları listele
- Rota detaylarını görüntüle (durağlar, mesafe, maliyet)
- Rota durumunu güncelle (Planlandı → Devam → Tamamlandı)
- Harita üzerinde rota görüntüleme

#### 6. **Kargolar Yönetimi**
- Tüm kargolar listesi
- Kargo durumuna göre filtre
- Durum statistikleri (Bekleyen, Atanmış, Taşınıyor, Teslim)

#### 7. **Harita Görünümü**
- OpenStreetMap tabanlı interaktif harita
- Tüm istasyonları marker ile göster
- Tüm rotaları çizgi ile göster
- Rota renk kodlaması
- İstasyon ve rota popup'ları

### Kullanıcı Paneli

#### 1. **Dashboard**
- Rota istatistikleri
- Rota listesi
- Rota detay görüntüleme

#### 2. **Kargo Gönder**
- İstasyon seçimi (dropdown)
- Ağırlık girdisi (kg)
- Miktar girdisi
- Kargo gönderimi

#### 3. **Kargolarım**
- Gönderilen kargolar listesi
- Kargo durumu takibi
- Kargo detayları
- Rota bilgisi

## Veritabanı Tasarımı

### Tablolar

#### **Station** (İstasyon)
```
- Id (PK)
- Name (Unique)
- Latitude
- Longitude
- CreatedAt
```

#### **Vehicle** (Araç)
```
- Id (PK)
- Name
- Capacity (kg)
- RentalCost (₺)
- IsRented
- CreatedAt
```

#### **Cargo** (Kargo)
```
- Id (PK)
- StationId (FK → Station)
- Weight (kg)
- Quantity
- UserId
- Status (Enum: Pending, Assigned, InTransit, Delivered, Rejected)
- RouteId (FK → Route, nullable)
- CreatedAt
```

#### **Route** (Rota)
```
- Id (PK)
- VehicleId (FK → Vehicle)
- TotalDistance (km)
- FuelCost (₺)
- RentalCost (₺)
- TotalCost (₺)
- TotalWeight (kg)
- Status (Enum: Planned, InProgress, Completed, Cancelled)
- PlannedDate
- CreatedAt
```

#### **RouteStop** (Rota Durağı)
```
- Id (PK)
- RouteId (FK → Route)
- StationId (FK → Station)
- Sequence
- DistanceFromPrevious (km)
- CreatedAt
```

## Rota Optimizasyon Algoritması

### Yöntem: **Nearest Neighbor + 2-Opt**

#### Phase 1: Nearest Neighbor (İlk Rota Oluşturma)
```
1. İlk istasyonu başlangıç noktası olarak seç
2. Ziyaret edilmemiş istasyonlar arasından en yakın olanı seç
3. Seçilen istasyonu rotaya ekle
4. 2 ve 3. adımları tekrarla (tüm istasyonlar ziyaret edilene kadar)
```

#### Phase 2: 2-Opt (Rota İyileştirme)
```
1. Rota içinde iki kenarı seç
2. Aynı uzunluk ile ama zıt yönde bağla (reverse)
3. Mesafe azaldı mı kontrol et
4. Evet ise değişikliği uyguladı ileriye taşı
5. İyileştirme olmayıncaya kadar tekrarla
```

### Mesafe Hesaplama
- **Haversine Formülü** kullanılarak gerçekçi coğrafi mesafeler hesaplanır
- Dünya yarıçapı: 6371 km
- Sonuç: km cinsinden mesafe

### Maliyet Hesaplama
- **Yakıt Maliyeti** = Toplam Mesafe × 1 ₺/km
- **Kiralama Maliyeti** = Araç kiralama ücreti (varsa)
- **Toplam Maliyet** = Yakıt + Kiralama

## API Endpoints

### Temel URL
```
http://localhost:5000/api
```

### İstasyonlar
- `GET /stations` - Tüm istasyonlar
- `GET /stations/{id}` - Belirli istasyon
- `POST /stations` - Yeni istasyon ekle
- `PUT /stations/{id}` - İstasyon güncelle
- `DELETE /stations/{id}` - İstasyon sil

### Araçlar
- `GET /vehicles` - Tüm araçlar
- `POST /vehicles` - Yeni araç ekle
- `DELETE /vehicles/{id}` - Araç sil

### Kargolar
- `GET /cargos` - Tüm kargolar
- `GET /cargos/station/{stationId}` - İstasyon kargolar
- `GET /cargos/user/{userId}` - Kullanıcı kargoları
- `POST /cargos` - Yeni kargo ekle
- `PUT /cargos/{id}/status/{status}` - Durum güncelle

### Rotalar (En Önemli)
- `GET /routes` - Tüm rotalar
- `GET /routes/{id}` - Belirli rota
- `POST /routes/plan` - **Rota planla** ⭐
- `GET /routes/vehicle/{vehicleId}` - Araç rotaları
- `PUT /routes/{id}/status/{status}` - Rota durumu güncelle
- `GET /routes/statistics` - İstatistikler

## Önceden Tanımlanan Veriler

### İstasyonlar (Kocaeli İlçeleri)
```
1. Başiskele (40.7732, 29.6833)
2. Çayırova (40.8245, 29.7567)
3. Darıca (40.7833, 29.8667)
4. Derince (40.7342, 29.7667)
5. Dilovası (40.9167, 29.9500)
6. Gebze (40.8950, 29.4500)
7. Gölcük (40.6667, 29.6333)
8. Kandıra (41.2833, 29.5833)
9. Karamürsel (40.9500, 29.5500)
10. Kartepe (40.7500, 29.4333)
11. Körfez (40.6500, 29.8333)
12. İzmit (40.7667, 29.9333)
```

### Araçlar
```
1. Vehicle 1: 500 kg kapasite, Şirkete ait (Kiralama: 0₺)
2. Vehicle 2: 750 kg kapasite, Şirkete ait (Kiralama: 0₺)
3. Vehicle 3: 1000 kg kapasite, Şirkete ait (Kiralama: 0₺)
```

## Test Senaryoları

Projedeki dört senaryo ve beklenen sonuçlar:

### **Senaryo 1: Dengeli Dağılım** (Tüm 12 istasyon)
- Toplam Ağırlık: 1445 kg
- Toplam Kargo: 113 adet
- Beklenen: 3 araç yeterli

### **Senaryo 2: Az İstasyon, Yüksek Yoğunluk** (6 istasyon)
- Toplam Ağırlık: 905 kg
- Toplam Kargo: 118 adet
- Beklenen: Rota optimizasyonu kritik

### **Senaryo 3: Kapasite Aşımı** (4 istasyon)
- Toplam Ağırlık: 2700 kg (Kapasite: 2250 kg)
- Toplam Kargo: 17 adet
- Beklenen: 4. araç kiralanması gerekli

### **Senaryo 4: Dağıtılmış Düşük Yoğunluk** (5 istasyon)
- Toplam Ağırlık: 1150 kg
- Toplam Kargo: 88 adet
- Beklenen: Mesafe optimizasyonu ile 2-3 araç

## Başlangıç

### Backend
```bash
cd backend
dotnet ef database update
dotnet run
```

### Frontend
```bash
cd frontend
npm install
npm start
```

Tarayıcı `http://localhost:3000` adresinde otomatik açılacaktır.

## Dosyalar ve Belgelendirme

| Dosya | Açıklama |
|-------|----------|
| `README.md` | Proje bilgileri ve teknik detaylar |
| `KURULUM.md` | Adım adım kurulum rehberi |
| `QUICKSTART.md` | Hızlı başlangıç ve örnek senaryolar |
| `API_DOCS.md` | Detaylı API belgeleri ve endpoint açıklamaları |
| `readME.md.txt` | Orijinal proje gereksinimleri |

## Temel Özellikler Kontrol Listesi

- ✅ Web uygulaması (React + TypeScript)
- ✅ Admin paneli (6 sayfadaki tüm özellikler)
- ✅ Kullanıcı paneli (3 sayfadaki tüm özellikler)
- ✅ Veritabanı (SQLite, 5 tablo, full relationships)
- ✅ API Backend (.NET 8)
- ✅ Rota optimizasyon algoritması (Nearest Neighbor + 2-Opt)
- ✅ Maliyet hesaplama (yakıt + kiralama)
- ✅ Harita entegrasyonu (Leaflet + OpenStreetMap)
- ✅ İstasyon yönetimi (CRUD)
- ✅ Araç yönetimi (CRUD)
- ✅ Kargo takibi ve yönetimi
- ✅ Rota planlama ve görüntüleme
- ✅ İstatistikler dashboard
- ✅ Veri validasyonu
- ✅ CORS ayarları
- ✅ Dokumentasyon

## Sonraki Adımlar / Geliştirmeler

Gelecekte eklenebilecek özellikler:

1. **Kullanıcı Yetkilendirme**: JWT authentication
2. **Gelişmiş Filtreler**: Tarih aralığı, durum filtreleri
3. **Rota Güncelleme**: Gerçek zamanlı rota takibi
4. **SMS/Email Bildirimleri**: Kargo durum güncellemeleri
5. **Export Fonksiyonu**: PDF, Excel rapor oluşturma
6. **Machine Learning**: Talep tahmini
7. **Multi-user Support**: Farklı operatörler
8. **Mobile App**: React Native ile mobil uygulama

## Lisans ve Sahiplik

Bu proje, **Kocaeli Üniversitesi**, Bilgisayar Mühendisliği Bölümü, Yazılım Lab. III (2025-2026 Güz, Proje III) kapsamında geliştirilmiştir.

**Proje Başlangıç**: 10 Aralık 2025
**Proje Biti**: 28 Aralık 2025

---

**Geliştirici**: AI Assistant (GitHub Copilot)
**Sunuş Tarihi**: 11 Aralık 2025, 13:30, Büyük Amfi

## İletişim

Sorularınız için resmi destek kanalları:
- **Forum**: edestek2.kocaeli.edu.tr
- **Araştırma Görevlileri**: 
  - Arş. Gör. İbrahim Şahan
  - Arş. Gör. Neslihan Bengisu Çolak
