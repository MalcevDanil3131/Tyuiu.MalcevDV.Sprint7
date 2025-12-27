namespace Tyuiu.MalcevDV.Sprint7.V9.WinForms
{
    partial class UserGuideForm_MDV
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox textBoxGuide_MDV;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.textBoxGuide_MDV = new TextBox();
            this.SuspendLayout();

            // TextBox
            this.textBoxGuide_MDV.Multiline = true;
            this.textBoxGuide_MDV.ReadOnly = true;
            this.textBoxGuide_MDV.ScrollBars = ScrollBars.Vertical;
            this.textBoxGuide_MDV.Dock = DockStyle.Fill;
            this.textBoxGuide_MDV.Font = new System.Drawing.Font("Segoe UI", 10);
            this.textBoxGuide_MDV.Text = @"Добро пожаловать в приложение ""Каталог видеоклипов""!

Основные функции:
- Загрузка данных из CSV файла (Файл → Загрузить CSV)
- Сохранение данных в CSV файл (Файл → Сохранить CSV)
- Поиск видеоклипов по исполнителю
- Фильтрация по жанру
- Сортировка по году выпуска и рейтингу
- Просмотр статистики (количество, средний рейтинг, минимальная/максимальная и общая длительность)
- Визуализация данных на графике (рейтинги и длительность)

Как пользоваться:
1. Загрузите CSV файл с видеоклипами.
2. Для поиска введите имя исполнителя и нажмите 'Поиск'.
3. Для фильтра выберите жанр из списка и нажмите 'Фильтр'.
4. Для сортировки используйте соответствующие кнопки.
5. Статистика отображается через кнопку 'Статистика'.
6. Сохранение данных производится через кнопку 'Сохранить CSV'.

Приятной работы с приложением!";

            // Form
            this.ClientSize = new System.Drawing.Size(600, 400);
            this.Controls.Add(this.textBoxGuide_MDV);
            this.Text = "Руководство пользователя";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
