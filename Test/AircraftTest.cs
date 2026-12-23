using FlightSimulatorGUI;

namespace Test
{
    [TestClass]
    public class AircraftTest
    {
        // Проверка конструктора по умолчанию
        [TestMethod]
        public void TestAircraftConstructorDefault()
        {
            Aircraft aircraft = new Aircraft();

            Assert.AreEqual(36.0, aircraft.Speed);
            Assert.AreEqual(1000.0, aircraft.Altitude);
            Assert.AreEqual(60, aircraft.Thrust);
            Assert.AreEqual(0.0, aircraft.Pitch);
            Assert.AreEqual(0.0, aircraft.Roll);
            Assert.AreEqual(0.0, aircraft.Course);
            Assert.AreEqual(0, aircraft.Time);
        }

        // Проверка конструктора с параметрами
        [TestMethod]
        public void TestAircraftConstructor()
        {
            Aircraft aircraft = new Aircraft(40, 1500, 70, 5, 10, 90, 20);

            Assert.AreEqual(40.0, aircraft.Speed);
            Assert.AreEqual(1500.0, aircraft.Altitude);
            Assert.AreEqual(70, aircraft.Thrust);
            Assert.AreEqual(5.0, aircraft.Pitch);
            Assert.AreEqual(10.0, aircraft.Roll);
            Assert.AreEqual(90.0, aircraft.Course);
            Assert.AreEqual(20, aircraft.Time);
        }

        // Проверка свойства Speed
        [TestMethod]
        public void TestSpeed()
        {
            Aircraft aircraft = new Aircraft();

            aircraft.ChangeThrust(10);
            aircraft.Update();

            Assert.AreEqual(36.6, aircraft.Speed, 0.01);
        }

        // Проверка свойства Altitude
        [TestMethod]
        public void TestAltitude()
        {
            Aircraft aircraft = new Aircraft();

            aircraft.ChangePitch(2);
            aircraft.Update();

            Assert.AreEqual(1001.26, aircraft.Altitude, 0.01);
        }

        // Проверка свойства Thrust
        [TestMethod]
        public void TestThrust()
        {
            Aircraft aircraft = new Aircraft();

            aircraft.ChangeThrust(10);

            Assert.AreEqual(70, aircraft.Thrust);
        }

        // Проверка свойства Pitch
        [TestMethod]
        public void TestPitch()
        {
            Aircraft aircraft = new Aircraft();

            aircraft.ChangePitch(2);

            Assert.AreEqual(2.0, aircraft.Pitch);
        }

        // Проверка свойства Roll
        [TestMethod]
        public void TestRoll()
        {
            Aircraft aircraft = new Aircraft();

            aircraft.ChangeRoll(5);

            Assert.AreEqual(5.0, aircraft.Roll);
        }

        // Проверка свойства Course
        [TestMethod]
        public void TestCourse()
        {
            Aircraft aircraft = new Aircraft();

            aircraft.ChangeRoll(-5);
            aircraft.Update();

            Assert.AreEqual(358.63, aircraft.Course, 0.01);
        }

        // Проверка свойства Time
        [TestMethod]
        public void TestTime()
        {
            Aircraft aircraft = new Aircraft();

            aircraft.Update();

            Assert.AreEqual(1, aircraft.Time);
        }

        // Проверка свойства VerticalSpeed
        [TestMethod]
        public void TestVerticalSpeed()
        {
            Aircraft aircraft = new Aircraft();

            aircraft.ChangePitch(10);
            Assert.AreEqual(6.25, aircraft.VerticalSpeed, 0.01);

            aircraft.ChangePitch(-20);
            Assert.AreEqual(-6.25, aircraft.VerticalSpeed, 0.01);
        }

        // Проверка свойства IsFlightOver
        [TestMethod]
        public void TestIsFlightOver()
        {
            Aircraft aircraft = new Aircraft();
            Assert.IsFalse(aircraft.IsFlightOver);

            Aircraft aircraft2 = new Aircraft(36, 0, 60, 0, 0, 0, 0);
            Assert.IsTrue(aircraft2.IsFlightOver);

            Aircraft aircraft3 = new Aircraft(19, 1000, 60, 0, 0, 0, 0);
            Assert.IsTrue(aircraft3.IsFlightOver);
        }

        // Проверка метода ChangeThrust
        [TestMethod]
        public void TestChangeThrust()
        {
            Aircraft aircraft = new Aircraft();

            aircraft.ChangeThrust(50);
            Assert.AreEqual(100, aircraft.Thrust);

            aircraft.ChangeThrust(-110);
            Assert.AreEqual(0, aircraft.Thrust);
        }

        // Проверка метода ChangePitch
        [TestMethod]
        public void TestChangePitch()
        {
            Aircraft aircraft = new Aircraft();

            aircraft.ChangePitch(20);
            Assert.AreEqual(10.0, aircraft.Pitch);

            aircraft.ChangePitch(-30);
            Assert.AreEqual(-10.0, aircraft.Pitch);
        }

        // Проверка метода ChangeRoll
        [TestMethod]
        public void TestChangeRoll()
        {
            Aircraft aircraft = new Aircraft();

            aircraft.ChangeRoll(40);
            Assert.AreEqual(30.0, aircraft.Roll);

            aircraft.ChangeRoll(-70);
            Assert.AreEqual(-30.0, aircraft.Roll);
        }

        // Проверка метода Update
        [TestMethod]
        public void TestUpdate()
        {
            Aircraft aircraft = new Aircraft(36, 1000, 60, 2, 5, 0, 0);

            aircraft.Update();

            Assert.AreEqual(36.0, aircraft.Speed);
            Assert.AreEqual(1001.26, aircraft.Altitude, 0.01);
            Assert.AreEqual(1.37, aircraft.Course, 0.01);
            Assert.AreEqual(1, aircraft.Time);
        }
    }
}