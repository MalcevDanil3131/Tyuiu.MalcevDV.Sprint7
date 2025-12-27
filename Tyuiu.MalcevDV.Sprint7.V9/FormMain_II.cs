using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Tyuiu.MalcevDV.Sprint7.V9.WinForms
{
    public partial class FormMain_II : Form
    {
        private List<VideoClip> clips = new List<VideoClip>();

        public FormMain_II()
        {
            InitializeComponent();
        }

        private void buttonLoadCsv_MDV_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "CSV files|*.csv";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    clips.Clear();
                    var lines = File.ReadAllLines(ofd.FileName);
                    foreach (var line in lines.Skip(1)) // пропускаем заголовок
                    {
                        var parts = line.Split(',');
                        if (parts.Length < 6) continue;
                        clips.Add(new VideoClip
                        {
                            Name = parts[0],
                            Artist = parts[1],
                            Genre = parts[2],
                            Year = int.Parse(parts[3]),
                            Rating = double.Parse(parts[4]),
                            Duration = parts[5]
                        });
                    }
                    RefreshGrid();
                    PopulateGenreFilter();
                    RefreshChart();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки CSV: " + ex.Message);
                }
            }
        }

        private void buttonSaveCsv_MDV_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV files|*.csv";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var lines = new List<string>();
                    lines.Add("Название,Исполнитель,Жанр,Год,Рейтинг,Длительность");
                    lines.AddRange(clips.Select(c => $"{c.Name},{c.Artist},{c.Genre},{c.Year},{c.Rating},{c.Duration}"));
                    File.WriteAllLines(sfd.FileName, lines);
                    MessageBox.Show("Сохранение успешно!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения CSV: " + ex.Message);
                }
            }
        }

        private void RefreshGrid()
        {
            dataGridViewClips_MDV.DataSource = null;
            dataGridViewClips_MDV.DataSource = clips.Select(c => new
            {
                c.Name,
                c.Artist,
                c.Genre,
                c.Year,
                c.Rating,
                c.Duration
            }).ToList();

            dataGridViewClips_MDV.ReadOnly = true;
            dataGridViewClips_MDV.AllowUserToAddRows = false;
            dataGridViewClips_MDV.AllowUserToDeleteRows = false;
            dataGridViewClips_MDV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void PopulateGenreFilter()
        {
            comboBoxGenre_MDV.Items.Clear();
            var genres = clips.Select(c => c.Genre).Distinct().ToList();
            comboBoxGenre_MDV.Items.AddRange(genres.ToArray());
        }

        private void buttonSearch_MDV_Click(object sender, EventArgs e)
        {
            string artist = textBoxSearchArtist_MDV.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(artist))
            {
                RefreshGrid();
                return;
            }

            var filtered = clips.Where(c => c.Artist.ToLower().Contains(artist)).ToList();
            dataGridViewClips_MDV.DataSource = filtered.Select(c => new
            {
                c.Name,
                c.Artist,
                c.Genre,
                c.Year,
                c.Rating,
                c.Duration
            }).ToList();
        }

        private void buttonResetSearch_MDV_Click(object sender, EventArgs e)
        {
            textBoxSearchArtist_MDV.Text = "";
            RefreshGrid();
        }

        private void buttonFilterGenre_MDV_Click(object sender, EventArgs e)
        {
            if (comboBoxGenre_MDV.SelectedItem == null) return;
            string genre = comboBoxGenre_MDV.SelectedItem.ToString();
            var filtered = clips.Where(c => c.Genre == genre).ToList();
            dataGridViewClips_MDV.DataSource = filtered.Select(c => new
            {
                c.Name,
                c.Artist,
                c.Genre,
                c.Year,
                c.Rating,
                c.Duration
            }).ToList();
        }

        private void buttonSortRating_MDV_Click(object sender, EventArgs e)
        {
            clips = clips.OrderByDescending(c => c.Rating).ToList();
            RefreshGrid();
            RefreshChart();
        }

        private void buttonSortYear_MDV_Click(object sender, EventArgs e)
        {
            clips = clips.OrderByDescending(c => c.Year).ToList();
            RefreshGrid();
        }

        private void buttonStatistics_MDV_Click(object sender, EventArgs e)
        {
            if (clips.Count == 0)
            {
                MessageBox.Show("Нет данных для статистики.");
                return;
            }

            double avgRating = clips.Average(c => c.Rating);
            double minRating = clips.Min(c => c.Rating);
            double maxRating = clips.Max(c => c.Rating);
            MessageBox.Show($"Статистика по рейтингу:\nСредний: {avgRating:F2}\nМинимальный: {minRating:F2}\nМаксимальный: {maxRating:F2}");
        }

        private void RefreshChart()
        {
            chartClips_MDV.Series.Clear();
            Series series = new Series("Рейтинг");
            series.ChartType = SeriesChartType.Column;
            series.XValueMember = "Name";
            series.YValueMembers = "Rating";

            chartClips_MDV.DataSource = clips.Select(c => new { c.Name, c.Rating }).ToList();
            chartClips_MDV.Series.Add(series);
            chartClips_MDV.ChartAreas[0].RecalculateAxesScale();
        }

        private void aboutMenuItem_MDV_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Каталог видеоклипов v1.0\nРазработчик: MalcevDV");
        }

        private void userGuideMenuItem_MDV_Click(object sender, EventArgs e)
        {
            UserGuideForm_MDV guide = new UserGuideForm_MDV();
            guide.ShowDialog();
        }
    }

    public class VideoClip
    {
        public string Name { get; set; }
        public string Artist { get; set; }
        public string Genre { get; set; }
        public int Year { get; set; }
        public double Rating { get; set; }
        public string Duration { get; set; }
    }
}
