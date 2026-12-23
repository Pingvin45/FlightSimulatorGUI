using System.IO;
using System.Text.Json;
using FlightSimulatorGUI;

namespace Test
{
    [TestClass]
    public class FlightStorageTest
    {
        // Проверка метода Save
        [TestMethod]
        public void TestSave()
        {
            string path = Path.GetTempFileName();

            try
            {
                Aircraft aircraft = new Aircraft(40, 1500, 70, 5, 10, 90, 20);

                FlightStorage.Save(aircraft, path);

                string json = File.ReadAllText(path);

                using JsonDocument document = JsonDocument.Parse(json);
                JsonElement root = document.RootElement;

                Assert.AreEqual(40.0, root.GetProperty("Speed").GetDouble());
                Assert.AreEqual(1500.0, root.GetProperty("Altitude").GetDouble());
                Assert.AreEqual(70, root.GetProperty("Thrust").GetInt32());
                Assert.AreEqual(5.0, root.GetProperty("Pitch").GetDouble());
                Assert.AreEqual(10.0, root.GetProperty("Roll").GetDouble());
                Assert.AreEqual(90.0, root.GetProperty("Course").GetDouble());
                Assert.AreEqual(20, root.GetProperty("Time").GetInt32());
            }
            finally
            {
                File.Delete(path);
            }
        }

        // Проверка метода Load
        [TestMethod]
        public void TestLoad()
        {
            string path = Path.GetTempFileName();

            try
            {
                string json = "{\"Speed\":40,\"Altitude\":1500," +
                    "\"Thrust\":70,\"Pitch\":5,\"Roll\":10," +
                    "\"Course\":90,\"Time\":20}";

                File.WriteAllText(path, json);

                Aircraft aircraft = FlightStorage.Load(path);

                Assert.AreEqual(40.0, aircraft.Speed);
                Assert.AreEqual(1500.0, aircraft.Altitude);
                Assert.AreEqual(70, aircraft.Thrust);
                Assert.AreEqual(5.0, aircraft.Pitch);
                Assert.AreEqual(10.0, aircraft.Roll);
                Assert.AreEqual(90.0, aircraft.Course);
                Assert.AreEqual(20, aircraft.Time);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}