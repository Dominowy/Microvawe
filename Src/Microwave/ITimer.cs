using System;

namespace Microwave
{
    public interface ITimer
    {
        void Start(TimeSpan duration, Action elapsed);
        void Stop();
    }
}
