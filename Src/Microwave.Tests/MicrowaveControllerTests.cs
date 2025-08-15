namespace Microwave.Tests
{
    public class MicrowaveControllerTests
    {
        private FakeHardware _hw;
        private FakeTimer _timer;
        private MicrowaveController _ctrl;

        [SetUp]
        public void Setup()
        {
            _hw = new FakeHardware();
            _timer = new FakeTimer();
            _ctrl = new MicrowaveController(_hw, _timer);
        }

        [Test]
        public void LightTurnsOnWhenDoorOpens()
        {
            _hw.OpenDoor();
            Assert.IsTrue(_ctrl.LightOn);
        }

        [Test]
        public void LightTurnsOffWhenDoorCloses()
        {
            _hw.OpenDoor();
            _hw.CloseDoor();
            Assert.IsFalse(_ctrl.LightOn);
        }

        [Test]
        public void HeaterStopsWhenDoorOpens()
        {
            _hw.CloseDoor();
            _hw.PressStart();
            _hw.OpenDoor();
            Assert.IsFalse(_hw.HeaterOn);
        }

        [Test]
        public void PressStartWithDoorOpenDoesNothing()
        {
            _hw.OpenDoor();
            _hw.PressStart();
            Assert.IsFalse(_hw.HeaterOn);
        }

        [Test]
        public void PressStartWithDoorClosedHeatsOneMinute()
        {
            _hw.CloseDoor();
            _hw.PressStart();
            Assert.IsTrue(_hw.HeaterOn);
        }

        [Test]
        public void PressStartWhileHeatingAddsOneMinute()
        {
            _hw.CloseDoor();
            _hw.PressStart();
            _hw.PressStart();
            Assert.IsTrue(_hw.HeaterOn);
        }
    }
}
