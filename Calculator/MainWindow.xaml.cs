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
            if (string.IsNullOrEmpty(TBL_ViewCalcul.Text)) return;

            if (TBL_ViewCalcul.Text.StartsWith("-"))
                TBL_ViewCalcul.Text = TBL_ViewCalcul.Text.Substring(1);
            else
                TBL_ViewCalcul.Text = "-" + TBL_ViewCalcul.Text;
        }

        private void BT_Percent_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BT_Operation_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;

            if (!isOperationJustPressed) Calcule();

            operation = button.Content.ToString();
            isOperationJustPressed=true;
        }

        private void Calcule()
        {
            if (!double.TryParse(TBL_ViewCalcul.Text, out double valeur)) return; // ← stoppe si pas un nombre

            if (string.IsNullOrEmpty(operation))
            {
                memory = valeur;
                return;
            }

            switch (operation)
            {
                case "+": memory += valeur; break;
                case "-": memory -= valeur; break;
                case "*": memory *= valeur; break;
                case "/": memory /= valeur; break;
            }

            TBL_ViewCalcul.Text = memory.ToString();
            isOperationJustPressed = true;
            TBL_Calcul.Text = valeur.ToString();
        }
         
        private void BT_Number_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;

            if (isOperationJustPressed)
            {
                TBL_ViewCalcul.ClearValue(TextBlock.TextProperty);
                isOperationJustPressed =false;
            }

            TBL_ViewCalcul.Text += button.Content.ToString();
        }

        private void BT_Remove_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BT_Result_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TBL_ViewCalcul.Text) || string.IsNullOrEmpty(operation)) return;

            Calcule();
            operation = "";
        }
    }
}