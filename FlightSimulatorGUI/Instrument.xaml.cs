using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace FlightSimulatorGUI
{
    /// <summary>
    /// Представляет стрелочный прибор с настраиваемой шкалой.
    /// </summary>
    public partial class Instrument : UserControl
    {
        // Координаты центра и размеры элементов прибора
        private const double Center = 130;
        private const double OuterRadius = 116;
        private const double InnerRadius = 104;
        private const double LabelRadius = 86;
        private const double NeedleRadius = 78;

        // Параметры шкалы прибора
        private double minValue;
        private double maxValue;
        private double sweepAngle;
        private string unit = string.Empty;

        /// <summary>
        /// Создает стрелочный прибор.
        /// </summary>
        public Instrument()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Устанавливает диапазон, деления и угловой размер шкалы.
        /// </summary>
        /// <param name="minimum">Минимальное значение шкалы.</param>
        /// <param name="maximum">Максимальное значение шкалы.</param>
        /// <param name="divisions">Количество интервалов между делениями.</param>
        /// <param name="angle">Угловой размер шкалы, градусы.</param>
        /// <param name="unit">Единица измерения.</param>
        public void SetScale(double minimum, double maximum,
                             int divisions, double angle, string unit)
        {
            if (!double.IsFinite(minimum))
            {
                throw new ArgumentOutOfRangeException(nameof(minimum));
            }

            if (!double.IsFinite(maximum) || maximum <= minimum ||
                !double.IsFinite(maximum - minimum))
            {
                throw new ArgumentOutOfRangeException(nameof(maximum));
            }

            if (divisions <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(divisions));
            }

            if (!double.IsFinite(angle) || angle <= 0 || angle > 270)
            {
                throw new ArgumentOutOfRangeException(nameof(angle));
            }

            minValue = minimum;
            maxValue = maximum;
            sweepAngle = angle;
            this.unit = unit;

            ScaleCanvas.Children.Clear();

            // Построение делений и подписей шкалы
            for (int i = 0; i <= divisions; i++)
            {
                double part = (double)i / divisions;

                double markAngle = -sweepAngle / 2 + part * sweepAngle;

                double markValue = minValue + part * (maxValue - minValue);

                Point start = GetPoint(InnerRadius, markAngle);
                Point end = GetPoint(OuterRadius, markAngle);

                Line mark = new Line();
                mark.X1 = start.X;
                mark.Y1 = start.Y;
                mark.X2 = end.X;
                mark.Y2 = end.Y;
                mark.Stroke = Brushes.LightGray;
                mark.StrokeThickness = 2;

                ScaleCanvas.Children.Add(mark);

                TextBlock label = new TextBlock();
                label.Text = markValue.ToString("0.#");
                label.Foreground = Brushes.White;
                label.FontSize = 13;

                label.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));

                Point position = GetPoint(LabelRadius, markAngle);

                Canvas.SetLeft(label, position.X - label.DesiredSize.Width / 2);
                Canvas.SetTop(label, position.Y - label.DesiredSize.Height / 2);

                ScaleCanvas.Children.Add(label);
            }

            UpdateValue(minValue);
        }

        /// <summary>
        /// Обновляет положение стрелки и цифровое показание.
        /// </summary>
        /// <param name="value">Текущее значение.</param>
        public void UpdateValue(double value)
        {
            if (maxValue <= minValue)
            {
                throw new InvalidOperationException("Шкала прибора не настроена");
            }

            if (!double.IsFinite(value))
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }

            // Ограничение стрелки диапазоном шкалы
            double limitedValue = Math.Clamp(value, minValue, maxValue);

            double part = (limitedValue - minValue) / (maxValue - minValue);

            double angle = -sweepAngle / 2 + part * sweepAngle;

            Point end = GetPoint(NeedleRadius, angle);

            Needle.X2 = end.X;
            Needle.Y2 = end.Y;

            ValueText.Text = $"{value:F2} {unit}";
        }

        /// <summary>
        /// Определяет координаты точки по радиусу и углу.
        /// </summary>
        /// <param name="radius">Расстояние от центра прибора.</param>
        /// <param name="angle">Угол относительно вертикали, градусы.</param>
        /// <returns>Координаты точки.</returns>
        private static Point GetPoint(double radius, double angle)
        {
            double radians = angle * Math.PI / 180;

            double x = Center + radius * Math.Sin(radians);
            double y = Center - radius * Math.Cos(radians);

            return new Point(x, y);
        }
    }
}