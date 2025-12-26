using System;
using System.Data;
using System.Windows.Forms;

namespace formMain_NT
{
    public partial class FormAddEditTrip_NT : Form
    {
        public DataRow ResultRow_NT { get; private set; }
        private readonly bool isEditMode_NT;

        public FormAddEditTrip_NT(DataTable table_NT, DataRow editRow_NT = null)
        {
            InitializeComponent();
            ConfigureNumericControls_NT();

            if (editRow_NT == null)
            {
                isEditMode_NT = false;
                ResultRow_NT = table_NT.NewRow();
                Text = "Добавление записи";
                buttonSave_NT.Text = "Сохранить";
            }
            else
            {
                isEditMode_NT = true;
                ResultRow_NT = editRow_NT;
                Text = "Редактирование записи";
                buttonSave_NT.Text = "Изменить";
                LoadRowToControls_NT(editRow_NT);
            }
        }

        // 🔧 НАСТРОЙКА ДИАПАЗОНОВ
        private void ConfigureNumericControls_NT()
        {
            numericSpeed_NT.Minimum = 0;
            numericSpeed_NT.Maximum = 200;

            numericCapacity_NT.Minimum = 0;
            numericCapacity_NT.Maximum = 100000;

            numericExperience_NT.Minimum = 0;
            numericExperience_NT.Maximum = 60;

            numericSalary_NT.Minimum = 0;
            numericSalary_NT.Maximum = 1_000_000;

            numericDistance_NT.Minimum = 0;
            numericDistance_NT.Maximum = 1_000_000;

            numericFuel_NT.Minimum = 0;
            numericFuel_NT.Maximum = 10_000;

            numericWeight_NT.Minimum = 0;
            numericWeight_NT.Maximum = 100_000;
        }

        private void LoadRowToControls_NT(DataRow row)
        {
            textBoxNumber_NT.Text = row["НомерАвто"].ToString();
            textBoxBrand_NT.Text = row["Марка"].ToString();
            textBoxState_NT.Text = row["Состояние"].ToString();
            textBoxLocation_NT.Text = row["Местонахождение"].ToString();

            numericSpeed_NT.Value = Convert.ToDecimal(row["СредняяСкорость"]);
            numericCapacity_NT.Value = Convert.ToDecimal(row["Грузоподъемность"]);

            textBoxDriverId_NT.Text = row["ТабНомерВодителя"].ToString();
            textBoxLastName_NT.Text = row["Фамилия"].ToString();
            textBoxFirstName_NT.Text = row["Имя"].ToString();
            textBoxMiddleName_NT.Text = row["Отчество"].ToString();

            dateBirth_NT.Value = Convert.ToDateTime(row["ДатаРождения"]);
            numericExperience_NT.Value = Convert.ToDecimal(row["Стаж"]);
            numericSalary_NT.Value = Convert.ToDecimal(row["Оклад"]);

            dateDeparture_NT.Value = Convert.ToDateTime(row["ДатаВыезда"]);
            dateArrival_NT.Value = Convert.ToDateTime(row["ДатаПрибытия"]);

            textBoxDestination_NT.Text = row["ПунктНазначения"].ToString();
            numericDistance_NT.Value = Convert.ToDecimal(row["Расстояние"]);
            numericFuel_NT.Value = Convert.ToDecimal(row["РасходТоплива"]);
            numericWeight_NT.Value = Convert.ToDecimal(row["МассаГруза"]);
        }

        private void buttonSave_NT_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs_NT())
                return;

            FillRowFromControls_NT(ResultRow_NT);
            DialogResult = DialogResult.OK;
            Close();
        }

        private bool ValidateInputs_NT()
        {
            foreach (Control c in Controls)
            {
                if (c is TextBox tb && string.IsNullOrWhiteSpace(tb.Text))
                {
                    MessageBox.Show("Заполните все текстовые поля");
                    tb.Focus();
                    return false;
                }
            }

            if (dateArrival_NT.Value < dateDeparture_NT.Value)
            {
                MessageBox.Show("Дата прибытия не может быть раньше даты выезда");
                return false;
            }

            return true;
        }

        private void FillRowFromControls_NT(DataRow row)
        {
            row["НомерАвто"] = textBoxNumber_NT.Text;
            row["Марка"] = textBoxBrand_NT.Text;
            row["Состояние"] = textBoxState_NT.Text;
            row["Местонахождение"] = textBoxLocation_NT.Text;
            row["СредняяСкорость"] = numericSpeed_NT.Value;
            row["Грузоподъемность"] = numericCapacity_NT.Value;

            row["ТабНомерВодителя"] = textBoxDriverId_NT.Text;
            row["Фамилия"] = textBoxLastName_NT.Text;
            row["Имя"] = textBoxFirstName_NT.Text;
            row["Отчество"] = textBoxMiddleName_NT.Text;
            row["ДатаРождения"] = dateBirth_NT.Value;
            row["Стаж"] = numericExperience_NT.Value;
            row["Оклад"] = numericSalary_NT.Value;

            row["ДатаВыезда"] = dateDeparture_NT.Value;
            row["ДатаПрибытия"] = dateArrival_NT.Value;
            row["ПунктНазначения"] = textBoxDestination_NT.Text;
            row["Расстояние"] = numericDistance_NT.Value;
            row["РасходТоплива"] = numericFuel_NT.Value;
            row["МассаГруза"] = numericWeight_NT.Value;
        }

        private void buttonCancel_NT_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
