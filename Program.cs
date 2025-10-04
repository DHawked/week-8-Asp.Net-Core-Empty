using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// MVC Servislerinin Eklenmesi
// MVC uygulama özelliklerini etkinleştirmek ve hem view'leri hem de controller'ları kullanabilmek için gerekli servisleri ekliyoruz
builder.Services.AddControllersWithViews();

// Statik Dosyaların Kullanımının Belirtilmesi
// wwwroot klasöründe bulunan statik dosyaların (CSS, JS, resimler vb.) kullanılmasını sağlayacak konfigürasyonları ekliyoruz
builder.Services.AddDirectoryBrowser();

var app = builder.Build();

// Statik dosyaların servis edilmesi için middleware eklenmesi
app.UseStaticFiles();

// Routing Konfigürasyonu
// Tarayıcıdan gelen isteklerin doğru şekilde yönlendirilmesini sağlamak amacıyla routing yapılandırmasını tamamlıyoruz
app.UseRouting();

// Varsayılan Routing
// Anasayfanız için bir varsayılan routing yapılandırması ekliyoruz
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();

/*
 * ASP.NET Core MVC Kavramları ve Metotların Açıklamaları:
 * 
 * Controller: MVC deseninde iş mantığını yöneten sınıflardır. HTTP isteklerini alır, işler ve uygun view'ı döndürür.
 * Action: Controller içindeki metodlardır. Her action bir HTTP isteğine karşılık gelir ve belirli bir işlemi gerçekleştirir.
 * Model: Uygulamanın veri yapısını ve iş mantığını temsil eden sınıflardır. Veritabanı tabloları, DTO'lar vb. olabilir.
 * View: Kullanıcı arayüzünü oluşturan Razor sayfalarıdır. HTML, CSS ve Razor syntax kullanarak dinamik içerik oluşturur.
 * Razor: ASP.NET Core'da kullanılan view engine'dir. C# kodunu HTML içinde kullanmaya olanak sağlar.
 * RazorView: Razor syntax kullanılarak oluşturulan view dosyalarının derlenmiş halidir.
 * wwwroot: Statik dosyaların (CSS, JavaScript, resimler, fontlar vb.) saklandığı klasördür. Web sunucusu tarafından doğrudan servis edilir.
 * 
 * builder.Build(): WebApplicationBuilder'ı kullanarak tüm konfigürasyonları tamamlar ve WebApplication nesnesini oluşturur.
 * app.Run(): Uygulamayı başlatır ve HTTP isteklerini dinlemeye başlar. Bu metot çağrıldıktan sonra uygulama çalışır duruma gelir.
 */
