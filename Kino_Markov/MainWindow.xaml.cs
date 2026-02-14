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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Kino_Markov.Classes;
using Kino_Markov.Model;

namespace Kino_Markov
{
    public partial class MainWindow : Window
    {
        private KinoteatrContext db = new KinoteatrContext();
        private List<Kinoteatr> allKino = new List<Kinoteatr>();
        private List<Afisha> allAfisha = new List<Afisha>();

        public MainWindow()
        {
            InitializeComponent();
            LoadKino();
            LoadAfisha();
        }

        // ЗАГРУЗКА ДАННЫХ
        private void LoadKino()
        {
            try
            {
                allKino = db.GetKinoteatrs();
                dgKino.ItemsSource = allKino;
                filterAfishaKino.ItemsSource = allKino;
                txtStatus.Text = $"Загружено {allKino.Count} кинотеатров";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void LoadAfisha()
        {
            try
            {
                allAfisha = db.GetAfishas();
                dgAfisha.ItemsSource = allAfisha;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        // КИНОТЕАТРЫ - ДОБАВИТЬ
        private void btnKinoAdd_Click(object sender, RoutedEventArgs e)
        {
            var wnd = new EditWindow("kinoteatr");
            wnd.Owner = this;
            wnd.ShowDialog();

            if (wnd.IsSaved)
            {
                db.AddKinoteatr(wnd.NameValue, wnd.CountZal.Value, wnd.Count.Value);
                LoadKino();
                txtStatus.Text = "Кинотеатр добавлен";
            }
        }

        // КИНОТЕАТРЫ - РЕДАКТИРОВАТЬ
        private void btnKinoEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgKino.SelectedItem == null)
            {
                MessageBox.Show("Выберите кинотеатр!");
                return;
            }

            var k = (Kinoteatr)dgKino.SelectedItem;
            var wnd = new EditWindow("kinoteatr");
            wnd.Owner = this;
            wnd.txtName.Text = k.name;
            wnd.txtCountZal.Text = k.countzal.ToString();
            wnd.txtCount.Text = k.count.ToString();
            wnd.ShowDialog();

            if (wnd.IsSaved)
            {
                db.UpdateKinoteatr(k.id, wnd.NameValue, wnd.CountZal.Value, wnd.Count.Value);
                LoadKino();
                LoadAfisha();
                txtStatus.Text = "Кинотеатр изменен";
            }
        }

        // КИНОТЕАТРЫ - УДАЛИТЬ
        private void btnKinoDel_Click(object sender, RoutedEventArgs e)
        {
            if (dgKino.SelectedItem == null)
            {
                MessageBox.Show("Выберите кинотеатр!");
                return;
            }

            var k = (Kinoteatr)dgKino.SelectedItem;
            if (MessageBox.Show($"Удалить {k.name}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                db.DeleteKinoteatr(k.id);
                LoadKino();
                LoadAfisha();
                txtStatus.Text = "Кинотеатр удален";
            }
        }

        // КИНОТЕАТРЫ - ОБНОВИТЬ
        private void btnKinoRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadKino();
        }

        // АФИША - ДОБАВИТЬ
        private void btnAfishaAdd_Click(object sender, RoutedEventArgs e)
        {
            if (allKino.Count == 0)
            {
                MessageBox.Show("Сначала добавьте кинотеатры!");
                return;
            }

            var wnd = new EditWindow("afisha", allKino);
            wnd.Owner = this;
            wnd.dpDate.SelectedDate = DateTime.Now;
            wnd.ShowDialog();

            if (wnd.IsSaved)
            {
                db.AddAfisha(wnd.KinoteatrId.Value, wnd.NameValue, wnd.TimeValue.Value, wnd.Price.Value);
                LoadAfisha();
                txtStatus.Text = "Сеанс добавлен";
            }
        }

        // АФИША - РЕДАКТИРОВАТЬ
        private void btnAfishaEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgAfisha.SelectedItem == null)
            {
                MessageBox.Show("Выберите сеанс!");
                return;
            }

            var a = (Afisha)dgAfisha.SelectedItem;
            var wnd = new EditWindow("afisha", allKino);
            wnd.Owner = this;
            wnd.txtName.Text = a.name;
            wnd.cmbKinoteatr.SelectedValue = a.idkinoteatr;
            wnd.dpDate.SelectedDate = a.time;
            wnd.txtTime.Text = a.time.ToString("HH:mm");
            wnd.txtPrice.Text = a.price.ToString();
            wnd.ShowDialog();

            if (wnd.IsSaved)
            {
                db.UpdateAfisha(a.id, wnd.KinoteatrId.Value, wnd.NameValue, wnd.TimeValue.Value, wnd.Price.Value);
                LoadAfisha();
                txtStatus.Text = "Сеанс изменен";
            }
        }

        // АФИША - УДАЛИТЬ
        private void btnAfishaDel_Click(object sender, RoutedEventArgs e)
        {
            if (dgAfisha.SelectedItem == null)
            {
                MessageBox.Show("Выберите сеанс!");
                return;
            }

            var a = (Afisha)dgAfisha.SelectedItem;
            if (MessageBox.Show($"Удалить сеанс {a.name}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                db.DeleteAfisha(a.id);
                LoadAfisha();
                txtStatus.Text = "Сеанс удален";
            }
        }

        // АФИША - ОБНОВИТЬ
        private void btnAfishaRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadAfisha();
        }

        // КУПИТЬ БИЛЕТ
        private void btnBuyTicket_Click(object sender, RoutedEventArgs e)
        {
            if (dgAfisha.SelectedItem == null)
            {
                MessageBox.Show("Выберите сеанс!");
                return;
            }

            Afisha a = (Afisha)dgAfisha.SelectedItem;
            TicketWindow wnd = new TicketWindow(a.KinoteatrName, a.name, a.time, a.price, a.id);
            wnd.Owner = this;
            wnd.ShowDialog();

            // После покупки можно обновить статистику, если нужно
        }

        // ФИЛЬТР КИНОТЕАТРОВ
        private void btnFilterKino_Click(object sender, RoutedEventArgs e)
        {
            var filtered = allKino.AsEnumerable();

            if (!string.IsNullOrEmpty(filterKinoName.Text))
                filtered = filtered.Where(x => x.name.ToLower().Contains(filterKinoName.Text.ToLower()));

            if (int.TryParse(filterKinoZalFrom.Text, out int zalFrom))
                filtered = filtered.Where(x => x.countzal >= zalFrom);

            if (int.TryParse(filterKinoZalTo.Text, out int zalTo))
                filtered = filtered.Where(x => x.countzal <= zalTo);

            if (int.TryParse(filterKinoMestFrom.Text, out int mestFrom))
                filtered = filtered.Where(x => x.count >= mestFrom);

            if (int.TryParse(filterKinoMestTo.Text, out int mestTo))
                filtered = filtered.Where(x => x.count <= mestTo);

            dgKino.ItemsSource = filtered.ToList();
            txtStatus.Text = $"Найдено {filtered.Count()} кинотеатров";
        }

        // СБРОС ФИЛЬТРА КИНОТЕАТРОВ
        private void btnClearFilterKino_Click(object sender, RoutedEventArgs e)
        {
            filterKinoName.Text = "";
            filterKinoZalFrom.Text = "";
            filterKinoZalTo.Text = "";
            filterKinoMestFrom.Text = "";
            filterKinoMestTo.Text = "";
            dgKino.ItemsSource = allKino;
            txtStatus.Text = "Фильтр сброшен";
        }

        // ФИЛЬТР АФИШИ
        private void btnFilterAfisha_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int? idKino = filterAfishaKino.SelectedValue as int?;
                string film = filterAfishaFilm.Text;
                DateTime? dateFrom = filterAfishaDateFrom.SelectedDate;
                DateTime? dateTo = filterAfishaDateTo.SelectedDate;

                int? priceFrom = null;
                int? priceTo = null;

                if (!string.IsNullOrEmpty(filterAfishaPriceFrom.Text) &&
                    int.TryParse(filterAfishaPriceFrom.Text, out int pFrom))
                    priceFrom = pFrom;

                if (!string.IsNullOrEmpty(filterAfishaPriceTo.Text) &&
                    int.TryParse(filterAfishaPriceTo.Text, out int pTo))
                    priceTo = pTo;

                var filtered = db.FilterAfisha(idKino, film, dateFrom, dateTo, priceFrom, priceTo);
                dgAfisha.ItemsSource = filtered;
                txtStatus.Text = $"Найдено {filtered.Count} сеансов";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}");
            }
        }

        // СБРОС ФИЛЬТРА АФИШИ
        private void btnClearFilterAfisha_Click(object sender, RoutedEventArgs e)
        {
            filterAfishaKino.SelectedIndex = -1;
            filterAfishaFilm.Text = "";
            filterAfishaDateFrom.SelectedDate = null;
            filterAfishaDateTo.SelectedDate = null;
            filterAfishaPriceFrom.Text = "";
            filterAfishaPriceTo.Text = "";
            dgAfisha.ItemsSource = allAfisha;
            txtStatus.Text = "Фильтр сброшен";
        }
    }
}