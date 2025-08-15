namespace Microwave
{
    public class Timer : ITimer
    {
        private System.Timers.Timer _timer;
        private Action _elapsed;

        public void Start(TimeSpan duration, Action elapsed)
        {
            _elapsed = elapsed;
            _timer = new System.Timers.Timer(duration.TotalMilliseconds);
            _timer.Elapsed += (s, e) => _elapsed.Invoke();
            _timer.AutoReset = false;
            _timer.Start();
        }

        public void Stop()
        {
            _timer?.Stop();
            _timer = null;
        }
    }
}
