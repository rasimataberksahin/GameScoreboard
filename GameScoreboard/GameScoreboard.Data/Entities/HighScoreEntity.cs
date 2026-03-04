using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameScoreboard.Data.Entities
{
    public class HighScoreEntity : BaseEntity
    {
        public int Score { get; set; }

        public long UserId { get; set; }//foreign key

        [ForeignKey(nameof(UserId))]
        public UserEntity User { get; set; } = null!;// Navigation Property(include ile user bilgisine erişebilmek için) .Include(s => s.User)

    }
}
