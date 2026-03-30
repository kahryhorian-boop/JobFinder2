using System;
using System.Windows.Forms;

namespace JobFinder2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            string name = textBoxName.Text.Trim();
            string surname = textBoxSurname.Text.Trim();
            string dobText = textBoxDob.Text.Trim();
            string month = comboMonth.SelectedItem.ToString();
            string city = comboCity.SelectedItem.ToString();
            string group = textBoxGroup.Text.Trim();
            string courseText = textBoxCourse.Text.Trim();

            // Стать
            string gender =
                radioMale.Checked ? "Чоловіча" :
                radioFemale.Checked ? "Жіноча" :
                "Не вказано";

            // Перевірка дати
            if (!DateTime.TryParseExact(
                dobText, "dd.MM.yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime dob))
            {
                MessageBox.Show("Дата має бути у форматі ДД.ММ.РРРР!");
                return;
            }

            // Перевірка курсу
            if (!int.TryParse(courseText, out int course) || course < 1 || course > 6)
            {
                MessageBox.Show("Курс має бути числом від 1 до 6!");
                return;
            }

            // Перевірка полів
            if (string.IsNullOrEmpty(name) ||
                string.IsNullOrEmpty(surname) ||
                string.IsNullOrEmpty(group))
            {
                MessageBox.Show("Заповніть усі поля!");
                return;
            }

            // ВИВІД
            textBoxOutput.Text =
                $"Ім’я: {name}\r\n" +
                $"Прізвище: {surname}\r\n" +
                $"Дата народження: {dob:dd.MM.yyyy}\r\n" +
                $"Місяць народження: {month}\r\n" +
                $"Місто народження: {city}\r\n" +
                $"Стать: {gender}\r\n" +
                $"Група: {group}\r\n" +
                $"Курс: {course}";
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}