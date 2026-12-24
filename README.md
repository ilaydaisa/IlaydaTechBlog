# Ilayda Tech Blog

ASP.NET Core MVC ile geliştirdiğim kişisel blog uygulaması. Ziyaretçiler yazıları okur, yönetici panelden yazı ekler, düzenler ve siler.

## Özellikler

- Yazı listeleme ve detay sayfaları
- Yazı ekleme, düzenleme ve silme için yönetim paneli
- Session tabanlı yönetici girişi (30 dakika zaman aşımı), hash'lenmiş parola
- Formlarda CSRF koruması ve sunucu tarafı doğrulama
- Açılışta otomatik uygulanan EF Core migration'ları

## Teknolojiler

C#, .NET 10, ASP.NET Core MVC, Entity Framework Core, SQLite, Bootstrap

## Kurulum

[.NET 10 SDK](https://dotnet.microsoft.com/download) gerekir.

```bash
git clone https://github.com/ilaydaisa/IlaydaTechBlog.git
cd IlaydaTechBlog
dotnet run --launch-profile http
```

Uygulama http://localhost:5079 adresinde açılır. Yönetim paneli `/Admin/Login` adresindedir.

### Yönetici hesabı

Yönetici bilgileri repoda tutulmaz. Tanımlanmadıkça panele giriş kapalıdır.

Önce parolanın hash'ini üretin:

```bash
dotnet run -- hash-password
```

Çıkan hash'i kullanıcı adıyla birlikte kaydedin:

```bash
dotnet user-secrets set "Admin:Username" "kullanici-adi"
dotnet user-secrets set "Admin:PasswordHash" "uretilen-hash"
```

Sunucuda aynı değerler `Admin__Username` ve `Admin__PasswordHash` ortam değişkenleriyle verilir.

## Proje yapısı

```text
Controllers/   Sayfa, yazı ve yönetim controller'ları
Data/          EF Core DbContext
Migrations/    Veritabanı migration'ları
Models/        Yazı ve giriş modelleri
Views/         Razor sayfaları
wwwroot/       CSS, JavaScript ve kütüphaneler
```

## Bilinen sınırlamalar

Bu bir öğrenme projesidir. Tek yönetici hesabı destekler ve giriş denemelerini sınırlamaz.
