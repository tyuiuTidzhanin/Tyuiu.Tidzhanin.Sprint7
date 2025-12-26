using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace formMain_NT
{
    public partial class FormChartExperience_NT : Form
    {
        private readonly List<int> experienceList_NT;

        public FormChartExperience_NT(DataTable tripsTable_NT)
        {
            InitializeComponent();

            // Забираем стаж из таблицы
            experienceList_NT = tripsTable_NT
                .AsEnumerable()
                .Select(r => r.Field<int>("Стаж"))
                .ToList();

            this.Paint += FormChartExperience_NT_Paint;
            this.Resize += (s, e) => Invalidate();
        }

        private void FormChartExperience_NT_Paint(object sender, PaintEventArgs e)
        {
            if (experienceList_NT.Count == 0) return;

            Graphics g = e.Graphics;
            g.Clear(Color.White);

            int padding = 50;
            int width = ClientSize.Width - padding * 2;
            int height = ClientSize.Height - padding * 2;

            // Группировка по стажу
            var groups = experienceList_NT
                .GroupBy(x => x)
                .OrderBy(x => x.Key)
                .ToList();

            int maxCount = groups.Max(gp => gp.Count());
            int barWidth = width / groups.Count;

            Pen axisPen = new Pen(Color.Black, 2);
            Brush barBrush = Brushes.SteelBlue;
            Font font = new Font("Segoe UI", 9);

            // Оси
            g.DrawLine(axisPen, padding, padding, padding, padding + height);
            g.DrawLine(axisPen, padding, padding + height, padding + width, padding + height);

            for (int i = 0; i < groups.Count; i++)
            {
                int barHeight = (int)((groups[i].Count() / (float)maxCount) * height);

                int x = padding + i * barWidth + 5;
                int y = padding + height - barHeight;

                g.FillRectangle(barBrush, x, y, barWidth - 10, barHeight);
                g.DrawRectangle(Pens.Black, x, y, barWidth - 10, barHeight);

                // Подписи
                g.DrawString(
                    groups[i].Key.ToString(),
                    font,
                    Brushes.Black,
                    x,
                    padding + height + 5);

                g.DrawString(
                    groups[i].Count().ToString(),
                    font,
                    Brushes.Black,
                    x,
                    y - 15);
            }

            g.DrawString(
                "Гистограмма стажа водителей (лет)",
                new Font("Segoe UI", 12, FontStyle.Bold),
                Brushes.Black,
                padding,
                10);
        }
    }
}
