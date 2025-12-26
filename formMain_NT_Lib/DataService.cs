using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;

namespace formMain_NT_Lib
{
    public class DataService_NT
    {
        public DataTable LoadTripsFromCsv_NT(string path_NT)
        {
            DataTable table_NT = CreateSchema_NT();

            foreach (string line in File.ReadAllLines(path_NT))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split(',');

                DataRow row = table_NT.NewRow();

                row["НомерАвто"] = parts[0];
                row["Марка"] = parts[1];
                row["Состояние"] = parts[2];
                row["Местонахождение"] = parts[3];
                row["СредняяСкорость"] = double.Parse(parts[4], CultureInfo.InvariantCulture);
                row["Грузоподъемность"] = double.Parse(parts[5], CultureInfo.InvariantCulture);

                row["ТабНомерВодителя"] = parts[6];
                row["Фамилия"] = parts[7];
                row["Имя"] = parts[8];
                row["Отчество"] = parts[9];
                row["ДатаРождения"] = DateTime.Parse(parts[10]);
                row["Стаж"] = int.Parse(parts[11]);
                row["Оклад"] = double.Parse(parts[12], CultureInfo.InvariantCulture);

                row["ДатаВыезда"] = DateTime.Parse(parts[13]);
                row["ДатаПрибытия"] = DateTime.Parse(parts[14]);
                row["ПунктНазначения"] = parts[15];
                row["Расстояние"] = double.Parse(parts[16], CultureInfo.InvariantCulture);
                row["РасходТоплива"] = double.Parse(parts[17], CultureInfo.InvariantCulture);
                row["МассаГруза"] = double.Parse(parts[18], CultureInfo.InvariantCulture);

                table_NT.Rows.Add(row);
            }

            return table_NT;
        }

        public void SaveTripsToCsv_NT(string path_NT, DataTable table_NT)
        {
            StringBuilder sb = new StringBuilder();

            foreach (DataRow row in table_NT.Rows)
            {
                sb.AppendLine(string.Join(",",
                    row.ItemArray.Select(v => v.ToString())));
            }

            File.WriteAllText(path_NT, sb.ToString(), Encoding.UTF8);
        }

        private DataTable CreateSchema_NT()
        {
            DataTable table = new DataTable();

            table.Columns.Add("НомерАвто", typeof(string));
            table.Columns.Add("Марка", typeof(string));
            table.Columns.Add("Состояние", typeof(string));
            table.Columns.Add("Местонахождение", typeof(string));
            table.Columns.Add("СредняяСкорость", typeof(double));
            table.Columns.Add("Грузоподъемность", typeof(double));

            table.Columns.Add("ТабНомерВодителя", typeof(string));
            table.Columns.Add("Фамилия", typeof(string));
            table.Columns.Add("Имя", typeof(string));
            table.Columns.Add("Отчество", typeof(string));
            table.Columns.Add("ДатаРождения", typeof(DateTime));
            table.Columns.Add("Стаж", typeof(int));
            table.Columns.Add("Оклад", typeof(double));

            table.Columns.Add("ДатаВыезда", typeof(DateTime));
            table.Columns.Add("ДатаПрибытия", typeof(DateTime));
            table.Columns.Add("ПунктНазначения", typeof(string));
            table.Columns.Add("Расстояние", typeof(double));
            table.Columns.Add("РасходТоплива", typeof(double));
            table.Columns.Add("МассаГруза", typeof(double));

            return table;
        }
    }
}
