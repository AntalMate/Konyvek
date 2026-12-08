using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

namespace Konyvek
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Konyv> konyvek = new List<Konyv>();
        public MainWindow()
        {
            InitializeComponent();
            dg.AutoGeneratingColumn += (s, e) =>
            {
                if (e.PropertyName == "szerzok" || e.PropertyName == "kategoriak")
                    e.Cancel = true;
            };
        }
        private void feldolgozas(object sender, RoutedEventArgs e)
        {
            string jsonfile = File.ReadAllText("konyvek.json");
            konyvek = JsonSerializer.Deserialize<List<Konyv>>(jsonfile);
            dg.ItemsSource = konyvek;
        }

        private void hozzaadas(object sender, RoutedEventArgs e)
        {
            
        }

        private void torles(object sender, RoutedEventArgs e)
        {
            
        }

        private void modositas(object sender, RoutedEventArgs e)
        {
            
        }

        private void betoltes(object sender, SelectionChangedEventArgs e)
        {
            
        }
    }
}