namespace formMain_NT
{
    partial class FormChartExperience_NT
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // 
            // FormChartExperience_NT
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Text = "Гистограмма стажа водителей";
            this.DoubleBuffered = true; // ВАЖНО для плавной отрисовки

            this.ResumeLayout(false);
        }
    }
}
