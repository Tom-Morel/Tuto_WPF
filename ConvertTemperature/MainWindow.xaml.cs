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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Convert_Temperature
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();


            List<string> conversions = new List<string>
        {
            "Convert to ...",
            "Celsius to Fahrenheit",
            "Fahrenheit to Celsius"
        };

            CB_Convert.ItemsSource = conversions;
            CB_Convert.SelectedIndex = 0;
        }

        string formula_CToF = "* 9/5) + 32";
        string formula_FToC = "- 32) * 5/9";
        private void CB_Convert_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(CB_Convert.SelectedIndex == 1)
            {
                LB_Instruction_Left.Content = "Put Celsius temperature";
                LB_Instruction_Right.Content = "Value in Fahrenheit";
                ClearTemperatures();
                LB_ConvertValue.Content = "(°C " + formula_CToF + " = °F";
            }
            else if (CB_Convert.SelectedIndex == 2)
            {
                LB_Instruction_Left.Content = "Put Fahrenheits temperature";
                LB_Instruction_Right.Content = "Value in Celsius";
                ClearTemperatures();
                LB_ConvertValue.Content = "(°F " + formula_FToC + " = °C";
            }
            else
            {
                LB_Instruction_Left.Content = "";
                LB_Instruction_Right.Content = "";
                ClearTemperatures();
                LB_ConvertValue.Content = "";
            }
        }

        private void ClearTemperatures()
        {
            TB_Temperature_Left.Clear();
            TB_Temperature_Right.Clear();
        }

        double result;
        private void BT_Convert_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(TB_Temperature_Left.Text, out double tmp))
            {
                if (CB_Convert.SelectedIndex == 1)
                {
                    result = (tmp * 9 / 5) + 32;
                }
                else if (CB_Convert.SelectedIndex == 2)
                {
                    result = (tmp - 32) * 5 / 9;
                }
                else
                {
                    MessageBox.Show("Choose a conversion");
                    ClearTemperatures();
                    return;
                }
                TB_Temperature_Right.Text = result.ToString("F2");
            }
            else
            {
                MessageBox.Show("Error: Enter a valid number!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                ClearTemperatures();
            }
        }
    }
}