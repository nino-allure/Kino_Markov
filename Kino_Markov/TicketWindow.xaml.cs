using System;
using System.Windows;

namespace Kino_Markov
{
    public partial class TicketWindow : Window
    {
        private string kinoteatr;
        private string film;
        private DateTime time;
        private int price;

        public TicketWindow(string kinoteatr, string film, DateTime time, int price)
        {
            InitializeComponent();
            this.kinoteatr = kinoteatr;
            this.film = film;
            this.time = time;
            this.price = price;

            txtKinoteatr.Text = kinoteatr;
            txtFilm.Text = film;
            txtTime.Text = time.ToString("dd.MM.yyyy HH:mm");
            txtPrice.Text = price + " руб.";
        }

        private void btnBuy_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtCount.Text, out int count) || count <= 0)
            {
                MessageBox.Show("Введите корректное количество!");
                return;
            }

            int total = price * count;
            MessageBox.Show($"Куплено {count} билет(ов)\nСумма: {total} руб.", "Покупка");

            DialogResult = true;
            Close();
        }
    }
}