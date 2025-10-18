using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace lab_3_2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Анимация свойства RadiusX и RadiusY для эффект пульсации расширения градиента
            // в итоге плусчилось так что всясвера является пульсарм градиента)
            // но можно сделать по групому и на window бахнуть еще один круг)
            DoubleAnimation radiusAnimation = new DoubleAnimation
            {
                From = 0.3,
                To = 0.6,
                Duration = new Duration(System.TimeSpan.FromSeconds(1.5)),
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever
            };

            pulsarBrush.BeginAnimation(RadialGradientBrush.RadiusXProperty, radiusAnimation);
            pulsarBrush.BeginAnimation(RadialGradientBrush.RadiusYProperty, radiusAnimation);

        }
    }
}