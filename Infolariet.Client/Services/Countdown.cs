namespace Infolariet.Client.Services
{
    // Tæller ned ét sekund ad gangen. Bruges af spørgsmålets timer og af "Tiden er gået"-skærmen.
    // TimeProvider kommer fra DI (TimeProvider.System i appen), så tests kan spole tiden frem
    // i stedet for at vente rigtige sekunder.
    public sealed class Countdown : IDisposable
    {
        private readonly TimeProvider time;
        private ITimer? timer;

        public int SecondsLeft { get; private set; }

        public Countdown(TimeProvider time)
        {
            this.time = time;
        }

        // Starter forfra fra "seconds". onTick kaldes hvert sekund, onFinished når den når 0.
        // Stop() eller et nyt Start() afbryder den gamle nedtælling, så den ikke tæller videre.
        public void Start(int seconds, Action onTick, Action onFinished)
        {
            Stop();
            SecondsLeft = seconds;

            ITimer? thisTimer = null;
            thisTimer = timer = time.CreateTimer(_ =>
            {
                if (timer != thisTimer || SecondsLeft <= 0) return; // stoppet eller startet forfra

                SecondsLeft--;
                if (SecondsLeft > 0)
                {
                    onTick();
                    return;
                }

                Stop();
                onFinished();
            }, null, TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1));
        }

        public void Stop()
        {
            timer?.Dispose();
            timer = null;
        }

        public void Dispose() => Stop();
    }
}
