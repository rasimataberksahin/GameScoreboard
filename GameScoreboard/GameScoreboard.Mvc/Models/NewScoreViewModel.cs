using System.ComponentModel.DataAnnotations;

namespace GameScoreboard.Mvc.Models
{
    //neden sadece scorer var?
    //Kullanıcının kim olduğunu zaten token'dan buluyor.
    public class NewScoreViewModel
    {
        [Required, Range(0, int.MaxValue)]
        public int Score { get; set; }
    }
}
