using System;
using System.Collections.Generic;
using System.Windows;
using Kino_Markov.Model;

namespace Kino_Markov
{
    public partial class EditWindow : Window
    {
        public bool IsSaved = false;
        public string NameValue { get; set; }
        public int? KinoteatrId { get; set; }
        public int? CountZal { get; set; }
        public int? Count { get; set; }
        public DateTime? TimeValue { get; set; }
        public int? Price { get; set; }

        public EditWindow(string mode, List<Kinoteatr> kinoteatrs = null)
        {
            InitializeComponent();

            if (mode == "kinoteatr")
            {
                Title = "Кинотеатр";
                lblKinoteatr.Visibility = Visibility.Collapsed;
                cmbKinoteatr.Visibility = Visibility.Collapsed;
                lblTime.Visibility = Visibility.Collapsed;
                dpDate.Visibility = Visibility.Collapsed;
                txtTime.Visibility = Visibility.Collapsed;
                lblPrice.Visibility = Visibility.Collapsed;
                txtPrice.Visibility = Visibility.Collapsed;
            }
            else
            {
                Title = "Афиша";
                lblZal.Visibility = Visibility.Collapsed;
                txtCountZal.Visibility = Visibility.Collapsed;
                lblMesta.Visibility = Visibility.Collapsed;
                txtCount.Visibility = Visibility.Collapsed;

                if (kinoteatrs != null)
                {
                    cmbKinoteatr.ItemsSource = kinoteatrs;
                    cmbKinoteatr.DisplayMemberPath = "name";
                    cmbKinoteatr.SelectedValuePath = "id";
                }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (lblZal.Visibility == Visibility.Visible)
            {
                if (string.IsNullOrEmpty(txtName.Text) ||
                    string.IsNullOrEmpty(txtCountZal.Text) ||
                    string.IsNullOrEmpty(txtCount.Text))
                {
                    MessageBox.Show("Заполните все поля!");
                    return;
                }

                if (!int.TryParse(txtCountZal.Text, out int zal) || !int.TryParse(txtCount.Text, out int mest))
                {
                    MessageBox.Show("Введите числа!");
                    return;
                }

                NameValue = txtName.Text;
                CountZal = zal;
                Count = mest;
            }
            else
            {
                if (string.IsNullOrEmpty(txtName.Text) ||
                    cmbKinoteatr.SelectedItem == null ||
                    dpDate.SelectedDate == null ||
                    string.IsNullOrEmpty(txtPrice.Text))
                {
                    MessageBox.Show("Заполните все поля!");
                    return;
                }

                if (!int.TryParse(txtPrice.Text, out int price))
                {
                    MessageBox.Show("Введите число!");
                    return;
                }

                string[] timeParts = txtTime.Text.Split(':');
                int hour = 12, minute = 0;
                if (timeParts.Length == 2)
                {
                    int.TryParse(timeParts[0], out hour);
                    int.TryParse(timeParts[1], out minute);
                }

                NameValue = txtName.Text;
                KinoteatrId = ((Kinoteatr)cmbKinoteatr.SelectedItem).id;
                TimeValue = dpDate.SelectedDate.Value.Date + new TimeSpan(hour, minute, 0);
                Price = price;
            }

            IsSaved = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}