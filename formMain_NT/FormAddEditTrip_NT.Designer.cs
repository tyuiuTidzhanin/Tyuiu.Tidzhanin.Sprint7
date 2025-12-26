namespace formMain_NT
{
    partial class FormAddEditTrip_NT
    {
        private System.ComponentModel.IContainer components = null;

        private Button buttonSave_NT;
        private Button buttonCancel_NT;

        private TextBox textBoxNumber_NT;
        private TextBox textBoxBrand_NT;
        private TextBox textBoxState_NT;
        private TextBox textBoxLocation_NT;

        private NumericUpDown numericSpeed_NT;
        private NumericUpDown numericCapacity_NT;

        private TextBox textBoxDriverId_NT;
        private TextBox textBoxLastName_NT;
        private TextBox textBoxFirstName_NT;
        private TextBox textBoxMiddleName_NT;

        private DateTimePicker dateBirth_NT;
        private NumericUpDown numericExperience_NT;
        private NumericUpDown numericSalary_NT;

        private DateTimePicker dateDeparture_NT;
        private DateTimePicker dateArrival_NT;
        private TextBox textBoxDestination_NT;

        private NumericUpDown numericDistance_NT;
        private NumericUpDown numericFuel_NT;
        private NumericUpDown numericWeight_NT;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.buttonSave_NT = new Button();
            this.buttonCancel_NT = new Button();

            this.textBoxNumber_NT = new TextBox();
            this.textBoxBrand_NT = new TextBox();
            this.textBoxState_NT = new TextBox();
            this.textBoxLocation_NT = new TextBox();

            this.numericSpeed_NT = new NumericUpDown();
            this.numericCapacity_NT = new NumericUpDown();

            this.textBoxDriverId_NT = new TextBox();
            this.textBoxLastName_NT = new TextBox();
            this.textBoxFirstName_NT = new TextBox();
            this.textBoxMiddleName_NT = new TextBox();

            this.dateBirth_NT = new DateTimePicker();
            this.numericExperience_NT = new NumericUpDown();
            this.numericSalary_NT = new NumericUpDown();

            this.dateDeparture_NT = new DateTimePicker();
            this.dateArrival_NT = new DateTimePicker();
            this.textBoxDestination_NT = new TextBox();

            this.numericDistance_NT = new NumericUpDown();
            this.numericFuel_NT = new NumericUpDown();
            this.numericWeight_NT = new NumericUpDown();

            int y = 10;
            int dy = 28;

            void Add(Control c, string text)
            {
                Label l = new Label();
                l.Text = text;
                l.Left = 10;
                l.Top = y + 4;
                l.Width = 180;
                c.Left = 200;
                c.Top = y;
                c.Width = 200;
                this.Controls.Add(l);
                this.Controls.Add(c);
                y += dy;
            }

            Add(textBoxNumber_NT, "Номер авто");
            Add(textBoxBrand_NT, "Марка");
            Add(textBoxState_NT, "Состояние");
            Add(textBoxLocation_NT, "Местонахождение");
            Add(numericSpeed_NT, "Средняя скорость");
            Add(numericCapacity_NT, "Грузоподъемность");

            Add(textBoxDriverId_NT, "Табельный номер");
            Add(textBoxLastName_NT, "Фамилия");
            Add(textBoxFirstName_NT, "Имя");
            Add(textBoxMiddleName_NT, "Отчество");
            Add(dateBirth_NT, "Дата рождения");
            Add(numericExperience_NT, "Стаж");
            Add(numericSalary_NT, "Оклад");

            Add(dateDeparture_NT, "Дата выезда");
            Add(dateArrival_NT, "Дата прибытия");
            Add(textBoxDestination_NT, "Пункт назначения");
            Add(numericDistance_NT, "Расстояние");
            Add(numericFuel_NT, "Расход топлива");
            Add(numericWeight_NT, "Масса груза");

            buttonSave_NT.Text = "Сохранить";
            buttonSave_NT.Left = 200;
            buttonSave_NT.Top = y + 10;
            buttonSave_NT.Click += buttonSave_NT_Click;

            buttonCancel_NT.Text = "Отмена";
            buttonCancel_NT.Left = 310;
            buttonCancel_NT.Top = y + 10;
            buttonCancel_NT.Click += buttonCancel_NT_Click;

            this.Controls.Add(buttonSave_NT);
            this.Controls.Add(buttonCancel_NT);

            this.ClientSize = new System.Drawing.Size(450, y + 60);
            this.StartPosition = FormStartPosition.CenterParent;
        }
    }
}
