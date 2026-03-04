namespace GameScoreboard.Mvc.Models
{
    public class HighScoreViewModel
    {
        //DB Entity’sini direkt view’a basmıyor (temiz katman).Scoreboard ekranı sadece gerekli alanları alıyor.

        public string Nickname { get; set; }
        public int Score { get; set; }
    }
}
