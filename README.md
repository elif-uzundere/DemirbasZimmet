# DemirbasZinnet

Kurumsal demirbaş kayıtlarını, birim atamalarını ve zimmet geçmişini yönetmek için geliştirilmiş tam yığın (full-stack) envanter ve zimmet takip uygulamasıdır.

## Kullanılan Teknolojiler

- **Backend:** ASP.NET Core Web API, Entity Framework Core, SQL Server, JWT Authentication
- **Frontend:** React (Vite)
- **Canlı Bildirim:** Node.js & Socket.io
- **Test:** xUnit

## Temel Özellikler

- **Kimlik Doğrulama & Yetkilendirme:** JWT tabanlı giriş ve `Admin` rolü kontrolü
- **Demirbaş Yönetimi (CRUD):** Arama, durum filtreleme (`Depoda`, `Zimmetli`, `Arizali`) ve sayfalama destekli listeleme, yeni kayıt ekleme, güncelleme ve silme
- **Birim & Zimmet Takibi:** Demirbaşları birimlerle ilişkilendirme ve zimmet geçmişini detay sayfasında görüntüleme
- **Doğrulama Kuralları:** DTO bazlı veri doğrulama (yeni kayıtlarda yalnızca `Depoda` veya `Arizali` durumları kabul edilir; `Zimmetli` durumu zimmet atamasıyla güncellenir)

## Örnek Kullanıcı Bilgileri

| Rol | E-posta | Şifre |
|---|---|---|
| Admin | `admin@demirbas.com` | `Admin123!` |

## Kurulum ve Çalıştırma
### Ön koşullar
- .NET SDK, Node.js ve yerel bir SQL Server kurulu olmalıdır.
- `Api/appsettings.Example.json` dosyasını `Api/appsettings.Development.json` adıyla kopyalayın.
  Bağlantı dizesindeki `Server=.` kısmını kendi SQL Server adınıza göre düzenleyin.
- Veritabanı, API ilk çalıştığında migration ile otomatik oluşturulur.

### Çalıştırma sırası
Üç ayrı terminalde sırasıyla: (1) API, (2) Socket.io bildirim sunucusu (port 4000), (3) React arayüzü.
Ayrıntılar aşağıdadır.

### 1. Backend (API)
```powershell
cd Api
dotnet run
```
API varsayılan olarak `http://localhost:5253` adresinde çalışır. Swagger arayüzüne `http://localhost:5253/swagger` adresinden ulaşılabilir.

### 2. Frontend (React)
Yeni bir terminal açarak:
```powershell
cd client
npm install
npm run dev
```
Arayüz varsayılan olarak `http://localhost:5173` adresinde açılır.

### 3. Birim Testleri
```powershell
dotnet test Api.Tests
```
### 4. Canlı Bildirim Sunucusu (Socket.io)
Yeni bir terminal açarak:
```powershell
cd notify-server
npm install
node server.js
```
## Ekran Görüntüleri

### Giriş Ekranı
![Giriş Ekranı](screenshots/login.png)

### Demirbaş Listesi
![Demirbaş Listesi](screenshots/list.png)

### Yeni Demirbaş Ekleme
![Yeni Demirbaş Ekleme](screenshots/form.png)

### Demirbaş Detay
![Demirbaş Detay](screenshots/detail.png)

### Birim Test Sonuçları
![Test Sonuçları](screenshots/tests.png)

## Yapay Zekâ Aracı Kullanımı

Proje geliştirme sürecinde karşılaşılan API/Frontend entegrasyon hatalarının (HTTP 400, bağlantı ve durum eşleştirme sorunları) giderilmesinde, dokümantasyon (`README.md`) şablonunun düzenlenmesinde ve teslim öncesi kontrol aşamalarında yapay zekâ asistanından (Google Gemini) destek alınmıştır. Kod mimarisi, veritabanı işlemleri, testlerin çalıştırılması ve teslim kontrolleri geliştirici tarafından incelenip uygulanmıştır.