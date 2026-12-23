using System;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace FlightSimulatorGUI
{
    /// <summary>
    /// Представляет графический указатель курса самолета.
    /// </summary>
    public partial class Compass : UserControl
    {
        // Координата центра прибора
        private const double Center = 130;

        // Угол между соседними делениями, градусы
        private const int ScaleStep = 15;

        /// <summary>
        /// Создает указатель курса и формирует его шкалу.
        /// </summary>
        public Compass()
        {
            InitializeComponent();
            DrawScale();
        }

        /// <summary>
        /// Формирует деления круговой шкалы курса.
        /// </summary>
        private void DrawScale()
        {
            for (int angle = 0; angle < 360; angle += ScaleStep)
            {
                Line mark = new Line();
                mark.X1 = Center;
                mark.Y1 = 14;
                mark.X2 = Center;
                mark.Y2 = 24;
                mark.Stroke = Brushes.LightGray;
                mark.StrokeThickness = 2;

                // Выделение основных сторон света
                if (angle % 90 == 0)
                {
                    mark.Y2 = 30;
                    mark.StrokeThickness = 3;
                }

                mark.RenderTransform = new RotateTransform(angle, Center, Center);

                ScaleCanvas.Children.Add(mark);
            }
        }

        /// <summary>
        /// Обновляет направление стрелки и цифровое показание курса.
        /// </summary>
        /// <param name="course">Курс самолета, градусы.</param>
        public void UpdateCourse(double course)
        {
            if (!double.IsFinite(course) || course < 0 || course >= 360)
            {
                throw new ArgumentOutOfRangeException(nameof(course));
            }

            CourseRotation.Angle = course;
            CourseText.Text = $"{course:F2}°";
        }
    }
}