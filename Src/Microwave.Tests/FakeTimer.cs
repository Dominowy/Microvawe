namespace Microwave.Tests
{
    public class FakeTimer : ITimer
    {
        private Action _elapsed;

        public void Start(TimeSpan duration, Action elapsed)
        {
            _elapsed = elapsed;
        }

        public void Stop()
        {
            _elapsed = null;
        }

        public void TriggerElapsed()
        {
            _elapsed?.Invoke();
        }
    }
}
