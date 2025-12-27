namespace Tyuiu.MalcevDV.Sprint7.V9.WinForms
{
    partial class FormMain_II
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewClips_MDV;
        private System.Windows.Forms.Button buttonLoadCsv_MDV;
        private System.Windows.Forms.Button buttonSaveCsv_MDV;
        private System.Windows.Forms.TextBox textBoxSearchArtist_MDV;
        private System.Windows.Forms.Button buttonSearch_MDV;
        private System.Windows.Forms.Button buttonResetSearch_MDV;
        private System.Windows.Forms.ComboBox comboBoxGenre_MDV;
        private System.Windows.Forms.Button buttonFilterGenre_MDV;
        private System.Windows.Forms.Button buttonSortRating_MDV;
        private System.Windows.Forms.Button buttonSortYear_MDV;
        private System.Windows.Forms.Button buttonStatistics_MDV;
        private System.Windows.Forms.MenuStrip menuStrip_MDV;
        private System.Windows.Forms.ToolStripMenuItem aboutMenuItem_MDV;
        private System.Windows.Forms.ToolStripMenuItem userGuideMenuItem_MDV;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartClips_MDV;

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dataGridViewClips_MDV = new System.Windows.Forms.DataGridView();
            this.buttonLoadCsv_MDV = new System.Windows.Forms.Button();
            this.buttonSaveCsv_MDV = new System.Windows.Forms.Button();
            this.textBoxSearchArtist_MDV = new System.Windows.Forms.TextBox();
            this.buttonSearch_MDV = new System.Windows.Forms.Button();
            this.buttonResetSearch_MDV = new System.Windows.Forms.Button();
            this.comboBoxGenre_MDV = new System.Windows.Forms.ComboBox();
            this.buttonFilterGenre_MDV = new System.Windows.Forms.Button();
            this.buttonSortRating_MDV = new System.Windows.Forms.Button();
            this.buttonSortYear_MDV = new System.Windows.Forms.Button();
            this.buttonStatistics_MDV = new System.Windows.Forms.Button();
            this.menuStrip_MDV = new System.Windows.Forms.MenuStrip();
            this.aboutMenuItem_MDV = new System.Windows.Forms.ToolStripMenuItem();
            this.userGuideMenuItem_MDV = new System.Windows.Forms.ToolStripMenuItem();
            this.chartClips_MDV = new System.Windows.Forms.DataVisualization.Charting.Chart();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewClips_MDV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartClips_MDV)).BeginInit();
            this.menuStrip_MDV.SuspendLayout();
            this.SuspendLayout();

            // MenuStrip
            this.menuStrip_MDV.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.aboutMenuItem_MDV,
                this.userGuideMenuItem_MDV
            });
            this.menuStrip_MDV.Location = new System.Drawing.Point(0, 0);
            this.menuStrip_MDV.Name = "menuStrip_MDV";
            this.menuStrip_MDV.Size = new System.Drawing.Size(900, 24);
            this.menuStrip_MDV.TabIndex = 0;
            this.menuStrip_MDV.Text = "menuStrip1";

            // Menu items
            this.aboutMenuItem_MDV.Text = "О программе";
            this.aboutMenuItem_MDV.Click += new System.EventHandler(this.aboutMenuItem_MDV_Click);

            this.userGuideMenuItem_MDV.Text = "Руководство пользователя";
            this.userGuideMenuItem_MDV.Click += new System.EventHandler(this.userGuideMenuItem_MDV_Click);

            // DataGridView
            this.dataGridViewClips_MDV.Location = new System.Drawing.Point(12, 150);
            this.dataGridViewClips_MDV.Size = new System.Drawing.Size(876, 250);
            this.dataGridViewClips_MDV.TabIndex = 1;

            // Buttons and controls
            this.buttonLoadCsv_MDV.Location = new System.Drawing.Point(12, 30);
            this.buttonLoadCsv_MDV.Size = new System.Drawing.Size(100, 30);
            this.buttonLoadCsv_MDV.Text = "Загрузить CSV";
            this.buttonLoadCsv_MDV.Click += new System.EventHandler(this.buttonLoadCsv_MDV_Click);

            this.buttonSaveCsv_MDV.Location = new System.Drawing.Point(120, 30);
            this.buttonSaveCsv_MDV.Size = new System.Drawing.Size(100, 30);
            this.buttonSaveCsv_MDV.Text = "Сохранить CSV";
            this.buttonSaveCsv_MDV.Click += new System.EventHandler(this.buttonSaveCsv_MDV_Click);

            this.textBoxSearchArtist_MDV.Location = new System.Drawing.Point(12, 70);
            this.textBoxSearchArtist_MDV.Size = new System.Drawing.Size(200, 22);

            this.buttonSearch_MDV.Location = new System.Drawing.Point(220, 70);
            this.buttonSearch_MDV.Size = new System.Drawing.Size(80, 22);
            this.buttonSearch_MDV.Text = "Поиск";
            this.buttonSearch_MDV.Click += new System.EventHandler(this.buttonSearch_MDV_Click);

            this.buttonResetSearch_MDV.Location = new System.Drawing.Point(310, 70);
            this.buttonResetSearch_MDV.Size = new System.Drawing.Size(80, 22);
            this.buttonResetSearch_MDV.Text = "Сброс";
            this.buttonResetSearch_MDV.Click += new System.EventHandler(this.buttonResetSearch_MDV_Click);

            this.comboBoxGenre_MDV.Location = new System.Drawing.Point(12, 100);
            this.comboBoxGenre_MDV.Size = new System.Drawing.Size(200, 22);

            this.buttonFilterGenre_MDV.Location = new System.Drawing.Point(220, 100);
            this.buttonFilterGenre_MDV.Size = new System.Drawing.Size(80, 22);
            this.buttonFilterGenre_MDV.Text = "Фильтр";
            this.buttonFilterGenre_MDV.Click += new System.EventHandler(this.buttonFilterGenre_MDV_Click);

            this.buttonSortRating_MDV.Location = new System.Drawing.Point(12, 410);
            this.buttonSortRating_MDV.Size = new System.Drawing.Size(100, 30);
            this.buttonSortRating_MDV.Text = "по рейтингу";
            this.buttonSortRating_MDV.Click += new System.EventHandler(this.buttonSortRating_MDV_Click);

            this.buttonSortYear_MDV.Location = new System.Drawing.Point(120, 410);
            this.buttonSortYear_MDV.Size = new System.Drawing.Size(100, 30);
            this.buttonSortYear_MDV.Text = "по году";
            this.buttonSortYear_MDV.Click += new System.EventHandler(this.buttonSortYear_MDV_Click);

            this.buttonStatistics_MDV.Location = new System.Drawing.Point(230, 410);
            this.buttonStatistics_MDV.Size = new System.Drawing.Size(100, 30);
            this.buttonStatistics_MDV.Text = "Статистика";
            this.buttonStatistics_MDV.Click += new System.EventHandler(this.buttonStatistics_MDV_Click);

            // Chart
            this.chartClips_MDV.Location = new System.Drawing.Point(12, 450);
            this.chartClips_MDV.Size = new System.Drawing.Size(876, 200);
            this.chartClips_MDV.ChartAreas.Add(new System.Windows.Forms.DataVisualization.Charting.ChartArea());

            // FormMain_II
            this.ClientSize = new System.Drawing.Size(900, 660);
            this.Controls.Add(this.dataGridViewClips_MDV);
            this.Controls.Add(this.buttonLoadCsv_MDV);
            this.Controls.Add(this.buttonSaveCsv_MDV);
            this.Controls.Add(this.textBoxSearchArtist_MDV);
            this.Controls.Add(this.buttonSearch_MDV);
            this.Controls.Add(this.buttonResetSearch_MDV);
            this.Controls.Add(this.comboBoxGenre_MDV);
            this.Controls.Add(this.buttonFilterGenre_MDV);
            this.Controls.Add(this.buttonSortRating_MDV);
            this.Controls.Add(this.buttonSortYear_MDV);
            this.Controls.Add(this.buttonStatistics_MDV);
            this.Controls.Add(this.chartClips_MDV);
            this.Controls.Add(this.menuStrip_MDV);
            this.MainMenuStrip = this.menuStrip_MDV;
            this.Text = "Каталог видеоклипов";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewClips_MDV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartClips_MDV)).EndInit();
            this.menuStrip_MDV.ResumeLayout(false);
            this.menuStrip_MDV.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
