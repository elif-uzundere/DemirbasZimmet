# DemirbasZinnet

Kurumsal demirbaş kayıtlarını, birim atamalarını ve zimmet geçmişini yönetmek için geliştirilmiş tam yığın (full-stack) envanter ve zimmet takip uygulamasıdır.

## Kullanılan Teknolojiler

- **Backend:** ASP.NET Core Web API, Entity Framework Core, SQL Server, JWT Authentication
- **Frontend:** React (Vite)
- **Test:** xUnit

## Temel Özellikler

- **Kimlik Doğrulama & Yetkilendirme:** JWT tabanlı giriş ve `Admin` rolü kontrolü
- **Demirbaş Yönetimi (CRUD):** Arama, durum filtreleme (`Depoda`, `Zimmetli`, `Arizali`) ve sayfalama destekli listeleme, yeni kayıt ekleme, güncelleme ve silme
- **Birim & Zimmet Takibi:** Demirbaşları birimlerle ilişkilendirme ve zimmet geçmişini detay sayfasında görüntüleme
- **Doğrulama Kuralları:** DTO bazlı veri doğrulama (yeni kayıtlarda yalnızca `Depoda` veya `Arizali` durumları kabul edilir; `Zimmetli` durumu zimmet atamasıyla güncellenir)

## Kurulum ve Çalıştırma

### 1. Backend (API)
```powershell
cd Api
dotnet run
```
API varsayılan olarak `http://localhost:5253` adresinde çalışır.

### 2. Frontend (React)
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