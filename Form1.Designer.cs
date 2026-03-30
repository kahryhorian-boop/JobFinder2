namespace JobFinder2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.labelName = new System.Windows.Forms.Label();
            this.labelSurname = new System.Windows.Forms.Label();
            this.labelDob = new System.Windows.Forms.Label();
            this.labelMonth = new System.Windows.Forms.Label();
            this.labelCity = new System.Windows.Forms.Label();
            this.labelGender = new System.Windows.Forms.Label();
            this.labelGroup = new System.Windows.Forms.Label();
            this.labelCourse = new System.Windows.Forms.Label();

            this.textBoxName = new System.Windows.Forms.TextBox();
            this.textBoxSurname = new System.Windows.Forms.TextBox();
            this.textBoxDob = new System.Windows.Forms.TextBox();
            this.comboMonth = new System.Windows.Forms.ComboBox();
            this.comboCity = new System.Windows.Forms.ComboBox();

            this.radioMale = new System.Windows.Forms.RadioButton();
            this.radioFemale = new System.Windows.Forms.RadioButton();

            this.textBoxGroup = new System.Windows.Forms.TextBox();
            this.textBoxCourse = new System.Windows.Forms.TextBox();

            this.buttonOK = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            this.textBoxOutput = new System.Windows.Forms.TextBox();

            this.SuspendLayout();

            // LABELS
            this.labelName.Text = "Ім’я:";
            this.labelName.Location = new System.Drawing.Point(30, 30);

            this.labelSurname.Text = "Прізвище:";
            this.labelSurname.Location = new System.Drawing.Point(30, 70);

            this.labelDob.Text = "Дата (ДД.ММ.РРРР):";
            this.labelDob.Location = new System.Drawing.Point(30, 110);

            this.labelMonth.Text = "Місяць народження:";
            this.labelMonth.Location = new System.Drawing.Point(30, 150);

            this.labelCity.Text = "Місто народження:";
            this.labelCity.Location = new System.Drawing.Point(30, 190);

            this.labelGender.Text = "Стать:";
            this.labelGender.Location = new System.Drawing.Point(30, 230);

            this.labelGroup.Text = "Група:";
            this.labelGroup.Location = new System.Drawing.Point(30, 270);

            this.labelCourse.Text = "Курс:";
            this.labelCourse.Location = new System.Drawing.Point(30, 310);

            // TEXTBOXES
            this.textBoxName.Location = new System.Drawing.Point(220, 30);
            this.textBoxSurname.Location = new System.Drawing.Point(220, 70);
            this.textBoxDob.Location = new System.Drawing.Point(220, 110);

            this.textBoxGroup.Location = new System.Drawing.Point(220, 270);
            this.textBoxCourse.Location = new System.Drawing.Point(220, 310);

            // COMBOBOX MONTH
            this.comboMonth.Location = new System.Drawing.Point(220, 150);
            this.comboMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboMonth.Items.AddRange(new object[] {
                "Січень","Лютий","Березень","Квітень","Травень","Червень",
                "Липень","Серпень","Вересень","Жовтень","Листопад","Грудень"
            });
            this.comboMonth.SelectedIndex = 0;

            // COMBOBOX CITY
            this.comboCity.Location = new System.Drawing.Point(220, 190);
            this.comboCity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboCity.Items.AddRange(new object[] {
                "Дніпро","Київ","Львів","Одеса","Харків","Запоріжжя",
                "Миколаїв","Тернопіль","Полтава","Черкаси"
            });
            this.comboCity.SelectedIndex = 0;

            // RADIOBUTTONS
            this.radioMale.Text = "Чоловіча";
            this.radioMale.Location = new System.Drawing.Point(220, 230);

            this.radioFemale.Text = "Жіноча";
            this.radioFemale.Location = new System.Drawing.Point(320, 230);

            // BUTTONS
            this.buttonOK.Text = "OK";
            this.buttonOK.Location = new System.Drawing.Point(50, 360);
            this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);

            this.buttonClose.Text = "Закрити";
            this.buttonClose.Location = new System.Drawing.Point(150, 360);
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);

            // OUTPUT
            this.textBoxOutput.Location = new System.Drawing.Point(30, 410);
            this.textBoxOutput.Multiline = true;
            this.textBoxOutput.Size = new System.Drawing.Size(380, 150);

            // FORM
            this.ClientSize = new System.Drawing.Size(450, 600);
            this.Controls.Add(this.labelName);
            this.Controls.Add(this.labelSurname);
            this.Controls.Add(this.labelDob);
            this.Controls.Add(this.labelMonth);
            this.Controls.Add(this.labelCity);
            this.Controls.Add(this.labelGender);
            this.Controls.Add(this.labelGroup);
            this.Controls.Add(this.labelCourse);

            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.textBoxSurname);
            this.Controls.Add(this.textBoxDob);

            this.Controls.Add(this.comboMonth);
            this.Controls.Add(this.comboCity);

            this.Controls.Add(this.radioMale);
            this.Controls.Add(this.radioFemale);

            this.Controls.Add(this.textBoxGroup);
            this.Controls.Add(this.textBoxCourse);

            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.textBoxOutput);

            this.Text = "Форма реєстрації";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Label labelSurname;
        private System.Windows.Forms.Label labelDob;
        private System.Windows.Forms.Label labelMonth;
        private System.Windows.Forms.Label labelCity;
        private System.Windows.Forms.Label labelGender;
        private System.Windows.Forms.Label labelGroup;
        private System.Windows.Forms.Label labelCourse;

        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.TextBox textBoxSurname;
        private System.Windows.Forms.TextBox textBoxDob;

        private System.Windows.Forms.ComboBox comboMonth;
        private System.Windows.Forms.ComboBox comboCity;

        private System.Windows.Forms.RadioButton radioMale;
        private System.Windows.Forms.RadioButton radioFemale;

        private System.Windows.Forms.TextBox textBoxGroup;
        private System.Windows.Forms.TextBox textBoxCourse;

        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.TextBox textBoxOutput;
    }
}