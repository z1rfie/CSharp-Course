using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Lab_3_25
{
    public partial class MainWindow : Window
    {
        Random rnd = new Random();
        DispatcherTimer spawnTimer;
        DispatcherTimer gameTimer;
        int totalRectangles = 0;
        int timeElapsed = 0;
        int MaxRectangles = 20;
        int InitialRectangles = 10;
        int GameDuration = 60;
        int score = 0;

        public MainWindow()
        {
            InitializeComponent();
            InitializeGame();
            this.SizeChanged += Window_SizeChanged; 
        }

        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (spawnTimer != null && spawnTimer.IsEnabled)
            {
                RedistributeRectangles();
            }
        }

        private void RedistributeRectangles()
        {
            int currentCount = totalRectangles;

            for (int i = grid.Children.Count - 1; i >= 0; i--)
            {
                if (grid.Children[i] is Rectangle)
                {
                    grid.Children.RemoveAt(i);
                }
            }
            totalRectangles = 0;

            // рассчитываем новое количество прямоугольников на основе размера окна
            double areaScale = (this.ActualWidth * this.ActualHeight) / (800 * 600); 

            int newInitialRectangles = (int)(InitialRectangles * areaScale);
            newInitialRectangles = Math.Max(5, Math.Min(newInitialRectangles, 50)); // ограничиваем минимум 5 и максимум 50

            CreateRectangles(newInitialRectangles);

            MaxRectangles = 2 * newInitialRectangles;
            UpdateStatus();
        }

        private void InitializeGame()
        {
            grid.Children.Clear();
            totalRectangles = 0;
            timeElapsed = 0;
            score = 0;

            CreateRectangles(InitialRectangles);

            spawnTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(500),
                IsEnabled = true
            };
            spawnTimer.Tick += SpawnTimer_Tick;

            gameTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1),
                IsEnabled = true
            };
            gameTimer.Tick += GameTimer_Tick;

            UpdateStatus();
            spawnTimer.Start();
            gameTimer.Start();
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
            timeText.Text = $"Время: {GameDuration - timeElapsed}с";

            if (timeElapsed >= GameDuration)
            {
                EndGame(false);
            }
        }

        private void CreateRectangles(int number)
        {
            for (int i = 0; i < number; i++)
            {
                bool isHorizontal = rnd.Next(2) == 0;
                int width = isHorizontal ? 200 : 50;
                int height = isHorizontal ? 50 : 200;

                int maxX = (int)(this.ActualWidth - width - 150); 
                int maxY = (int)(this.ActualHeight - height - 100); 

                // защита от отрицательных значений
                maxX = Math.Max(10, maxX);
                maxY = Math.Max(10, maxY);

                Rectangle rect = new Rectangle
                {
                    Width = width,
                    Height = height,
                    Margin = new Thickness(
                        rnd.Next(maxX),
                        rnd.Next(maxY),
                        0, 0),
                    HorizontalAlignment = HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Top,
                    Fill = new SolidColorBrush(Color.FromRgb(
                        (byte)rnd.Next(256),
                        (byte)rnd.Next(256),
                        (byte)rnd.Next(256))),
                    Stroke = Brushes.Black,
                    StrokeThickness = 2,
                    Tag = isHorizontal
                };

                rect.MouseDown += Rect_MouseDown;
                Panel.SetZIndex(rect, totalRectangles);
                grid.Children.Add(rect);
                totalRectangles++;

                UpdateStatus();
            }
        }

        private void Rect_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Rectangle rect = (Rectangle)sender;
            Rect bounds = new Rect(rect.Margin.Left, rect.Margin.Top, rect.Width, rect.Height);
            bool isTopmost = true;

            foreach (var child in grid.Children)
            {
                if (child is Rectangle otherRect && otherRect != rect)
                {
                    Rect otherBounds = new Rect(otherRect.Margin.Left, otherRect.Margin.Top,
                                             otherRect.Width, otherRect.Height);
                    if (bounds.IntersectsWith(otherBounds) &&
                        Panel.GetZIndex(otherRect) > Panel.GetZIndex(rect))
                    {
                        isTopmost = false;
                        break;
                    }
                }
            }

            if (isTopmost)
            {
                grid.Children.Remove(rect);
                totalRectangles--;
                score += 10;
                UpdateStatus();

                if (totalRectangles == 0)
                {
                    score += (GameDuration - timeElapsed) * 5; 
                    EndGame(true);
                }
            }
            else
            {
                rect.Stroke = Brushes.Red;
                var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) };
                timer.Tick += (s, args) =>
                {
                    rect.Stroke = Brushes.Black;
                    timer.Stop();
                };
                timer.Start();
            }
        }

        private void UpdateStatus()
        {
            statusText.Text = $"Полосок: {totalRectangles}/{MaxRectangles}";
            timeText.Text = $"Время: {GameDuration - timeElapsed}с";
            scoreText.Text = $"Счет: {score}";
        }

        private void EndGame(bool isWin)
        {
            spawnTimer.Stop();
            gameTimer.Stop();

            var result = MessageBox.Show(
                isWin
                    ? $"Поздравляем! Вы выиграли за {timeElapsed} секунд!\nВаш счет: {score}\nХотите сыграть еще?"
                    : $"Игра окончена! Вы проиграли.\nВаш счет: {score}\nХотите попробовать еще раз?",
                isWin ? "Победа!" : "Поражение",
                MessageBoxButton.YesNo,
                isWin ? MessageBoxImage.Information : MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                InitializeGame();
            }
            else
            {
                Close();
            }
        }

        private void RestartButton_Click(object sender, RoutedEventArgs e)
        {
            InitializeGame();
        }
    }
}