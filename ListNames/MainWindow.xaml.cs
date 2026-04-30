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

namespace App1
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

        private void BT_Add_Click(object? sender, RoutedEventArgs? e)
        {
            AddName();
        }

        private void TB_Name_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return)
            {
                AddName();
            }
        }

        private void AddName()
        {
            // verifie si pas deja dedans
            if (!string.IsNullOrWhiteSpace(TB_Name.Text) && !LastNames.Items.Contains(TB_Name.Text))
            {
                LastNames.Items.Add(TB_Name.Text);
                TB_Name.Clear();
            }
        }

        private void BT_Remove_Click(object? sender, RoutedEventArgs? e)
        {
            if (LastNames.SelectedItem != null)
            {
                LastNames.Items.Remove(LastNames.SelectedItem);
            }
        }
    }
}