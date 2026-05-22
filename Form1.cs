using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace navigationcar
{
    public partial class Form1 : Form
    {
        private NavigationFacade _navigation = new NavigationFacade();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            if (String.IsNullOrWhiteSpace(txtFrom.Text))
            {
                errorProvider1.SetError(txtFrom, "Укажите место отправления!");
                return;
            }
            if (String.IsNullOrWhiteSpace(txtTo.Text))
            {
                errorProvider1.SetError(txtTo, "Укажите место прибытия!");
                return;
            }

            try
            {
                lblStatus.Text = "Инициализация подсистем...\n";
                string log = _navigation.StartTrip(txtFrom.Text, txtTo.Text, out double timeNeeded);
                lblStatus.Text += $"{log}\nОжидаемое время в пути: {timeNeeded:F0} мин.\nСчастливого пути!";
                btnStart.Enabled = false;
                btnStop.Enabled = true;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Навигация сорвалась: {ex.Message}", "Сбой оборудования", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Система дала сбой. Попробуйте еще раз.";
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            try
            {
                string log = _navigation.StopTrip();
                lblStatus.Text += $"\n\n{log}\nВы успешно прибыли в пункт назначения.";
                btnStart.Enabled = true;
                btnStop.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось штатно отключить систему: {ex.Message}");
            }
        }
    }
}
