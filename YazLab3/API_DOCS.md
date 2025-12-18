# API Belgeleri

## Base URL
```
http://localhost:5000/api
```

## Veri Tipleri

### Station
```typescript
{
  id: number;
  name: string;
  latitude: number;
  longitude: number;
}
```

### Vehicle
```typescript
{
  id: number;
  name: string;
  capacity: number;           // kg
  rentalCost: number;         // ₺
  isRented: boolean;
}
```

### Cargo
```typescript
{
  id: number;
  stationId: number;
  stationName: string;
  weight: number;             // kg
  quantity: number;
  userId: string;
  status: "Pending" | "Assigned" | "InTransit" | "Delivered" | "Rejected";
}
```

### Route
```typescript
{
  id: number;
  vehicleId: number;
  vehicleName: string;
  totalDistance: number;      // km
  fuelCost: number;           // ₺
  rentalCost: number;         // ₺
  totalCost: number;          // ₺
  totalWeight: number;        // kg
  status: "Planned" | "InProgress" | "Completed" | "Cancelled";
  stops: RouteStop[];
}
```

### RouteStop
```typescript
{
  id: number;
  stationId: number;
  stationName: string;
  latitude: number;
  longitude: number;
  sequence: number;
  distanceFromPrevious: number; // km
}
```

## Endpoints

### Stations

#### GET /stations
Tüm istasyonları getir.

**Response:**
```json
[
  {
    "id": 1,
    "name": "Başiskele",
    "latitude": 40.7732,
    "longitude": 29.6833
  }
]
```

#### GET /stations/{id}
Belirli bir istasyonu getir.

**Parameters:**
- `id` (integer): İstasyon ID'si

**Response:**
```json
{
  "id": 1,
  "name": "Başiskele",
  "latitude": 40.7732,
  "longitude": 29.6833
}
```

#### POST /stations
Yeni istasyon ekle.

**Request Body:**
```json
{
  "name": "Yeni İstasyon",
  "latitude": 40.8,
  "longitude": 29.8
}
```

**Response:** `201 Created`
```json
{
  "id": 13,
  "name": "Yeni İstasyon",
  "latitude": 40.8,
  "longitude": 29.8
}
```

#### PUT /stations/{id}
İstasyonu güncelle.

**Parameters:**
- `id` (integer): İstasyon ID'si

**Request Body:**
```json
{
  "name": "Güncellenmiş Adı",
  "latitude": 40.85,
  "longitude": 29.85
}
```

**Response:** `200 OK`

#### DELETE /stations/{id}
İstasyonu sil.

**Parameters:**
- `id` (integer): İstasyon ID'si

**Response:** `200 OK`

---

### Vehicles

#### GET /vehicles
Tüm araçları getir.

**Response:**
```json
[
  {
    "id": 1,
    "name": "Vehicle 1",
    "capacity": 500,
    "rentalCost": 0,
    "isRented": false
  }
]
```

#### GET /vehicles/{id}
Belirli bir aracı getir.

**Response:** Vehicle object

#### POST /vehicles
Yeni araç ekle (kiralama).

**Request Body:**
```json
{
  "name": "Kiralanmış Araç",
  "capacity": 500,
  "rentalCost": 200
}
```

**Response:** `201 Created`

#### DELETE /vehicles/{id}
Aracı sil.

---

### Cargos

#### GET /cargos
Tüm kargolar.

**Response:**
```json
[
  {
    "id": 1,
    "stationId": 1,
    "stationName": "Başiskele",
    "weight": 100,
    "quantity": 5,
    "userId": "user_demo",
    "status": "Pending"
  }
]
```

#### GET /cargos/station/{stationId}
Belirli bir istasyondaki kargolar.

**Parameters:**
- `stationId` (integer): İstasyon ID'si

#### GET /cargos/user/{userId}
Belirli bir kullanıcının kargolar.

**Parameters:**
- `userId` (string): Kullanıcı ID'si

#### GET /cargos/{id}
Belirli bir kargoyu getir.

#### POST /cargos
Yeni kargo ekle.

**Request Body:**
```json
{
  "stationId": 1,
  "weight": 100,
  "quantity": 5,
  "userId": "user_demo"
}
```

**Response:** `201 Created`

#### PUT /cargos/{id}/status/{status}
Kargo durumunu güncelle.

**Parameters:**
- `id` (integer): Kargo ID'si
- `status` (string): `Pending`, `Assigned`, `InTransit`, `Delivered`, `Rejected`

**Response:** `200 OK`

#### DELETE /cargos/{id}
Kargoyu sil.

---

### Routes

#### GET /routes
Tüm rotalar.

**Response:**
```json
[
  {
    "id": 1,
    "vehicleId": 1,
    "vehicleName": "Vehicle 1",
    "totalDistance": 45.23,
    "fuelCost": 45.23,
    "rentalCost": 0,
    "totalCost": 45.23,
    "totalWeight": 350,
    "status": "Planned",
    "stops": [...]
  }
]
```

#### GET /routes/{id}
Belirli bir rotayı getir.

#### GET /routes/vehicle/{vehicleId}
Belirli bir aracın rotaları.

#### POST /routes/plan
Rota planla (En önemli endpoint!).

**Request Body:**
```json
{
  "vehicleId": 1,
  "stationIds": [1, 2, 3, 4],
  "plannedDate": "2025-12-20T00:00:00Z"
}
```

**Response:** `201 Created`
```json
{
  "id": 5,
  "vehicleId": 1,
  "vehicleName": "Vehicle 1",
  "totalDistance": 125.45,
  "fuelCost": 125.45,
  "rentalCost": 0,
  "totalCost": 125.45,
  "totalWeight": 450,
  "status": "Planned",
  "stops": [
    {
      "id": 1,
      "stationId": 1,
      "stationName": "Başiskele",
      "latitude": 40.7732,
      "longitude": 29.6833,
      "sequence": 1,
      "distanceFromPrevious": 0
    },
    ...
  ]
}
```

#### PUT /routes/{id}/status/{status}
Rota durumunu güncelle.

**Parameters:**
- `id` (integer): Rota ID'si
- `status` (string): `Planned`, `InProgress`, `Completed`, `Cancelled`

**Response:** `200 OK`

#### GET /routes/statistics
Rota istatistikleri.

**Response:**
```json
{
  "totalRoutes": 5,
  "totalDistance": 523.12,
  "totalCost": 523.12,
  "averageCost": 104.62,
  "completedRoutes": 2,
  "totalCargoWeight": 1850
}
```

---

## HTTP Status Codes

| Code | Anlamı |
|------|--------|
| 200 | OK - İstek başarılı |
| 201 | Created - Kaynak oluşturuldu |
| 400 | Bad Request - Geçersiz istek |
| 404 | Not Found - Kaynak bulunamadı |
| 500 | Server Error - Sunucu hatası |

## Hata Yanıtları

```json
{
  "message": "Detaylı hata mesajı"
}
```

## CORS Ayarları

Backend, aşağıdaki origin'den istekleri kabul eder:
- `http://localhost:3000` (Frontend)

## Örnek İstekler

### Curl ile Rota Planla

```bash
curl -X POST http://localhost:5000/api/routes/plan \
  -H "Content-Type: application/json" \
  -d '{
    "vehicleId": 1,
    "stationIds": [1, 2, 3, 4, 5],
    "plannedDate": "2025-12-20T00:00:00Z"
  }'
```

### JavaScript/Fetch ile Kargo Ekle

```javascript
const addCargo = async () => {
  const response = await fetch('http://localhost:5000/api/cargos', {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({
      stationId: 1,
      weight: 100,
      quantity: 5,
      userId: 'user_demo'
    })
  });
  
  return await response.json();
};
```

### Axios ile İstasyon Getir

```javascript
import axios from 'axios';

const getStations = async () => {
  const { data } = await axios.get('http://localhost:5000/api/stations');
  return data;
};
```

## Rate Limiting

Rate limiting bulunmamaktadır.

## Authentication

Authentication bulunmamaktadır (Demo amaçlı).

## Versioning

API versioning bulunmamaktadır. Tüm endpoints v0 olarak kabul edilir.

## Geliştirme İpuçları

- **Testing**: Postman veya Insomnia kullanarak test edin
- **Logging**: Tüm istekler backend loglarında görünür
- **Pagination**: Büyük veri setleri için pagination uygulanmamıştır
