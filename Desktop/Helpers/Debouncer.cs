namespace Desktop.Helpers
{
    public class Debouncer(int ms)
    {
        private CancellationTokenSource cts = new();

        public void Bounce(Action action)
        {
            cts.Cancel();
            cts.Dispose();
            cts = new();

            _ = Task.Run(async () =>
            {
                await Task.Delay(ms, cts.Token);
                action();
            }, cts.Token);
        }
    }
}
