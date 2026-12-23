using System;
using System.IO;
using System.Text.Json;

namespace FlightSimulatorGUI
{
    /// <summary>
    /// Обеспечивает сохранение и восстановление состояния самолета с использованием формата JSON.
    /// </summary>
    public static class FlightStorage
    {
        /// <summary>
        /// Сохраняет текущие характеристики самолета в файл формата JSON.
        /// </summary>
        /// <param name="aircraft">
        /// Объект самолета, состояние которого необходимо сохранить.
        /// </param>
        /// <param name="path">Путь к файлу сохранения.</param>
        /// <exception cref="ArgumentNullException">
        /// Передана пустая ссылка на объект самолета или отсутствует путь к файлу.
        /// </exception>
        /// <exception cref="IOException">
        /// Возникла ошибка при записи данных в файл.
        /// </exception>
        /// <exception cref="UnauthorizedAccessException">
        /// Отсутствует доступ к файлу сохранения.
        /// </exception>
        public static void Save(IAircraft aircraft, string path)
        {
            if (aircraft == null)
            {
                throw new ArgumentNullException(nameof(aircraft));
            }

            // Данные для сохранения
            var data = new
            {
                aircraft.Speed,
                aircraft.Altitude,
                aircraft.Thrust,
                aircraft.Pitch,
                aircraft.Roll,
                aircraft.Course,
                aircraft.Time
            };

            // Настройки сериализации
            JsonSerializerOptions options = new JsonSerializerOptions();
            options.WriteIndented = true;

            // Сериализация данных
            string json = JsonSerializer.Serialize(data, options);

            // Запись данных в файл
            File.WriteAllText(path, json);
        }

        /// <summary>
        /// Восстанавливает состояние самолета из файла формата JSON.
        /// </summary>
        /// <param name="path">Путь к файлу сохранения.</param>
        /// <returns>
        /// Объект самолета с восстановленными характеристиками полета.
        /// </returns>
        /// <exception cref="IOException">
        /// Возникла ошибка при чтении файла.
        /// </exception>
        /// <exception cref="UnauthorizedAccessException">
        /// Отсутствует доступ к файлу сохранения.
        /// </exception>
        /// <exception cref="JsonException">
        /// Нарушен формат данных JSON.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Сохраненные характеристики самолета имеют недопустимые значения.
        /// </exception>
        public static Aircraft Load(string path)
        {
            // Чтение данных из файла
            string json = File.ReadAllText(path);

            // Получение данных из JSON
            using JsonDocument document = JsonDocument.Parse(json);
            JsonElement root = document.RootElement;

            // Восстановление характеристик самолета
            double speed = root.GetProperty("Speed").GetDouble();
            double altitude = root.GetProperty("Altitude").GetDouble();
            int thrust = root.GetProperty("Thrust").GetInt32();
            double pitch = root.GetProperty("Pitch").GetDouble();
            double roll = root.GetProperty("Roll").GetDouble();
            double course = root.GetProperty("Course").GetDouble();
            int time = root.GetProperty("Time").GetInt32();

            // Создание самолета из сохраненных данных
            return new Aircraft(speed, altitude, thrust, pitch, roll, course, time);
        }
    }
}