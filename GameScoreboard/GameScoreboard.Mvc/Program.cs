using GameScoreboard.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Net;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

//builder.Services.AddDbContext<GameScoreboardDbContext>(options =>
//{
//    var connectionString = builder.Configuration.GetConnectionString("Default");

//    options.UseSqlServer(connectionString);
//});

var connectionString = builder.Configuration.GetConnectionString("Default") ?? throw new InvalidOperationException("Connection string is not found.");
// 🧠 NOT: DB bağlantı string'i appsettings.json'dan gelir. Yoksa uygulama baştan hata versin diye throw.

builder.Services.AddGameSbData(connectionString);
// 🧠 NOT: DbContext kaydı DataExtensions içinden yapılır (Program.cs temiz kalır).


// 1 . BÖLÜM

// Authentication servisi eklenir;
//builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
//    .AddCookie(options =>
//    {
//        options.Cookie.Name = "GameScoreboard.Cookie";
//        options.LoginPath = "/Auth/Login";
//    });

/*
🧠 NOT:
Bu bölüm COOKIE AUTHENTICATION alternatifi.
Yani "login olunca cookie ile session gibi davran" yaklaşımı.
Ama hoca burada JWT öğretmek istediği için bunu kapatmış.
*/



// -------------------------------------------



// 2 . BÖLÜM

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme) // 🧠 NOT: Varsayılan auth tipi JWT Bearer.
    .AddJwtBearer(options =>
    {
        // birisi token ile istekte bulunduğu zaman, token'ın kontrol edilme kuralları (validation)

        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateIssuer = true, // token'ı üreten olsun
            ValidIssuer = "GameScoreboard", // üreten kim

            ValidateAudience = true, // token'ı kullanan olsun
            ValidAudience = "MVC", // kullanan kim

            ValidateLifetime = true, // zaman nbf ve exp arasında mı?  🧠 NOT: Token süresi dolmuşsa login ister.
            ValidateIssuerSigningKey = true, // jwt'nin son kısmı (signature) kontrol edilsin mi?
            // 🧠 NOT: Signature kontrolü = token ile oynandı mı? Güvenlik burada.

            // yukardaki ifadeler yazılmadığında gelen bütün token'lar kontrol edilmeden kabul edilmiş olur.

            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]))
            // 🧠 NOT: Token'ı üreten secret ile doğrulayan secret aynı olmalı (HS256 mantığı).
        };

        // istek yapıldığında Token'ın nerde bulunacağı söylenmeli.
        // 🧠 NOT: Normalde JWT "Authorization: Bearer ..." header'ında olur.
        // Bu projede token COOKIE'ye yazıldığı için buradan okuyoruz.

        options.Events = new JwtBearerEvents
        {
            // OnMessageReceived : Her istek geldiğinde
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Cookies["access_token"]; // 🧠 NOT: Login olunca AuthController bu cookie'yi set ediyor.

                if (!string.IsNullOrWhiteSpace(accessToken))
                {
                    context.Token = accessToken; // 🧠 NOT: JWT middleware'e "token budur" diyoruz.
                }

                return Task.CompletedTask;
            },

            // LoginPath için;

            OnChallenge = async context =>
            {
                // varsayılan zorlama davranışını engelle
                context.HandleResponse(); // 🧠 NOT: Default 401 davranışını kapatıyoruz.

                context.Response.Redirect("/Auth/Login"); // 🧠 NOT: Token yoksa/hatalıysa Login sayfasına yönlendirme.

                await Task.CompletedTask;
            }

        };


        options.MapInboundClaims = false;
        // 🧠 NOT: JWT içindeki claim isimleri (sub, name) otomatik map'lenmesin diye (daha net kullanım).

    });


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();


// ---------------------------
app.UseAuthentication(); // 🧠 NOT: Token doğrulanır, User.Identity burada oluşur. (Önce auth!)
                         // ---------------------------

app.UseAuthorization();  // 🧠 NOT: [Authorize] kontrolü burada yapılır. (Sonra authz)

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<DbContext>();

    await context.EnsureCreatedAndSeedAsync(); // 🧠 NOT: DB yoksa oluştur + demo user/score bas (ders için).
}

app.Run();