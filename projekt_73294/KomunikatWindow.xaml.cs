using System.Windows;
using System.Windows.Media;

namespace projekt_73294
{
    public partial class KomunikatWindow : Window
    {
        public KomunikatWindow(string tytul, string tresc, bool czyPotwierdzenie = false, bool czyUsun = false)
        {
            InitializeComponent();

            TytulText.Text = tytul;
            TrescText.Text = tresc;

            if (czyPotwierdzenie)
            {
                AnulujButton.Visibility = Visibility.Visible;
                OkButton.Content = czyUsun ? "Usuń" : "Tak";
                if (czyUsun)
                    OkButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#8F3D4A"));
            }
            else
            {
                AnulujButton.Visibility = Visibility.Collapsed;
                OkButton.Content = "OK";
            }
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void Anuluj_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        // Pomocnicze metody statyczne (jak MessageBox.Show)
        public static void Pokaz(string tytul, string tresc, Window? owner = null)
        {
            var okno = new KomunikatWindow(tytul, tresc);
            if (owner != null) okno.Owner = owner;
            okno.ShowDialog();
        }

        public static bool Potwierdz(string tytul, string tresc, bool czyUsun = false, Window? owner = null)
        {
            var okno = new KomunikatWindow(tytul, tresc, czyPotwierdzenie: true, czyUsun: czyUsun);
            if (owner != null) okno.Owner = owner;
            return okno.ShowDialog() == true;
        }
    }
}