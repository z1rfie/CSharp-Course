using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Lab_2
{
    public class EV3MotorSensor : Panel
    {
        public enum SensorMode { Reset, Degrees, Rotations, Power } 

        private readonly Color PORT_COLOR = Color.FromArgb(50, 50, 50);
        private readonly Color ACTIVE_PORT_COLOR = Color.FromArgb(0, 120, 215);
        private readonly Color INDICATOR_COLOR = Color.FromArgb(240, 80, 80);

        private SensorMode currentMode = SensorMode.Reset;
        private string port = "A";
        private int degrees;
        private int rotations;
        private int power;

        // графические элементы
        private Rectangle indicatorRect;
        private float arrowAngle;

        // элементы управления
        private NumericUpDown valueControl;
        private Button modeButton;
        private Button portButton;

        public EV3MotorSensor()
        {
            FormDesign();
            UpdateSensorState();
        }

        private void FormDesign()
        {
            // настройка панели
            this.Size = new Size(250, 350);
            this.BackColor = Color.White;
            this.BorderStyle = BorderStyle.FixedSingle;
            this.DoubleBuffered = true;

            indicatorRect = new Rectangle(Width / 2 - 50, 100, 100, 100);

            // кнопка смены режима
            modeButton = new Button
            {
                Text = "Режим: Сброс",
                Location = new Point(10, 10),
                Size = new Size(120, 30)
            };
            modeButton.Click += (s, e) => CycleMode(); // нажатие кнопки
            this.Controls.Add(modeButton);

            portButton = new Button
            {
                Text = "Порт: A",
                Location = new Point(140, 10),
                Size = new Size(100, 30)
            };
            portButton.Click += (s, e) => CyclePort();
            this.Controls.Add(portButton);

            // контрол для ручного ввода значений
            valueControl = new NumericUpDown
            {
                Value = 0,
                Location = new Point(10, 50),
                Width = 120,
                Visible = false
            };
            valueControl.ValueChanged += ValueControl_ValueChanged;
            this.Controls.Add(valueControl);

            var randomButton = new Button
            {
                Text = "Рандом",
                Location = new Point(140, 49),
                Size = new Size(100, 22)
            };
            randomButton.Click += (s, e) => Randomize();
            this.Controls.Add(randomButton);

            this.Paint += EV3MotorSensor_Paint;
        }

        private void CycleMode()
        {
            currentMode = (SensorMode)(((int)currentMode + 1) % 4); 
            modeButton.Text = $"Режим: {currentMode}";
            UpdateValueControl();
            UpdateSensorState();
            this.Invalidate();
        }

        private void CyclePort()
        {
            port = port == "A" ? "B" : port == "B" ? "C" : port == "C" ? "D" : "A";
            portButton.Text = $"Порт: {port}";
            this.Invalidate();
        }

        private void UpdateValueControl()
        {
            valueControl.Visible = currentMode != SensorMode.Reset;

            switch (currentMode)
            {
                case SensorMode.Degrees:
                    valueControl.Minimum = 0;
                    valueControl.Maximum = 360;
                    valueControl.Value = degrees;
                    break;
                case SensorMode.Rotations:
                    valueControl.Minimum = 0;
                    valueControl.Maximum = 10;
                    valueControl.Value = rotations;
                    break;
                case SensorMode.Power:
                    valueControl.Minimum = -100;
                    valueControl.Maximum = 100;
                    valueControl.Value = power;
                    break;
            }
        }

        private void ValueControl_ValueChanged(object sender, EventArgs e)
        {
            switch (currentMode)
            {
                case SensorMode.Degrees:
                    degrees = (int)valueControl.Value;
                    break;
                case SensorMode.Rotations:
                    rotations = (int)valueControl.Value;
                    break;
                case SensorMode.Power:
                    power = (int)valueControl.Value;
                    break;
            }
            UpdateArrowAngle();
            this.Invalidate();
        }

        private void UpdateSensorState()
        {
            Random rnd = new Random();

            switch (currentMode)
            {
                case SensorMode.Degrees:
                    degrees = rnd.Next(0, 360);
                    break;
                case SensorMode.Rotations:
                    rotations = rnd.Next(0, 10);
                    break;
                case SensorMode.Power:
                    power = rnd.Next(-100, 100);
                    break;
            }

            UpdateValueControl();
            UpdateArrowAngle();
        }

        private void UpdateArrowAngle()
        {
            switch (currentMode)
            {
                case SensorMode.Degrees:
                    arrowAngle = degrees;
                    break;
                case SensorMode.Rotations:
                    arrowAngle = rotations * 36;
                    break;
                case SensorMode.Power:
                    arrowAngle = power * 1.8f;
                    break;
                default:
                    arrowAngle = 0;
                    break;
            }
        }

        private void EV3MotorSensor_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics; //класс рисования и свойство позволяющее рисовать
            g.SmoothingMode = SmoothingMode.AntiAlias;

            g.DrawEllipse(Pens.Gray, indicatorRect);

            // рисуем стрелку
            PointF center = new PointF(indicatorRect.X + indicatorRect.Width / 2,
                                     indicatorRect.Y + indicatorRect.Height / 2);

            float arrowLength = indicatorRect.Width / 2 - 10;
            PointF arrowEnd = new PointF(
                center.X + arrowLength * (float)Math.Sin(arrowAngle * Math.PI / 180),
                center.Y - arrowLength * (float)Math.Cos(arrowAngle * Math.PI / 180));

            using (Pen arrowPen = new Pen(INDICATOR_COLOR, 3))
            {
                g.DrawLine(arrowPen, center, arrowEnd);
            }

            string modeInfo;
            switch (currentMode)
            {
                case SensorMode.Degrees:
                    modeInfo = $"{degrees}°";
                    break;
                case SensorMode.Rotations:
                    modeInfo = $"{rotations} оборотов";
                    break;
                case SensorMode.Power:
                    modeInfo = $"{power}% мощности";
                    break;
                default:
                    modeInfo = "Сброс";
                    break;
            }
            g.DrawString(modeInfo, this.Font, Brushes.Black, 10, 80);
        }

        public void Randomize()
        {
            UpdateSensorState();
            this.Invalidate();
        }
    }

    public class SensorDemoForm : Form
    {
        public SensorDemoForm()
        {
            this.Text = "Датчики вращения EV3";
            this.ClientSize = new Size(600, 400);

            var sensor1 = new EV3MotorSensor { Location = new Point(20, 20) };
            var sensor2 = new EV3MotorSensor { Location = new Point(300, 20) };

            this.Controls.Add(sensor1);
            this.Controls.Add(sensor2);
        }
    }
}