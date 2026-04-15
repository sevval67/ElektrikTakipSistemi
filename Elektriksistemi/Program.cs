using Elektriksistemi.Business.Services;

var builder = WebApplication.CreateBuilder(args);

// 📌 Tüm servisleri BURADA ekle
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<DapperContext>();
builder.Services.AddScoped<HomeService>(); // 💡 EKLENEN SATIR

// --- SESSION SERVİSİ EKLE ---
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Middleware ayarları
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// --- SESSION MIDDLEWARE EKLE ---
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Login}/{id?}");

app.Run();
