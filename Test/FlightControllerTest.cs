using FlightSimulatorGUI;

namespace Test
{
    [TestClass]
    public class FlightControllerTest
    {
        // Проверка конструктора
        [TestMethod]
        public void TestControllerConstructor()
        {
            Aircraft aircraft = new Aircraft();
            FlightController controller = new FlightController(aircraft);

            controller.Execute(FlightCommand.IncreaseThrust);

            Assert.AreEqual(70, aircraft.Thrust);
        }

        // Проверка метода Execute
        [TestMethod]
        public void TestExecute()
        {
            Aircraft aircraft = new Aircraft();
            FlightController controller = new FlightController(aircraft);

            controller.Execute(FlightCommand.IncreaseThrust);
            Assert.AreEqual(70, aircraft.Thrust);

            controller.Execute(FlightCommand.DecreaseThrust);
            Assert.AreEqual(60, aircraft.Thrust);

            controller.Execute(FlightCommand.PitchUp);
            Assert.AreEqual(2.0, aircraft.Pitch);

            controller.Execute(FlightCommand.PitchDown);
            Assert.AreEqual(0.0, aircraft.Pitch);

            controller.Execute(FlightCommand.RollLeft);
            Assert.AreEqual(-5.0, aircraft.Roll);

            controller.Execute(FlightCommand.RollRight);
            Assert.AreEqual(0.0, aircraft.Roll);

            controller.Execute(FlightCommand.Wait);
            Assert.AreEqual(7, aircraft.Time);
        }
    }
}