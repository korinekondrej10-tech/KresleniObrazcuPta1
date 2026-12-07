using KresleniObrazcu.Tridy;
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

namespace KresleniObrazcu
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Obrazec> obrazce = new List<Obrazec>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Platno_MouseLeftButtonDown(
            object sender, MouseButtonEventArgs e)
        {
            // Zjištění souřadnic kliknutí
            Point pozice = e.GetPosition(platno);

            double x = pozice.X;
            double y = pozice.Y;

            // Výběr typu obrazce
            int typ = cmbObrazec.SelectedIndex;

            // Nastavení tloušťky čáry
            ComboBoxItem polozkaTloustka =
                (ComboBoxItem)cmbTloustka.SelectedItem;

            double tloustkaCary =
                double.Parse(polozkaTloustka.Content.ToString()!);

            Brush vypln;

            Obrazec obrazec;

            switch (cmbVypln.SelectedIndex)
            {
                case 0:
                    vypln = Brushes.LightBlue;
                    break;

                case 1:
                    vypln = Brushes.LightGreen;
                    break;

                case 2:
                    vypln = Brushes.Yellow;
                    break;

                case 3:
                    vypln = Brushes.LightCoral;
                    break;

                default:
                    vypln = Brushes.Transparent;
                    break;
            }

            switch (typ)
            {
                case 0:
                    obrazec = new Obdelnik(x, y, tloustkaCary, vypln);
                    break;

                case 1:
                    obrazec = new Elipsa(x, y, tloustkaCary, vypln);
                    break;

                case 2:
                    obrazec = new Trojuhelnik(x, y, tloustkaCary, vypln);
                    break;

                case 3:
                    obrazec = new Kruh(x, y, tloustkaCary, vypln);
                    break;

                default:
                    return;
            }

            obrazec.Sirka = 150;
            obrazec.Vyska = 100;

            // Vykreslení obrazce
            obrazec.Vykresli(platno);

            // Uložení objektu do kolekce
            obrazce.Add(obrazec);

            string barva = "";

            switch(cmbVypln.SelectedIndex)
            {
                case 0:
                    barva = "Modrá";
                    break;
                case 1:
                    barva = "Zelená";
                    break;
                case 2:
                    barva = "Žlutá";
                    break;
                case 3:
                    barva = "Červená";
                    break;
                default:
                    barva = "Bez výplně";
                    break;
            }


            // Výpis do seznamu
          

            string rozmery;

            if (obrazec is Kruh)
            {
                rozmery = $"průměr: {obrazec.Sirka:F0}";
            }
            else
            {
                rozmery = $"šířka: {obrazec.Sirka:F0}, výška: {obrazec.Vyska:F0}";
            }

            lstObrazce.Items.Add(
              $"{obrazec.GetType().Name} " +
              $"X: {x:F0}, Y: {y:F0}, " +
              $"{rozmery}, " + //Přidáno
              $"čára: {obrazec.TloustkaCary}, " +
              $"výplň: {barva}" +
              $"obsah: {obrazec.VypocitejObsah():F0} px²");
        }

        private void BtnSmazat_Click(
            object sender, RoutedEventArgs e)
        {
            platno.Children.Clear();
            obrazce.Clear();
            lstObrazce.Items.Clear();
        }

        private void BtnOdstranit_Click(object sender, RoutedEventArgs e)
        {
            int index = lstObrazce.SelectedIndex;

            if (index == -1)
                return;

            obrazce.RemoveAt(index);
            lstObrazce.Items.RemoveAt(index);

            platno.Children.Clear();

            foreach (Obrazec obrazec in obrazce)
            {
                obrazec.Vykresli(platno);
            }
        }
    }
}