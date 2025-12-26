using System.Windows.Forms;

namespace formMain_NT
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStripMain_NT;
        private ToolStripMenuItem menuMain_NT;
        private ToolStripMenuItem menuExit_NT;
        private ToolStripMenuItem menuInfo_NT;
        private ToolStripMenuItem menuManual_NT;

        private ToolStripMenuItem menuTools_NT;
        private ToolStripMenuItem menuChart_NT;
        private ToolStripMenuItem menuAdd_NT;
        private ToolStripMenuItem menuEdit_NT;
        private ToolStripMenuItem menuDelete_NT;

        private ToolStripMenuItem menuStats_NT;
        private ToolStripMenuItem menuExport_NT;

        private Panel panelSearch_NT;
        private Label labelSearchBrand_NT;
        private TextBox textBoxSearchBrand_NT;
        private Button buttonResetSearch_NT;

        private DataGridView dataGridViewTrips_NT;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // ===== MENU =====
            this.menuStripMain_NT = new MenuStrip();
            this.menuMain_NT = new ToolStripMenuItem("Главная");
            this.menuExit_NT = new ToolStripMenuItem("Выход");
            this.menuExit_NT.Click += menuExit_NT_Click;

            this.menuInfo_NT = new ToolStripMenuItem("О программе");
             this.menuInfo_NT.Click += menuInfo_NT_Click;

            this.menuManual_NT = new ToolStripMenuItem("Руководство пользователя"); 
                             this.menuManual_NT.Click += menuManual_NT_Click;

            this.menuTools_NT = new ToolStripMenuItem("Инструменты");
            this.menuChart_NT = new ToolStripMenuItem("График");
            this.menuChart_NT.Click += menuChart_NT_Click;

            this.menuAdd_NT = new ToolStripMenuItem("Добавить");
            this.menuAdd_NT.Click += menuAdd_NT_Click;

            this.menuEdit_NT = new ToolStripMenuItem("Изменить");
            this.menuEdit_NT.Click += menuEdit_NT_Click;

            this.menuDelete_NT = new ToolStripMenuItem("Удалить");
            this.menuDelete_NT.Click += menuDelete_NT_Click;


            this.menuStats_NT = new ToolStripMenuItem("Статистика");
            this.menuStats_NT.Click += menuStats_NT_Click;
            this.menuExport_NT = new ToolStripMenuItem("Экспорт CSV");
            this.menuExport_NT.Click += menuExport_NT_Click;


            this.menuMain_NT.DropDownItems.AddRange(new ToolStripItem[]
            {
                menuExit_NT, menuInfo_NT, menuManual_NT
            });

            this.menuTools_NT.DropDownItems.AddRange(new ToolStripItem[]
            {
                menuChart_NT, menuAdd_NT, menuEdit_NT, menuDelete_NT
            });

            this.menuStripMain_NT.Items.AddRange(new ToolStripItem[]
            {
                menuMain_NT, menuTools_NT, menuStats_NT, menuExport_NT
            });

            this.menuStripMain_NT.Dock = DockStyle.Top;

            // ===== PANEL SEARCH =====
            this.panelSearch_NT = new Panel();
            this.panelSearch_NT.Dock = DockStyle.Top;
            this.panelSearch_NT.Height = 40;

            this.labelSearchBrand_NT = new Label();
            this.labelSearchBrand_NT.Text = "Поиск по марке:";
            this.labelSearchBrand_NT.AutoSize = true;
            this.labelSearchBrand_NT.Location = new System.Drawing.Point(10, 12);

            this.textBoxSearchBrand_NT = new TextBox();
            this.textBoxSearchBrand_NT.Location = new System.Drawing.Point(130, 9);
            this.textBoxSearchBrand_NT.Width = 250;
            this.textBoxSearchBrand_NT.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
            this.textBoxSearchBrand_NT.TextChanged += textBoxSearchBrand_NT_TextChanged;

            this.buttonResetSearch_NT = new Button();
            this.buttonResetSearch_NT.Text = "Сброс";
            this.buttonResetSearch_NT.Location = new System.Drawing.Point(390, 7);
            this.buttonResetSearch_NT.Width = 80;
            this.buttonResetSearch_NT.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.buttonResetSearch_NT.Click += buttonResetSearch_NT_Click;

            this.panelSearch_NT.Controls.Add(labelSearchBrand_NT);
            this.panelSearch_NT.Controls.Add(textBoxSearchBrand_NT);
            this.panelSearch_NT.Controls.Add(buttonResetSearch_NT);

            // ===== DATAGRID =====
            this.dataGridViewTrips_NT = new DataGridView();
            this.dataGridViewTrips_NT.Dock = DockStyle.Fill;
            this.dataGridViewTrips_NT.ReadOnly = true;
            this.dataGridViewTrips_NT.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            this.dataGridViewTrips_NT.AllowUserToAddRows = false;

            // ===== FORM =====
            this.Controls.Add(dataGridViewTrips_NT);
            this.Controls.Add(panelSearch_NT);
            this.Controls.Add(menuStripMain_NT);

            this.MainMenuStrip = menuStripMain_NT;
            this.Text = "Автотранспортное предприятие";
            this.WindowState = FormWindowState.Maximized;
        }
    }
}
