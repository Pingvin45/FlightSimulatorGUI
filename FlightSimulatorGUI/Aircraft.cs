using System;

namespace FlightSimulatorGUI
{
    /// <summary>
    /// Представляет упрощенную динамическую модель самолета.
    /// Обеспечивает хранение и расчет характеристик полета.
    /// </summary>
    public class Aircraft : IAircraft
    {
        // Ограничения параметров самолета
        private const int MaxThrust = 100; // Максимальная тяга двигателя, %
        private const double MaxPitch = 10; // Максимальный угол тангажа самолета, градусы
        private const double MaxRoll = 30; // Максимальный угол крена самолета, градусы
        private const double MinSpeed = 20; // Минимальная скорость самолета, м/с

        // Константы для расчета параметров полета
        private const double MaxSpeed = 60; // Целевая скорость при тяге 100%, м/с
        private const double Gravity = 9.81; // Ускорение свободного падения, м/с^2
        private const double TimeConstant = 10; // Постоянная времени разгона и замедления, с
        private const int TimeStep = 1; // Продолжительность одного шага моделирования, с

        // Закрытые поля класса
        private double speed; // Скорость, м/с
        private double altitude; // Высота, м
        private int thrust; // Тяга двигателя, %
        private double pitch; // Тангаж, градусы
        private double roll; // Крен, градусы
        private double course; // Курс, градусы
        private int time; // Время полета, с

        /// <summary>
        /// Создает самолет с начальными параметрами полета.
        /// </summary>
        public Aircraft() : this(36, 1000, 60, 0, 0, 0, 0)
        {
        }

        /// <summary>
        /// Создает самолет с заданными параметрами полета.
        /// </summary>
        /// <param name="speed">Скорость самолета, м/с.</param>
        /// <param name="altitude">Высота полета, м.</param>
        /// <param name="thrust">Тяга двигателя, %.</param>
        /// <param name="pitch">Угол тангажа, градусы.</param>
        /// <param name="roll">Угол крена, градусы.</param>
        /// <param name="course">Курс самолета, градусы.</param>
        /// <param name="time">Время полета, с.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Один или несколько параметров имеют недопустимые значения.
        /// </exception>
        public Aircraft(double speed, double altitude, int thrust,
            double pitch, double roll, double course, int time)
        {
            Speed = speed;
            Altitude = altitude;
            Thrust = thrust;
            Pitch = pitch;
            Roll = roll;
            Course = course;
            Time = time;
        }

        // Свойства

        /// <inheritdoc/>
        public double Speed
        {
            get
            {
                return speed;
            }
            private set
            {
                if (double.IsNaN(value) || double.IsInfinity(value) || value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Недопустимое значение скорости");
                }

                speed = value;
            }
        }

        /// <inheritdoc/>
        public double Altitude
        {
            get
            {
                return altitude;
            }
            private set
            {
                if (double.IsNaN(value) || double.IsInfinity(value) || value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Недопустимое значение высоты");
                }

                altitude = value;
            }
        }

        /// <inheritdoc/>
        public int Thrust
        {
            get
            {
                return thrust;
            }
            private set
            {
                if (value < 0 || value > MaxThrust)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Недопустимое значение тяги двигателя");
                }

                thrust = value;
            }
        }

        /// <inheritdoc/>
        public double Pitch
        {
            get
            {
                return pitch;
            }
            private set
            {
                if (double.IsNaN(value) || double.IsInfinity(value) || value < -MaxPitch || value > MaxPitch)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Недопустимое значение тангажа");
                }

                pitch = value;
            }
        }

        /// <inheritdoc/>
        public double Roll
        {
            get
            {
                return roll;
            }
            private set
            {
                if (double.IsNaN(value) || double.IsInfinity(value) || value < -MaxRoll || value > MaxRoll)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Недопустимое значение крена");
                }

                roll = value;
            }
        }

        /// <inheritdoc/>
        public double Course
        {
            get
            {
                return course;
            }
            private set
            {
                if (double.IsNaN(value) || double.IsInfinity(value) || value < 0 || value >= 360)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Недопустимое значение курса");
                }

                course = value;
            }
        }

        /// <inheritdoc/>
        public int Time
        {
            get
            {
                return time;
            }
            private set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Время полета не может быть отрицательным");
                }

                time = value;
            }
        }

        /// <inheritdoc/>
        /// <remarks>
        /// Рассчитывается на основе скорости и угла тангажа.
        /// Положительное значение соответствует набору высоты, отрицательное — снижению.
        /// </remarks>
        public double VerticalSpeed
        {
            get
            {
                return Speed * Math.Sin(Pitch * Math.PI / 180);
            }
        }

        /// <inheritdoc/>
        /// <remarks>
        /// Полет считается завершенным при достижении поверхности
        /// земли или снижении скорости ниже минимального значения.
        /// </remarks>
        public bool IsFlightOver
        {
            get
            {
                return Altitude == 0 || Speed < MinSpeed;
            }
        }

        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException">
        /// Моделирование полета завершено.
        /// </exception>
        public void ChangeThrust(int value)
        {
            CheckFlight();

            Thrust = Math.Clamp(Thrust + value, 0, MaxThrust);
        }

        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException">
        /// Моделирование полета завершено.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Передано недопустимое изменение тангажа.
        /// </exception>
        public void ChangePitch(double value)
        {
            CheckFlight();

            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Недопустимое изменение тангажа");
            }

            Pitch = Math.Clamp(Pitch + value, -MaxPitch, MaxPitch);
        }

        /// <inheritdoc/>
        /// <exception cref="InvalidOperationException">
        /// Моделирование полета завершено.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Передано недопустимое изменение крена.
        /// </exception>
        public void ChangeRoll(double value)
        {
            CheckFlight();

            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Недопустимое изменение крена");
            }

            Roll = Math.Clamp(Roll + value, -MaxRoll, MaxRoll);
        }

        /// <inheritdoc/>
        /// <remarks>
        /// Выполняет расчет скорости, высоты, курса
        /// и времени полета за один шаг моделирования.
        /// </remarks>
        /// <exception cref="InvalidOperationException">
        /// Моделирование полета завершено.
        /// </exception>
        public void Update()
        {
            CheckFlight();

            // Расчет целевой скорости
            double targetSpeed = MaxSpeed * Thrust / MaxThrust;

            // Расчет новой скорости
            Speed += (targetSpeed - Speed) * TimeStep / TimeConstant;

            // Расчет новой высоты
            Altitude = Math.Max(0, Altitude + VerticalSpeed * TimeStep);

            // Расчет нового курса
            if (!IsFlightOver)
            {
                // Расчет угловой скорости разворота
                double turnRate = Gravity * Math.Tan(Roll * Math.PI / 180) / Speed;

                double newCourse = Course + turnRate * TimeStep * 180 / Math.PI;

                Course = (newCourse % 360 + 360) % 360;
            }

            // Изменение времени полета
            Time += TimeStep;
        }

        /// <summary>
        /// Проверяет возможность продолжения полета.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Моделирование полета завершено.
        /// </exception>
        private void CheckFlight()
        {
            if (IsFlightOver)
            {
                throw new InvalidOperationException("Моделирование полета завершено");
            }
        }
    }
}