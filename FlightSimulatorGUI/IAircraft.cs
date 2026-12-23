namespace FlightSimulatorGUI
{
    /// <summary>
    /// Интерфейс для получения характеристик самолета
    /// и управления его состоянием.
    /// </summary>
    public interface IAircraft
    {
        /// <summary>
        /// Скорость самолета, м/с.
        /// </summary>
        double Speed { get; }

        /// <summary>
        /// Высота самолета, м.
        /// </summary>
        double Altitude { get; }

        /// <summary>
        /// Тяга двигателя, %.
        /// </summary>
        int Thrust { get; }

        /// <summary>
        /// Угол тангажа самолета, градусы.
        /// </summary>
        double Pitch { get; }

        /// <summary>
        /// Угол крена самолета, градусы.
        /// </summary>
        double Roll { get; }

        /// <summary>
        /// Курс самолета, градусы.
        /// </summary>
        double Course { get; }

        /// <summary>
        /// Вертикальная скорость самолета, м/с.
        /// </summary>
        double VerticalSpeed { get; }

        /// <summary>
        /// Время полета, с.
        /// </summary>
        int Time { get; }

        /// <summary>
        /// Признак завершения моделирования полета.
        /// </summary>
        bool IsFlightOver { get; }

        /// <summary>
        /// Изменяет тягу двигателя.
        /// </summary>
        /// <param name="value">
        /// Величина изменения тяги в процентах.
        /// </param>
        void ChangeThrust(int value);

        /// <summary>
        /// Изменяет угол тангажа самолета.
        /// </summary>
        /// <param name="value">
        /// Величина изменения тангажа в градусах.
        /// </param>
        void ChangePitch(double value);

        /// <summary>
        /// Изменяет угол крена самолета.
        /// </summary>
        /// <param name="value">
        /// Величина изменения крена в градусах.
        /// </param>
        void ChangeRoll(double value);

        /// <summary>
        /// Выполняет расчет нового состояния самолета
        /// за один шаг моделирования.
        /// </summary>
        void Update();
    }
}