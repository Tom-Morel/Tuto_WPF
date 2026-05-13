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
        public MainWindow()
        {
            InitializeComponent();
        }

        private bool isOperationJustPressed = false;
        private double memory = 0;
        private string operation = "";
        private string currentNumber = "";

        private void BT_Clear_Click(object sender, RoutedEventArgs e)
        {
            TBL_Calcul.ClearValue(TextBlock.TextProperty);
            TBL_ViewCalcul.ClearValue(TextBlock.TextProperty);
            isOperationJustPressed = false;
            memory = 0;
            operation = "";
        }

        private void BT_PlusMinus_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(currentNumber)) return;

            if (TBL_ViewCalcul.Text.StartsWith("-"))
                TBL_ViewCalcul.Text = TBL_ViewCalcul.Text.Substring(1);
            else
                TBL_ViewCalcul.Text = "-" + TBL_ViewCalcul.Text;
        }

        private void BT_Percent_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(currentNumber, out double valeur)) return;

            valeur /= 100;
            currentNumber = valeur.ToString();
            TBL_ViewCalcul.Text = currentNumber;
        }

        private void BT_Operation_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;

            if (!isOperationJustPressed)
            {
                if (string.IsNullOrEmpty(operation))
                    TBL_Calcul.Text = TBL_ViewCalcul.Text;

                Calcule();
            }

            operation = button.Content.ToString();
            TBL_Calcul.Text += operation;
            TBL_ViewCalcul.Text += operation;
            isOperationJustPressed =true;
        }

        private void Calcule()
        {
            if (!double.TryParse(currentNumber, System.Globalization.NumberStyles.Any,
        System.Globalization.CultureInfo.InvariantCulture, out double valeur)) return;

            if (string.IsNullOrEmpty(operation))
            {
                memory = valeur;
                return;
            }

            switch (operation)
            {
                case "+": memory += valeur; break;
                case "-": memory -= valeur; break;
                case "x": memory *= valeur; break;
                case "/": memory /= valeur; break;
            }

            TBL_ViewCalcul.Text = memory.ToString();
            currentNumber = memory.ToString();
            isOperationJustPressed = true;
            TBL_Calcul.Text += valeur.ToString();
        }
         
        private void BT_Number_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;

            if (isOperationJustPressed)
            {
                TBL_ViewCalcul.ClearValue(TextBlock.TextProperty);
                currentNumber = "";
                isOperationJustPressed =false;
            }

            currentNumber += button.Content.ToString();
            TBL_ViewCalcul.Text += button.Content.ToString();
        }

        private void BT_Remove_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(currentNumber, out double valeur)) return;

            currentNumber = currentNumber.Substring(0, currentNumber.Length - 1);
            TBL_ViewCalcul.Text = TBL_ViewCalcul.Text.Substring(0, TBL_ViewCalcul.Text.Length - 1);
        }

        private void BT_Result_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TBL_ViewCalcul.Text) || string.IsNullOrEmpty(operation)) return;

            Calcule();
            operation = "";
        }
    }
}