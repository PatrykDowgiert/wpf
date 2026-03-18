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

namespace Calculator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        double zm1, zm2;
        char znak;
        public MainWindow()
        {
            InitializeComponent();

            
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            textSpace.Text +="1";
        }
        private void button2_Click(object sender, RoutedEventArgs e)
        {
            textSpace.Text += "2";
        }

        private void button3_Click(object sender, RoutedEventArgs e)
        {
            textSpace.Text += "3";
        }

        private void button4_Click(object sender, RoutedEventArgs e)
        {
            textSpace.Text += "4";
        }

        private void button5_Click(object sender, RoutedEventArgs e)
        {
            textSpace.Text += "5";
        }

        private void button6_Click(object sender, RoutedEventArgs e)
        {
            textSpace.Text += "6";
        }

        private void button7_Click(object sender, RoutedEventArgs e)
        {
            textSpace.Text += "7";
        }

        private void button8_Click(object sender, RoutedEventArgs e)
        {
            textSpace.Text += "8";
        }

        private void button9_Click(object sender, RoutedEventArgs e)
        {
            textSpace.Text += "9";
        }

        private void button0_Click(object sender, RoutedEventArgs e)
        {
            textSpace.Text += "0";
        }

        private void buttonPercent_Click(object sender, RoutedEventArgs e)
        {
            zm1 = double.Parse(textSpace.Text);
            znak = '/';
            textSpace.Text = "";
        }

        private void buttonCE_Click(object sender, RoutedEventArgs e)
        {
            textSpace.Text = "";
        }

        private void buttonC_Click(object sender, RoutedEventArgs e)
        {
            textSpace.Text = "";
        }

        private void buttonB_Click(object sender, RoutedEventArgs e)
        {
            zm1 = double.Parse(textSpace.Text);
            znak = '+';
            textSpace.Text = "";
        }

        private void buttonX_Click(object sender, RoutedEventArgs e)
        {
            zm1 = double.Parse(textSpace.Text);
            znak = '*';
            textSpace.Text = "";
        }

        private void buttonMin_Click(object sender, RoutedEventArgs e)
        {
            zm1 = double.Parse(textSpace.Text);
            znak = '-';
            textSpace.Text = "";
        }

        private void buttonPlus_Click(object sender, RoutedEventArgs e)
        {
            zm1 = double.Parse(textSpace.Text);
            znak = '+';
            textSpace.Text = "";
        }

        private void buttonEqual_Click(object sender, RoutedEventArgs e)
        {
            zm2 = double.Parse(textSpace.Text);
            if(znak== '+')
            {
                textSpace.Text = (zm1 + zm2).ToString();
            }
            else if (znak == '-')
            {
                textSpace.Text = (zm1 - zm2).ToString();
            }
            else if (znak == '*')
            {
                textSpace.Text = (zm1 * zm2).ToString();
            }
            else if (znak == '/')
            {
                textSpace.Text = (zm1 / zm2).ToString();
            }
            else if (znak == '%')
            {
                textSpace.Text = ((zm1 / 100) * zm2).ToString();
            }
            else if (znak == 'C')
            {
                textSpace.Text = (zm1 / 100).ToString();
            }
            else if (znak == 'W')
            {
                textSpace.Text = (-1 * zm1).ToString();
            }
        }

        private void buttoncoma_Click(object sender, RoutedEventArgs e)
        {
            zm1 = double.Parse(textSpace.Text);
            znak = 'C';
        }

        private void buttonprocent_Click(object sender, RoutedEventArgs e)
        {
            zm1 = double.Parse(textSpace.Text);
            znak = '/';
            textSpace.Text = "";
        }

        private void buttonPlusMin_Click(object sender, RoutedEventArgs e)
        {
            zm1 = double.Parse(textSpace.Text);
            znak = 'W';
            textSpace.Text = "";
        }
    }
}