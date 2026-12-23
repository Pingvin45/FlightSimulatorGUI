using System;
using System.ComponentModel;
using System.IO;
using System.Windows;

namespace FlightSimulatorGUI
{
    /// <summary>
    /// Представляет главное окно тренажера и его приборную панель.
    /// </summary>
    public partial class MainWindow : Window
    {
        // Шаг расширения шкалы высотомера, м
        private const double AltitudeScaleStep = 2000;

        // Текущая верхняя граница шкалы высотомера, м
        private double altitudeScaleMax;

        // Имя файла и путь для сохранения состояния полета
        private const string FileName = "flight.json";

        private readonly string filePath = Path.Combine(AppContext.BaseDirectory, FileName);

        // Признак закрытия окна после успешного сохранения
        private bool exitAfterSave;

        // Объекты самолета и управления полетом
        private Aircraft aircraft;
        private FlightController controller;

        /// <summary>
        /// Создает главное окно тренажера.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            aircraft = new Aircraft();
            controller = new FlightController(aircraft);

            ConfigureInstruments();
            ConnectButtons();
            UpdatePanel();

            Loaded += MainWindow_Loaded;
            Closing += MainWindow_Closing;
        }

        /// <summary>
        /// Настраивает шкалы стрелочных приборов.
        /// </summary>
        private void ConfigureInstruments()
        {
            SpeedInstrument.SetScale(0, 220, 11, 270, "км/ч");

            altitudeScaleMax = AltitudeScaleStep;

            AltitudeInstrument.SetScale(0, altitudeScaleMax, 10, 270, "м");

            VerticalSpeedInstrument.SetScale(-12, 12, 12, 180, "м/с");
        }

        /// <summary>
        /// Подключает обработчики нажатий кнопок управления.
        /// </summary>
        private void ConnectButtons()
        {
            IncreaseThrustButton.Click += IncreaseThrustButton_Click;
            DecreaseThrustButton.Click += DecreaseThrustButton_Click;
            PitchUpButton.Click += PitchUpButton_Click;
            PitchDownButton.Click += PitchDownButton_Click;
            RollLeftButton.Click += RollLeftButton_Click;
            RollRightButton.Click += RollRightButton_Click;
            WaitButton.Click += WaitButton_Click;
            NewFlightButton.Click += NewFlightButton_Click;
            SaveButton.Click += SaveButton_Click;
            LoadButton.Click += LoadButton_Click;
            ExitButton.Click += ExitButton_Click;
        }

        /// <summary>
        /// Обновляет показания приборной панели.
        /// </summary>
        private void UpdatePanel()
        {
            // Расширение шкалы высотомера при увеличении высоты
            if (aircraft.Altitude > altitudeScaleMax)
            {
                altitudeScaleMax = Math.Ceiling(aircraft.Altitude / AltitudeScaleStep) * AltitudeScaleStep;

                AltitudeInstrument.SetScale(0, altitudeScaleMax, 10, 270, "м");
            }

            // Обновление стрелочных приборов
            SpeedInstrument.UpdateValue(aircraft.Speed * 3.6);
            AltitudeInstrument.UpdateValue(aircraft.Altitude);
            VerticalSpeedInstrument.UpdateValue(aircraft.VerticalSpeed);

            HorizonIndicator.UpdateAttitude(aircraft.Pitch, aircraft.Roll);
            CourseIndicator.UpdateCourse(aircraft.Course);

            // Обновление индикатора тяги
            ThrustBar.Value = aircraft.Thrust;
            ThrustText.Text = $"{aircraft.Thrust} %";

            // Обновление числовых показаний
            PitchText.Text = $"{aircraft.Pitch:F2}°";
            RollText.Text = $"{aircraft.Roll:F2}°";
            TimeText.Text = $"Время: {aircraft.Time} с";

            // Проверка состояния полета
            if (aircraft.IsFlightOver)
            {
                StatusText.Text = "Полет завершен";
                FlightControls.IsEnabled = false;
            }
            else
            {
                StatusText.Text = "В полете";
                FlightControls.IsEnabled = true;
            }
        }

        /// <summary>
        /// Выполняет команду управления и обновляет приборную панель.
        /// </summary>
        /// <param name="command">Команда управления самолетом.</param>
        private void ExecuteCommand(FlightCommand command)
        {
            if (!aircraft.IsFlightOver)
            {
                controller.Execute(command);
                UpdatePanel();

                if (aircraft.IsFlightOver)
                {
                    MessageBox.Show(this,"Полет завершен. Начните новый полет или загрузите сохраненное состояние.",
                        "Завершение полета", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        // Обработчик увеличения тяги
        private void IncreaseThrustButton_Click(object sender, RoutedEventArgs e)
        {
            ExecuteCommand(FlightCommand.IncreaseThrust);
        }

        // Обработчик уменьшения тяги
        private void DecreaseThrustButton_Click(object sender, RoutedEventArgs e)
        {
            ExecuteCommand(FlightCommand.DecreaseThrust);
        }

        // Обработчик увеличения тангажа
        private void PitchUpButton_Click(object sender, RoutedEventArgs e)
        {
            ExecuteCommand(FlightCommand.PitchUp);
        }

        // Обработчик уменьшения тангажа
        private void PitchDownButton_Click(object sender, RoutedEventArgs e)
        {
            ExecuteCommand(FlightCommand.PitchDown);
        }

        // Обработчик крена влево
        private void RollLeftButton_Click(object sender, RoutedEventArgs e)
        {
            ExecuteCommand(FlightCommand.RollLeft);
        }

        // Обработчик крена вправо
        private void RollRightButton_Click(object sender, RoutedEventArgs e)
        {
            ExecuteCommand(FlightCommand.RollRight);
        }

        // Обработчик продолжения полета
        private void WaitButton_Click(object sender, RoutedEventArgs e)
        {
            ExecuteCommand(FlightCommand.Wait);
        }

        // Обработчик начала нового полета
        private void NewFlightButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(this,"Начать новый полет? Текущее состояние будет заменено.",
                "Новый полет", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            aircraft = new Aircraft();
            controller = new FlightController(aircraft);

            ConfigureInstruments();
            UpdatePanel();
        }

        // Обработчик загрузки главного окна
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Отмена повторного вызова при загрузке окна
            Loaded -= MainWindow_Loaded;

            if (File.Exists(filePath))
            {
                MessageBoxResult result = MessageBox.Show(this, "Обнаружен сохраненный полет. Продолжить его?",
                    "Загрузка полета", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    LoadFlight();
                }
            }
        }

        /// <summary>
        /// Сохраняет текущее состояние самолета.
        /// </summary>
        /// <returns>True при успешном сохранении, иначе False.</returns>
        private bool SaveFlight()
        {
            try
            {
                FlightStorage.Save(aircraft, filePath);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Ошибка сохранения: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);

                return false;
            }
        }

        /// <summary>
        /// Восстанавливает сохраненное состояние самолета.
        /// </summary>
        private void LoadFlight()
        {
            if (!File.Exists(filePath))
            {
                MessageBox.Show(this, "Сохраненный полет не найден.", "Загрузка полета",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                return;
            }

            Aircraft loadedAircraft;

            try
            {
                loadedAircraft = FlightStorage.Load(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Ошибка загрузки: " + ex.Message, "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);

                return;
            }

            // Восстановление объекта самолета
            aircraft = loadedAircraft;

            controller = new FlightController(aircraft);

            ConfigureInstruments();
            UpdatePanel();

            MessageBox.Show(this,
                "Состояние полета восстановлено.", "Загрузка полета",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Обработчик сохранения полета
        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (SaveFlight())
            {
                MessageBox.Show(this,
                    "Состояние полета сохранено.", "Сохранение полета",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        // Обработчик загрузки полета
        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            if (File.Exists(filePath))
            {
                MessageBoxResult result = MessageBox.Show(this,
                    "Загрузить сохраненный полет? Текущее состояние будет заменено.",
                    "Загрузка полета", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                {
                    return;
                }
            }

            LoadFlight();
        }

        // Обработчик сохранения полета и выхода
        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            if (SaveFlight())
            {
                exitAfterSave = true;
                Close();
            }
        }

        // Обработчик закрытия главного окна
        private void MainWindow_Closing(object? sender, CancelEventArgs e)
        {
            if (exitAfterSave)
            {
                return;
            }

            MessageBoxResult result = MessageBox.Show(this,
                "Сохранить состояние полета перед выходом?", "Выход",
                MessageBoxButton.YesNoCancel, MessageBoxImage.Question);

            switch (result)
            {
                case MessageBoxResult.Yes:
                    e.Cancel = !SaveFlight();
                    break;

                case MessageBoxResult.No:
                    break;

                default:
                    e.Cancel = true;
                    break;
            }
        }
    }
}