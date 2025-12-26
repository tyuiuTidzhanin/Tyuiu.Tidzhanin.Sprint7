using formMain_NT_Lib;
using System;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace formMain_NT
{
    public partial class FormMain : Form
    {
        private readonly DataService_NT dataService_NT = new DataService_NT();
        private DataTable tripsTable_NT;

        private const string CsvPath_NT =
            @"C:\tidzhanin\Tyuiu.Tidzhanin.Sprint7\Trips.csv";

        public FormMain()
        {
            InitializeComponent();
            LoadData_NT();
        }

        private void LoadData_NT()
        {
            tripsTable_NT = dataService_NT.LoadTripsFromCsv_NT(CsvPath_NT);
            dataGridViewTrips_NT.DataSource = tripsTable_NT;
        }

        private void textBoxSearchBrand_NT_TextChanged(object sender, EventArgs e)
        {
            if (tripsTable_NT == null) return;

            string filter = textBoxSearchBrand_NT.Text.Replace("'", "''");

            tripsTable_NT.DefaultView.RowFilter =
                string.IsNullOrWhiteSpace(filter)
                    ? ""
                    : $"Марка LIKE '%{filter}%'";
        }

        private void buttonResetSearch_NT_Click(object sender, EventArgs e)
        {
            textBoxSearchBrand_NT.Clear();
            tripsTable_NT.DefaultView.RowFilter = "";
        }

        private void menuExit_NT_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void menuInfo_NT_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Автотранспортное предприятие\nНгаргондо Тиджани\r\n\nВерсия 1.0",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void menuManual_NT_Click(object sender, EventArgs e)
        {
            string manualText_NT =
        @"РУКОВОДСТВО ПОЛЬЗОВАТЕЛЯ

Программа предназначена для работы с данными
автотранспортного предприятия.

ОСНОВНЫЕ ВОЗМОЖНОСТИ:

1. Просмотр данных
После запуска программы все данные автоматически
загружаются из CSV-файла и отображаются в таблице.

2. Поиск по марке автомобиля
В верхней части окна есть поле «Поиск по марке».
При вводе текста таблица автоматически фильтруется.
Кнопка «Сброс» очищает поиск.

3. Добавление записи
Меню: Инструменты → Добавить
Открывается форма ввода данных.
Все поля обязательны для заполнения.

4. Изменение записи
Меню: Инструменты → Изменить
Перед изменением необходимо выбрать строку в таблице.

5. Удаление записи
Меню: Инструменты → Удалить
Требуется подтверждение пользователя.
Запись удаляется также из CSV-файла.

6. Статистика
Меню: Статистика
Отображается количество записей и основные показатели:
скорость, грузоподъёмность, стаж, расстояние,
расход топлива, масса груза.
Статистику можно сохранить в файл.

7. График
Меню: Инструменты → График
Строится гистограмма по стажу водителей.

8. Экспорт CSV
Меню: Экспорт CSV
Позволяет сохранить текущую таблицу в новый CSV-файл.

9. Выход
Меню: Главная → Выход
Закрывает приложение.

Программа разработана в учебных целях.";

            MessageBox.Show(
                manualText_NT,
                "Руководство пользователя",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }


        private void menuAdd_NT_Click(object sender, EventArgs e)
        {
            var form = new FormAddEditTrip_NT(tripsTable_NT);

            if (form.ShowDialog() == DialogResult.OK)
            {
                tripsTable_NT.Rows.Add(form.ResultRow_NT);
                dataService_NT.SaveTripsToCsv_NT(CsvPath_NT, tripsTable_NT);
            }
        }
        private void menuEdit_NT_Click(object sender, EventArgs e)
        {
            if (dataGridViewTrips_NT.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись");
                return;
            }

            DataRow row = ((DataRowView)dataGridViewTrips_NT.CurrentRow.DataBoundItem).Row;

            var form = new FormAddEditTrip_NT(tripsTable_NT, row);

            if (form.ShowDialog() == DialogResult.OK)
            {
                dataService_NT.SaveTripsToCsv_NT(CsvPath_NT, tripsTable_NT);
            }
        }

        private void menuExport_NT_Click(object sender, EventArgs e)
{
    if (tripsTable_NT == null || tripsTable_NT.Rows.Count == 0)
    {
        MessageBox.Show(
            "Нет данных для экспорта",
            "Экспорт CSV",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
        return;
    }

    using SaveFileDialog saveDialog_NT = new SaveFileDialog
    {
        Filter = "CSV files (*.csv)|*.csv",
        Title = "Экспорт данных в CSV",
        FileName = "Trips_Export.csv"
    };

    if (saveDialog_NT.ShowDialog() != DialogResult.OK)
        return;

    try
    {
        ExportToCsv_NT(
            tripsTable_NT.DefaultView.ToTable(),
            saveDialog_NT.FileName);

        MessageBox.Show(
            "Экспорт успешно завершён",
            "Экспорт CSV",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
    catch (Exception ex)
    {
        MessageBox.Show(
            $"Ошибка экспорта:\n{ex.Message}",
            "Ошибка",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
        private void menuStats_NT_Click(object sender, EventArgs e)
        {
            if (tripsTable_NT == null || tripsTable_NT.Rows.Count == 0)
            {
                MessageBox.Show("Таблица пуста", "Статистика");
                return;
            }

            var rows = tripsTable_NT.AsEnumerable();

            int count = rows.Count();

            double maxSpeed = rows.Max(r => r.Field<double>("СредняяСкорость"));
            double minSpeed = rows.Min(r => r.Field<double>("СредняяСкорость"));

            double maxLoad = rows.Max(r => r.Field<double>("Грузоподъемность"));
            double minLoad = rows.Min(r => r.Field<double>("Грузоподъемность"));

            int maxExperience = rows.Max(r => r.Field<int>("Стаж"));
            int minExperience = rows.Min(r => r.Field<int>("Стаж"));

            double maxDistance = rows.Max(r => r.Field<double>("Расстояние"));
            double minDistance = rows.Min(r => r.Field<double>("Расстояние"));

            double maxFuel = rows.Max(r => r.Field<double>("РасходТоплива"));
            double minFuel = rows.Min(r => r.Field<double>("РасходТоплива"));

            double maxCargo = rows.Max(r => r.Field<double>("МассаГруза"));
            double minCargo = rows.Min(r => r.Field<double>("МассаГруза"));

            StringBuilder statText_NT = new StringBuilder();
            statText_NT.AppendLine("СТАТИСТИКА АТП");
            statText_NT.AppendLine($"Количество записей: {count}");
            statText_NT.AppendLine();
            statText_NT.AppendLine($"Средняя скорость: max = {maxSpeed}, min = {minSpeed}");
            statText_NT.AppendLine($"Грузоподъемность: max = {maxLoad}, min = {minLoad}");
            statText_NT.AppendLine($"Стаж водителей: max = {maxExperience}, min = {minExperience}");
            statText_NT.AppendLine($"Расстояние: max = {maxDistance}, min = {minDistance}");
            statText_NT.AppendLine($"Расход топлива: max = {maxFuel}, min = {minFuel}");
            statText_NT.AppendLine($"Масса груза: max = {maxCargo}, min = {minCargo}");
            statText_NT.AppendLine();
            statText_NT.AppendLine("Сохранить статистику?");

            DialogResult result = MessageBox.Show(
                statText_NT.ToString(),
                "Статистика",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (result == DialogResult.Yes)
            {
                SaveStatisticsToFile_NT(statText_NT.ToString());
            }
        }

        private void SaveStatisticsToFile_NT(string text)
        {
            using SaveFileDialog saveDialog_NT = new SaveFileDialog();
            saveDialog_NT.Filter = "Текстовый файл (*.txt)|*.txt";
            saveDialog_NT.Title = "Сохранить статистику";

            if (saveDialog_NT.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(saveDialog_NT.FileName, text, Encoding.UTF8);
                MessageBox.Show("Статистика успешно сохранена", "Готово");
            }
        }
        private void menuChart_NT_Click(object sender, EventArgs e)
        {
            if (tripsTable_NT == null || tripsTable_NT.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для построения графика");
                return;
            }

            FormChartExperience_NT chartForm = new FormChartExperience_NT(tripsTable_NT);
            chartForm.ShowDialog();
        }
        private void menuDelete_NT_Click(object sender, EventArgs e)
        {
            if (dataGridViewTrips_NT.CurrentRow == null)
            {
                MessageBox.Show(
                    "Выберите запись для удаления",
                    "Удаление",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                "Вы действительно хотите удалить выбранную запись?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            int rowIndex = dataGridViewTrips_NT.CurrentRow.Index;

            // Удаляем из DataTable
            tripsTable_NT.Rows[rowIndex].Delete();
            tripsTable_NT.AcceptChanges();

            // Сохраняем изменения в CSV
            dataService_NT.SaveTripsToCsv_NT(CsvPath_NT, tripsTable_NT);

            MessageBox.Show(
                "Запись успешно удалена",
                "Удаление",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }


        private void ExportToCsv_NT(DataTable table_NT, string path_NT)
{
    StringBuilder sb_NT = new StringBuilder();

    for (int i = 0; i < table_NT.Columns.Count; i++)
    {
        sb_NT.Append(table_NT.Columns[i].ColumnName);
        if (i < table_NT.Columns.Count - 1)
            sb_NT.Append(",");
    }
    sb_NT.AppendLine();

    foreach (DataRow row_NT in table_NT.Rows)
    {
        for (int i = 0; i < table_NT.Columns.Count; i++)
        {
            string value_NT = row_NT[i]?.ToString()?.Replace(",", ".");
            sb_NT.Append(value_NT);

            if (i < table_NT.Columns.Count - 1)
                sb_NT.Append(",");
        }
        sb_NT.AppendLine();
    }

    File.WriteAllText(path_NT, sb_NT.ToString(), Encoding.UTF8);
}
    }
}