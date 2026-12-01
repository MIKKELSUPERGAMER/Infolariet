namespace Infolariet.Client.Services
{
    public class ScoreService //bruger denne service til at opbevare score, gennem sider, den bliver også dependency injected ind i App.Razor, så det sikrer at den bliver "båret" gennem alle sider
    {
        public int Score { get; set; } = 0;
    }
}
