using System.Windows.Controls;

namespace FlightSimulatorGUI
{
    /// <summary>
    /// Представляет графический горизонт самолета.
    /// </summary>
    public partial class Horizon : UserControl
    {
        // Смещение линии горизонта на один градус тангажа
        private const double PitchScale = 4;

        /// <summary>
        /// Создает графический элемент авиагоризонта.
        /// </summary>
        public Horizon()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обновляет положение горизонта по тангажу и крену самолета.
        /// </summary>
        /// <param name="pitch">Угол тангажа, градусы.</param>
        /// <param name="roll">Угол крена, градусы.</param>
        public void UpdateAttitude(double pitch, double roll)
        {
            PitchTransform.Y = pitch * PitchScale;
            RollTransform.Angle = -roll;
        }
    }
}