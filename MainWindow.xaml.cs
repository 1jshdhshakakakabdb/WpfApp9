using System;
using System.Collections.Generic;
using System.Windows;

namespace WpfApp9
{
    public partial class MainWindow : Window
    {
        private readonly List<Kurs> _kursy = new();
        private readonly Kupon _kupon = new();

        public MainWindow()
        {
            InitializeComponent();
            OdświeżWidok();
        }

        private void BtnDodajKurs_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNazwaKursu.Text))
            {
                MessageBox.Show("Podaj nazwę kursu.");
                return;
            }

            if (!decimal.TryParse(txtWartoscKursu.Text.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out decimal wartosc))
            {
                MessageBox.Show("Nieprawidłowa wartość kursu.");
                return;
            }

            var kurs = new Kurs
            {
                Nazwa = txtNazwaKursu.Text,
                Wartosc = wartosc
            };

            _kursy.Add(kurs);
            txtNazwaKursu.Clear();
            txtWartoscKursu.Clear();
            OdświeżWidok();
        }

        private void BtnDodajDoKuponu_Click(object sender, RoutedEventArgs e)
        {
            if (lstKursy.SelectedItem is not Kurs wybrany)
            {
                MessageBox.Show("Wybierz kurs z listy.");
                return;
            }

            if (!decimal.TryParse(txtStawka.Text.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out decimal stawka))
            {
                MessageBox.Show("Nieprawidłowa stawka.");
                return;
            }

            _kupon.Stawka = stawka;
            _kupon.Kursy.Add(wybrany);
            OdświeżWidok();
        }

        private void BtnWyczyscKupon_Click(object sender, RoutedEventArgs e)
        {
            _kupon.Kursy.Clear();
            OdświeżWidok();
        }

        private void OdświeżWidok()
        {
            lstKursy.ItemsSource = null;
            lstKursy.ItemsSource = _kursy;

            lstKupon.ItemsSource = null;
            lstKupon.ItemsSource = _kupon.Kursy;

            txtKursCalkowity.Text = _kupon.KursCalkowity.ToString("0.00");
            txtWygrana.Text = _kupon.PotencjalnaWygrana.ToString("0.00");
        }
    }
}
