using System;

namespace FlightSimulatorGUI
{
    /// <summary>
    /// Содержит команды управления самолетом.
    /// </summary>
    public enum FlightCommand
    {
        /// <summary>
        /// Увеличение тяги двигателя.
        /// </summary>
        IncreaseThrust = 1,

        /// <summary>
        /// Уменьшение тяги двигателя.
        /// </summary>
        DecreaseThrust = 2,

        /// <summary>
        /// Увеличение угла тангажа.
        /// </summary>
        PitchUp = 3,

        /// <summary>
        /// Уменьшение угла тангажа.
        /// </summary>
        PitchDown = 4,

        /// <summary>
        /// Изменение угла крена влево.
        /// </summary>
        RollLeft = 5,

        /// <summary>
        /// Изменение угла крена вправо.
        /// </summary>
        RollRight = 6,

        /// <summary>
        /// Продолжение полета без изменения управления.
        /// </summary>
        Wait = 7
    }

    /// <summary>
    /// Обеспечивает выполнение команд управления самолетом и обновление его состояния.
    /// </summary>
    public class FlightController
    {
        // Величины изменения управляющих параметров
        private const int ThrustStep = 10; // Изменение тяги, процентные пункты
        private const double PitchStep = 2; // Изменение тангажа, градусы
        private const double RollStep = 5; // Изменение крена, градусы

        // Ссылка на управляемый объект самолета
        private readonly IAircraft aircraft;

        /// <summary>
        /// Создает объект управления самолетом.
        /// </summary>
        /// <param name="aircraft">Управляемый объект самолета.</param>
        /// <exception cref="ArgumentNullException">
        /// Передана пустая ссылка на объект самолета.
        /// </exception>
        public FlightController(IAircraft aircraft)
        {
            if (aircraft == null)
            {
                throw new ArgumentNullException(nameof(aircraft));
            }

            this.aircraft = aircraft;
        }

        /// <summary>
        /// Выполняет заданную команду управления самолетом и расчет его нового состояния.
        /// </summary>
        /// <param name="command">Команда управления самолетом.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Передана недопустимая команда управления.
        /// </exception>
        /// <exception cref="InvalidOperationException">
        /// Моделирование полета завершено.
        /// </exception>
        public void Execute(FlightCommand command)
        {
            switch (command)
            {
                case FlightCommand.IncreaseThrust:
                    aircraft.ChangeThrust(ThrustStep);
                    break;

                case FlightCommand.DecreaseThrust:
                    aircraft.ChangeThrust(-ThrustStep);
                    break;

                case FlightCommand.PitchUp:
                    aircraft.ChangePitch(PitchStep);
                    break;

                case FlightCommand.PitchDown:
                    aircraft.ChangePitch(-PitchStep);
                    break;

                case FlightCommand.RollLeft:
                    aircraft.ChangeRoll(-RollStep);
                    break;

                case FlightCommand.RollRight:
                    aircraft.ChangeRoll(RollStep);
                    break;

                case FlightCommand.Wait:
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(command), "Недопустимая команда управления");
            }

            // Расчет нового состояния самолета
            aircraft.Update();
        }
    }
}