using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Lab3_form
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();
        Timer spawnTimer;
        Timer gameTimer;
        int totalRectangles = 0;
        int timeElapsed = 0;
        int MaxRectangles = 20;
        int InitialRectangles = 10;
        int GameDuration = 60;
        List<RectangleShape> rectangles = new List<RectangleShape>();
        Size formSize;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true; // для плавной отрисовки
            this.ClientSize = new Size(800, 600);
            formSize = this.ClientSize;
            InitializeGame();
        }

        private void InitializeGame()
        {
            rectangles.Clear();
            totalRectangles = 0;
            timeElapsed = 0;

            spawnTimer = new Timer { Interval = 1000 };
            gameTimer = new Timer { Interval = 1000 };

            spawnTimer.Tick += SpawnTimer_Tick;
            gameTimer.Tick += GameTimer_Tick;

            CreateRectangles(InitialRectangles);

            spawnTimer.Start();
            gameTimer.Start();
        }

        private void CreateRectangles(int count)
        {
            for (int i = 0; i < count; i++)
            {
                bool isHorizontal = rnd.Next(2) == 0;
                int width = isHorizontal ? 200 : 50;
                int height = isHorizontal ? 50 : 200;

                int maxX = formSize.Width - width - 20;
                int maxY = formSize.Height - height - 20;

                var rect = new RectangleShape
                {
                    Bounds = new Rectangle(
                        rnd.Next(10, maxX),
                        rnd.Next(10, maxY),
                        width,
                        height),
                    Color = Color.FromArgb(
                        rnd.Next(256),
                        rnd.Next(256),
                        rnd.Next(256)),
                    IsHorizontal = isHorizontal
                };

                rectangles.Add(rect);
                totalRectangles++;
            }

            this.Invalidate(); // перерисовка формы
        }

        private void SpawnTimer_Tick(object sender, EventArgs e)
        {
            if (totalRectangles >= MaxRectangles)
            {
                EndGame(false);
                return;
            }

            CreateRectangles(1);
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            timeElapsed++;
            this.Invalidate(); // обновляем отображение времени

            if (timeElapsed >= GameDuration)
            {
                EndGame(false);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // рисуем все прямоугольники
            foreach (var rect in rectangles)
            {
                using (var brush = new SolidBrush(rect.Color))
                using (var pen = new Pen(Color.Black, 2))
                {
                    e.Graphics.FillRectangle(brush, rect.Bounds);
                    e.Graphics.DrawRectangle(pen, rect.Bounds);
                }
            }

            // информационная панель
            using (var brush = new SolidBrush(Color.FromArgb(170, Color.White)))
            {
                e.Graphics.FillRectangle(brush, 10, 10, 200, 80);
            }

            using (var font = new Font("Arial", 12))
            using (var brush = new SolidBrush(Color.Black))
            {
                e.Graphics.DrawString($"Полосок: {totalRectangles}/{MaxRectangles}", font, brush, 15, 15);
                e.Graphics.DrawString($"Время: {GameDuration - timeElapsed}с", font, brush, 15, 40);
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);

            // проверка клика по прямоугольникам 
            for (int i = rectangles.Count - 1; i >= 0; i--)
            {
                if (rectangles[i].Bounds.Contains(e.Location))
                {
                    // проверка, не перекрыт ли прямоугольник
                    bool isTopmost = true;
                    for (int j = rectangles.Count - 1; j > i; j--)
                    {
                        if (rectangles[j].Bounds.IntersectsWith(rectangles[i].Bounds))
                        {
                            isTopmost = false;
                            break;
                        }
                    }

                    if (isTopmost)
                    {
                        rectangles.RemoveAt(i);
                        totalRectangles--;
                        this.Invalidate();

                        if (totalRectangles == 0)
                        {
                            EndGame(true);
                        }
                        break;
                    }
                }
            }
        }

        private void EndGame(bool isWin)
        {
            spawnTimer.Stop();
            gameTimer.Stop();

            var result = MessageBox.Show(
                isWin ? "Поздравляем! Вы выиграли!\nПродолжить?" : "Игра окончена! Вы проиграли.\nПродолжить?",
                "Результат",
                MessageBoxButtons.YesNo,
                isWin ? MessageBoxIcon.Information : MessageBoxIcon.Exclamation);

            if (result == DialogResult.Yes)
            {
                InitializeGame();
            }
            else
            {
                this.Close();
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            formSize = this.ClientSize;
            this.Invalidate();
        }
    }

    public class RectangleShape
    {
        public Rectangle Bounds { get; set; }
        public Color Color { get; set; }
        public bool IsHorizontal { get; set; }
    }
}
