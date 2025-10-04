# ASP.NET Core Empty MVC Projesi

Bu proje, ASP.NET Core Empty template'i kullanılarak MVC (Model-View-Controller) tasarım desenine uygun olarak yapılandırılmıştır.

## Proje Yapısı

```
Asp.Net Core Empty/
├── Controllers/          # Controller sınıfları
├── Models/              # Model sınıfları
├── Views/               # Razor view dosyaları
├── wwwroot/             # Statik dosyalar (CSS, JS, resimler)
├── Program.cs           # Ana konfigürasyon dosyası
├── Asp.Net Core Empty.csproj  # Proje dosyası
└── README.md            # Bu dosya
```

## Özellikler

- ✅ MVC servisleri konfigüre edildi
- ✅ Statik dosya desteği aktif
- ✅ Routing sistemi yapılandırıldı
- ✅ Varsayılan routing pattern'i tanımlandı
- ✅ .NET 8.0 hedefleniyor

## Çalıştırma

Projeyi çalıştırmak için terminal/komut satırında proje klasöründe şu komutu kullanın:

```bash
dotnet run
```

Uygulama çalıştıktan sonra tarayıcınızda `https://localhost:5001` veya `http://localhost:5000` adresine gidebilirsiniz.

## Routing

Varsayılan routing pattern'i: `{controller=Home}/{action=Index}/{id?}`

Bu pattern'e göre:
- `/` → HomeController/Index action'ına yönlendirilir
- `/Home/Index` → HomeController/Index action'ına yönlendirilir
- `/Home/About` → HomeController/About action'ına yönlendirilir

## Geliştirme

### Controller Ekleme
Controllers klasörüne yeni controller sınıfları ekleyebilirsiniz.

### Model Ekleme
Models klasörüne veri modellerinizi ekleyebilirsiniz.

### View Ekleme
Views klasörüne Razor view dosyalarınızı ekleyebilirsiniz.

### Statik Dosyalar
CSS, JavaScript, resimler gibi statik dosyaları wwwroot klasörüne ekleyebilirsiniz.

## Teknolojiler

- ASP.NET Core 8.0
- MVC Pattern
- Razor View Engine
- C#

## Lisans

Bu proje eğitim amaçlı oluşturulmuştur.
