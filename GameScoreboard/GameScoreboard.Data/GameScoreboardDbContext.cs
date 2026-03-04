using GameScoreboard.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//dbcontext: veritabanı ile uygulama arasındaki köprü
namespace GameScoreboard.Data
{
    internal class GameScoreboardDbContext : DbContext//benim veri tabanımın modeli başta yazdığım class
    //internal-->Bu class sadece aynı assembly içinde kullanılabilir. yani GameScoreboard.Data projesi içerisinde kullanılabilir. Ama MVC prjesi bu clası direkt kullanmıyor zaten. DbContext yani abastraction kullanıyor.
    {
        public GameScoreboardDbContext(DbContextOptions<GameScoreboardDbContext> options) : base(options)
        {
            
        }

        public DbSet<UserEntity> Users { get; set; }//users table in db
        public DbSet<HighScoreEntity> HighScores { get; set; }//highscores table in db

    }
}
