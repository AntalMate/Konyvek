using System.IO;
using System.Text;
using System.Text.Encodings.Web;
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

namespace Konyvek
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private void kiiras()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize<List<Konyv>>(konyvek, options);
            File.WriteAllText("konyvek.json", fajlba);
        }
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

        private Konyv ujkonyv()
        {
            Kiado kiado = new Kiado(kiadonev.Text, int.Parse(kiadasev.Text), orszag.Text);
            return new Konyv(cim.Text, szerzok.Text.Split(", ").ToList(), kiado, int.Parse(oldalszam.Text), kategoriak.Text.Split(", ").ToList(), int.Parse(ar.Text), elkeszult.IsChecked == true);
        }

        private void hozzaadas(object sender, RoutedEventArgs e)
        {
            try
            {
                konyvek.Add(ujkonyv());
                dg.ItemsSource = konyvek;
                dg.Items.Refresh();
                kiiras();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void torles(object sender, RoutedEventArgs e)
        {
            if (dg.SelectedItem is Konyv)
            {
                konyvek.Remove((Konyv)dg.SelectedItem);
                dg.Items.Refresh();
                kiiras();
            }
        }

        private void modositas(object sender, RoutedEventArgs e)
        {
            if (dg.SelectedItem is Konyv)
            {
                try
                {
                    konyvek[dg.SelectedIndex] = ujkonyv();
                    dg.Items.Refresh();
                    kiiras();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void betoltes(object sender, SelectionChangedEventArgs e)
        {
            if (dg.SelectedItem is not Konyv k) return;

            cim.Text = k.cim;
            szerzok.Text = k.szerzokSzoveg;
            kiadonev.Text = k.kiado.nev;
            kiadasev.Text = k.kiado.kiadas_ev.ToString();
            orszag.Text = k.kiado.orszag;
            oldalszam.Text = k.oldalszam.ToString();
            kategoriak.Text = k.kategoriakSzoveg;
            ar.Text = k.ar.ToString();
            elkeszult.IsChecked = k.elkeszult;
        }
    }
}