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

namespace Cabac_Simple_Example_NAN
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BTN_Encode_Click(object sender, RoutedEventArgs e)
        {
            double low  = 0.0;
            double high = 1.0;

            double probZero = 0.6; // Probability of a 0
            double probOne  = 0.4; // Probability of a 1

            string input = TXTB_Input.Text; // gets the input from the txt box
            
            if (string.IsNullOrEmpty(input))
            {
                TB_Result.Text = "Please enter something valid into the top box";
                return;
            }

            foreach (char character in input) // Checks if the input is valid 
            {
                if (character != '0' && character != '1') // only 0,1 are allowed
                {
                    TB_Result.Text = "Please only enter 0s and 1s into the top box";
                    return;
                }
            }

            foreach (char symbol in input)
            {
                double range = high - low;
                double mid   = low  + range * probZero; // hier wird die Mitte berechnet

                if (symbol == '0')
                {
                    high = mid; // Wenn das Symbol eine 0 ist, wird der obere Bereich auf die Mitte gesetzt
                }
                else // symbol == '1'
                {
                    low = mid; // Wenn das Symbol eine 1 ist, wird der untere Bereich auf die Mitte gesetzt
                }
            }

            double encodeWert = (low + high) / 2; // Der finale Wert ist der Mittelwert von low und high 

            TB_Result.Text = "Input: " + input + "\n" +
                             "Encoded Value: " + encodeWert.ToString("F15"); // ausgabe des ergebniss f15 für 15 nachkommastellen soll wohl der beste wert sein ist genau aber nicht unnötig zu lang



        }
    }
}