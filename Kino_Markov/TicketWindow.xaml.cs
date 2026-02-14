using System;
using System.Windows;
using Kino_Markov.Classes;

namespace Kino_Markov
{
    public partial class TicketWindow : Window
    {
        private string kinoteatr;
        private string film;
        private DateTime time;
        private int price;
        private int afishaId; // Добавьте это поле
        private KinoteatrContext db = new KinoteatrContext();

        // Измените конструктор
        public TicketWindow(string kinoteatr, string film, DateTime time, int price, int afishaId)
        {
            InitializeComponent();
            this.kinoteatr = kinoteatr;
            this.film = film;
            this.time = time;
            this.price = price;
            this.afishaId = afishaId;

            txtKinoteatr.Text = kinoteatr;
            txtFilm.Text = film;
            txtTime.Text = time.ToString("dd.MM.yyyy HH:mm");
            txtPrice.Text = price + " руб.";
        }

        private void btnBuy_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(txtCount.Text, out int count) || count <= 0)
            {
                MessageBox.Show("Введите корректное количество!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int total = price * count;

            try
            {
                // Сохраняем продажу в базу данных
                db.AddSoldTicket(afishaId, count, total);

                MessageBox.Show($"Билеты успешно куплены!\n\n" +
                              $"Кинотеатр: {kinoteatr}\n" +
                              $"Фильм: {film}\n" +
                              $"Время: {time:dd.MM.yyyy HH:mm}\n" +
                              $"Количество: {count}\n" +
                              $"Сумма: {total} руб.",
                    "Покупка", MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при покупке: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}