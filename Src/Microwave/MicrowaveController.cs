namespace Microwave
{
    public class MicrowaveController
    {
        private readonly IMicrowaveOvenHW _hardware;
        private readonly ITimer _timer;
        private TimeSpan _remainingTime;
        private bool _heating;

        public bool LightOn { get; private set; }

        public MicrowaveController(IMicrowaveOvenHW hardware, ITimer timer)
        {
            _hardware = hardware;
            _timer = timer;

            LightOn = hardware.DoorOpen;

            _hardware.DoorOpenChanged += OnDoorChanged;
            _hardware.StartButtonPressed += OnStartPressed;
        }

        private void OnDoorChanged(bool open)
        {
            LightOn = open;
            if (open && _heating)
            {
                StopHeating();
            }
        }

        private void OnStartPressed(object sender, EventArgs e)
        {
            if (_hardware.DoorOpen)
                return;

            if (_heating)
            {
                _remainingTime = _remainingTime.Add(TimeSpan.FromMinutes(1));
            }
            else
            {
                StartHeating(TimeSpan.FromMinutes(1));
            }
        }

        private void StartHeating(TimeSpan duration)
        {
            _remainingTime = duration;
            _heating = true;
            _hardware.TurnOnHeater();
            _timer.Start(_remainingTime, StopHeating);
        }

        private void StopHeating()
        {
            _timer.Stop();
            _hardware.TurnOffHeater();
            _heating = false;
            _remainingTime = TimeSpan.Zero;
        }
    }
}
