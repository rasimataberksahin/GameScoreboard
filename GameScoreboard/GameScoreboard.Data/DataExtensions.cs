using GameScoreboard.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GameScoreboard.Data
{
    public static class DataExtensions
    {
        public static IServiceCollection AddGameSbData(this IServiceCollection services, string connectionString)
        {
            /*
              KENDİ NOTUM:
             - Bu bir "Extension Method". Yani IServiceCollection'a kendi metodumuzu ekliyoruz.
             - Amaç: Program.cs / Startup şişmesin.
               Normalde Program.cs'e uzun uzun AddDbContext yazacaktım,
               bunu tek satıra indiriyorum:

               builder.Services.AddGameSbData(connectionString);

             - Bu sayede data katmanının nasıl kurulduğunu tek bir noktada topluyorum.
             */

            //  ÖNEMLİ: AddDbContext<DbContext, GameScoreboardDbContext>
            // Bu şu demek:
            // - Uygulamada (MVC projesinde) controller/service "DbContext" isterse,
            //   DI container ona "GameScoreboardDbContext" instance'ı verecek.
            //
            // Neden böyle yapıyoruz?
            // - MVC tarafının GameScoreboardDbContext sınıfını bilmesine gerek kalmasın.
            // - Yarın DbContext adı değişse bile MVC tarafında kırılma az olsun.
            // - Controller'larda "DbContext" ile daha genel kullanım sağlar.

            services.AddDbContext<DbContext, GameScoreboardDbContext>(options =>
            {
                //  KENDİ NOTUM:
                // Burada EF Core'a hangi veritabanını kullanacağını söylüyoruz.
                // UseSqlServer → provider seçimi (SQL Server).
                // connectionString → hangi DB'ye bağlanacak bilgisi.
                //
                // connectionString genelde MVC projesinin appsettings.json'undan gelir.

                options.UseSqlServer(connectionString);
            });

            //  KENDİ NOTUM:
            // DI registration yaptıktan sonra IServiceCollection geri döndürmek standarttır.
            // Böylece fluent şekilde zincirleme yapabilirim.
            return services;
        }

        public static async Task EnsureCreatedAndSeedAsync(this DbContext context)
        {
            /*
              KENDİ NOTUM:
             Seed = "ilk açılışta deneme verisi basma" demek.
             Derste hız kazandırır: DB / migration ile uğraşmadan hazır kullanıcılar gelir.
             
             Buradaki mantık:
             - EnsureCreatedAsync() → DB yoksa oluşturur ve true döner.
             - DB zaten varsa false döner ve seed bir daha çalışmaz.
             
              Gerçek projede genelde migration kullanılır.
             Ama ders için EnsureCreated pratik ve hızlı.
             */

            if (await context.Database.EnsureCreatedAsync())
            {
                //  DB yeni oluşturulduysa seed basacağız (sadece ilk çalışmada)

                // KENDİ NOTUM:
                // 3 tane demo kullanıcı oluşturuyorum ki direkt login test edebileyim.
                // Şifreler aynı (1234) çünkü ders. Prod'da asla böyle yapılmaz (hash/salt şart).
                var user1 = new UserEntity
                {
                    Nickname = "user1",
                    Password = "1234"
                };

                var user2 = new UserEntity
                {
                    Nickname = "user2",
                    Password = "1234"
                };

                var user3 = new UserEntity
                {
                    Nickname = "user3",
                    Password = "1234"
                };

                //  KENDİ NOTUM:
                // context.Set<UserEntity>() → DbSet'e ulaşmanın "genel" yolu.
                // (DbContext tipinden inject ettiğimiz için Users property’si yokmuş gibi davranıyoruz.)
                // AddRange → tek tek Add yerine toplu ekleme.
                context.Set<UserEntity>().AddRange(user1, user2, user3);

                //  KENDİ NOTUM:
                // SaveChangesAsync → veriyi gerçekten DB’ye yazar.
                // Burayı yapmazsam user'ların Id'si oluşmaz.
                await context.SaveChangesAsync();

                //  KENDİ NOTUM:
                // Şimdi bir skor ekleyeceğim ama dikkat:
                // HighScoreEntity'nin UserId'sine user1.Id veriyorum.
                // Bu Id ancak SaveChanges'tan sonra doluyor (Identity).
                var score1 = new HighScoreEntity
                {
                    UserId = user1.Id,
                    Score = 100
                };

                context.Set<HighScoreEntity>().AddRange(score1);

                //  KENDİ NOTUM:
                // Skoru da DB'ye yazıyorum.
                // Böylece uygulama ilk açıldığında scoreboard boş gelmez, 100 puan görünür.
                await context.SaveChangesAsync();
            }
        }
    }
}