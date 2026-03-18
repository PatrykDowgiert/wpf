using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace widok1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int r = 255;
        int g = 255;
        int b = 255;    
        public MainWindow()
        {
            InitializeComponent();
        }

        private void g_changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (gres != null && slider1 != null && rect != null)
            {
                g = (int)slider2.Value;
                gres.Content = g.ToString();
                rect.Fill = new SolidColorBrush(Color.FromRgb((byte)r, (byte)g, (byte)b));
            }
        }

        private void r_changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (rres != null && slider1 != null && rect != null)
            {
                r = (int)slider1.Value;
                rres.Content = r.ToString();
                rect.Fill = new SolidColorBrush(Color.FromRgb((byte)r, (byte)g, (byte)b));

            }
        }

        private void b_changed(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (bres != null && slider1 != null && rect != null)
            {
                b = (int)slider3.Value;
                bres.Content = b.ToString();
                rect.Fill = new SolidColorBrush(Color.FromRgb((byte)r, (byte)g, (byte)b));
            }
        }

        private void button_Click(object sender, RoutedEventArgs e)
        {
            result.Content = r+"," + g + "," + b;
            result.Background = new SolidColorBrush(Color.FromRgb((byte)r, (byte)g, (byte)b));
        }
    }
}