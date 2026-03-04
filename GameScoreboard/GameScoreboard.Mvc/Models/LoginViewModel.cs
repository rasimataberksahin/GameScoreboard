using System.ComponentModel.DataAnnotations;

namespace GameScoreboard.Mvc.Models
{
    //neden viewmodel?
    //View saadece form alanlarını taşır. entity şişkin/db odaklı olabilir. validation attribute'larıyla ModelState.IsValid çalışır.
    public class LoginViewModel
    {
        [Required, MinLength(4), MaxLength(50)]
        public string Nickname { get; set; } = null!;

        [Required, MinLength(4), DataType(DataType.Password)]
        public string Password { get; set; } = null!;
    }
}
