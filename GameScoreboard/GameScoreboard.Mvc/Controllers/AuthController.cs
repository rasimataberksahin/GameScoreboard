using GameScoreboard.Data.Entities;
using GameScoreboard.Mvc.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace GameScoreboard.Mvc.Controllers
{
    public class AuthController : Controller
    {
        private readonly DbContext _dbContext;
        private readonly IConfiguration _config;

        public AuthController(DbContext dbContext, IConfiguration config)
        {
            _dbContext = dbContext;//  NOT: DI ile DbContext alıyoruz. Data katmanında GameScoreboardDbContext kayıtlı olduğu için aslında o geliyor.

            
            _config = config;//  NOT: appsettings.json içindeki ayarlara erişmek için (özellikle Jwt:Secret).
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(); //  NOT: Login sayfasını render eder.
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromForm] LoginViewModel loginViewModel)
        {
            if (!ModelState.IsValid)//  NOT: ModelState = ViewModel üzerindeki validation attribute'larının kontrolü.Required, MinLength vs.
            {
                return View();
            }
           
            var dbSet = _dbContext.Set<UserEntity>();//  NOT: DbContext üzerinden UserEntity tablosuna erişiyoruz

            // NOT: Kullanıcı adı ve şifre ile kullanıcıyı veritabanında arıyoruz.
            var user = dbSet.FirstOrDefault(u => u.Nickname == loginViewModel.Nickname && u.Password == loginViewModel.Password);

            if (user is null)//eğer öyle bir kullanıcı yoksa
            {
                ViewBag.Error = "Invalid Credentials!";
                return View();
            }

            // login olmak için gereken işlemleri yapabiliriz.

            // 1. Bölüm 
            // -----------------------------------------------------------------------

            //var claims = new List<Claim>
            //{
            //    new Claim(ClaimTypes.Name, user.Nickname),
            //    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
            //};


            //var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            //var principal = new ClaimsPrincipal(identity);

            //var authProperties = new AuthenticationProperties
            //{
            //    IsPersistent = true
            //};

            //await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);


            // 2. Bölüm 
            // -----------------------------------------------------------------------

            // login olma isteği atan kişi için token oluşturma

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Name , user.Nickname),
                //  NOT: Token içinde kullanıcı adı bilgisini saklıyoruz.

                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString())
                //  NOT: "sub" (subject) claim'i kullanıcıyı temsil eder.
                // Daha sonra controller'larda User.FindFirstValue("sub") ile userId alınabilir.
            };

            //  NOT: Token imzalanırken kullanılacak secret key.
            // Bu secret Program.cs tarafındaki token doğrulama ile aynı olmalıdır.
            var symmetricKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Secret"]));

            // oluşturulacak token'ın ayarları
            var tokenoptions = new JwtSecurityToken(
                issuer: "GameScoreboard",
                // NOT: Token'ı hangi sistemin ürettiğini belirtir.

                audience: "MVC",
                // NOT: Token'ın hangi uygulama için üretildiğini belirtir.

                claims: claims,
                // NOT: Token içine koyulan kullanıcı bilgileri.

                expires: DateTime.Now.AddMinutes(5),
                // NOT: Token'ın geçerlilik süresi. Süre dolunca tekrar login gerekir.

                signingCredentials: new SigningCredentials(symmetricKey, SecurityAlgorithms.HmacSha256)
                // NOT: Token'ın imzalanması. Bu sayede token değiştirilemez (signature kontrolü).
                );

            // token oluştur!
            var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenoptions);
            // NOT: JwtSecurityToken nesnesini string token formatına çevirir.

            // oluşturulan bu token Cookie içerisine eklensin.

            Response.Cookies.Append("access_token", tokenString, new CookieOptions
            {
                HttpOnly = true, // js ile erişilemesi
                // NOT: JavaScript token'ı okuyamaz → XSS saldırılarına karşı koruma.

                Secure = true, // https ile kullanılabilsin
                // NOT: Token sadece HTTPS bağlantısında gönderilir.

                SameSite = SameSiteMode.Strict // sadece bu sitede(uygulamada) kullanılabilsin. 
                // NOT: CSRF riskini azaltır. Başka siteler bu cookie'yi kullanamaz.
            });

            // NOT: Login başarılı → kullanıcı ana sayfaya yönlendirilir.
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            //await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            //return RedirectToAction("Index", "Home");

            //  NOT: JWT stateless(Yani sunucu (server) kullanıcı hakkında oturum bilgisi saklamaz.) olduğu için server tarafında session yok.
            // Logout için cookie içindeki token'ı silmek yeterlidir.
            Response.Cookies.Delete("access_token");

            return RedirectToAction("Login", "Auth");
        }

    }
}