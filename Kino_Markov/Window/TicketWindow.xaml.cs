using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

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
            txtPrice.Text = price.ToString() + " руб.";
        }

        private void btnBuy_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtCount.Text, out int count) || count <= 0)
            {
                MessageBox.Show("Введите корректное количество билетов!");
                return;
            }

            int total = price * count;
            MessageBox.Show($"Билеты куплены!\nКинотеатр: {kinoteatr}\nФильм: {film}\nВремя: {time}\nКоличество: {count}\nСумма: {total} руб.",
                "Покупка", MessageBoxButton.OK, MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }
    }
}
