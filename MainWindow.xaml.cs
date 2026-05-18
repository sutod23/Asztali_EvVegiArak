using EvVegiArakCLI_13A_diak;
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

namespace EvVegiArakWPF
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

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Program.Beolvasas();
            dtgAdatok.ItemsSource = Program.araks;
        }

        private void btntorol_Click(object sender, RoutedEventArgs e)
        {
            Program.araks.RemoveAt(dtgAdatok.SelectedIndex);
            dtgAdatok.Items.Refresh();
        }

        private void dtgAdatok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(dtgAdatok.SelectedIndex == -1)
            {
                btntorol.IsEnabled = false;
            }
            else
            {
                btntorol.IsEnabled = true;
            }
        }

        private void btnfelvisz_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Program.araks.Any(a => a.Kod == int.Parse(tbxkod.Text)))
                {
                    MessageBox.Show("Mát létezik ilyen kód!");
                    tbxkod.Focus();
                    tbxkod.SelectAll();
                }
                else
                {

                    Program.araks.Insert(0, new Arak($"{tbxkod.Text};{tbxnev.Text};{tbxszeptember.Text};{tbxoktober.Text};{tbxnovember.Text};{tbxdecember.Text} "));
                    dtgAdatok.Items.Refresh();
                    tbxnev.Text = "";
                    tbxkod.Clear();
                    tbxdecember.Clear();
                    tbxnovember.Clear();
                    tbxoktober.Clear();
                    tbxszeptember.Clear();


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
        }
    }
}