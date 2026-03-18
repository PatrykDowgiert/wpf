using System;
using System.Windows;

namespace inf03_widok
{
    public partial class MainWindow : Window
    {
        private string wygenerowaneHaslo = "";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnGeneruj_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtIleZnakow.Text, out int ileZnakow) || ileZnakow <= 0) return;

            string maleLitery = "abcdefghijklmnopqrstuvwxyz";
            string wielkieLitery = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string cyfry = "0123456789";
            string znakiSpecjalne = "!@#$%^&*()_+-=";

            char[] hasloTablica = new char[ileZnakow];
            Random random = new Random();

            // Wypełnienie małymi literami
            for (int i = 0; i < ileZnakow; i++)
            {
                hasloTablica[i] = maleLitery[random.Next(maleLitery.Length)];
            }

            // Uproszczone wstawianie znaków specjalnych zgodnie z arkuszem
            if (chkMaleWielkie.IsChecked == true && ileZnakow > 2)
                hasloTablica[2] = wielkieLitery[random.Next(wielkieLitery.Length)];

            if (chkCyfry.IsChecked == true && ileZnakow > 0)
                hasloTablica[0] = cyfry[random.Next(cyfry.Length)];

            if (chkZnakiSpecjalne.IsChecked == true && ileZnakow > 1)
                hasloTablica[1] = znakiSpecjalne[random.Next(znakiSpecjalne.Length)];

            wygenerowaneHaslo = new string(hasloTablica);
            MessageBox.Show(wygenerowaneHaslo, "Hasło");
        }

        private void btnZatwierdz_Click(object sender, RoutedEventArgs e)
        {
            string imie = txtImie.Text;
            string nazwisko = txtNazwisko.Text;
            string stanowisko = cmbStanowisko.Text;

            MessageBox.Show($"Dane pracownika: {imie} {nazwisko} {stanowisko} Hasło: {wygenerowaneHaslo}", "Dane pracownika");
        }
    }
}