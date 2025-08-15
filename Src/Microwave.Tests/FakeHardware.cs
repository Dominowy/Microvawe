using Microwave;

namespace Microwave.Tests
{
    public class FakeHardware : IMicrowaveOvenHW
    {
        public bool DoorOpen { get; private set; }
        public bool HeaterOn { get; private set; }
        public event Action<bool> DoorOpenChanged;
        public event EventHandler StartButtonPressed;

        public void OpenDoor()
        {
            DoorOpen = true;
            DoorOpenChanged?.Invoke(DoorOpen);
        }

        public void CloseDoor()
        {
            DoorOpen = false;
            DoorOpenChanged?.Invoke(DoorOpen);
        }

        public void PressStart() => StartButtonPressed?.Invoke(this, EventArgs.Empty);

        public void TurnOnHeater() => HeaterOn = true;
        public void TurnOffHeater() => HeaterOn = false;
    }
}
