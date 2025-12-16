using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace _7
{
    public partial class Form1 : Form
    {
        // Для Задания 1: Клеточный автомат Конвея
        private bool[,] currentGrid;
        private bool[,] nextGrid;
        private int gridSize = 50;
        private int cellSize = 10;
        private Timer gameTimer;
        private bool isRunning = false;
        private Random random = new Random();
        private int generation = 0;

        // Для Задания 2: 3D график
        private float a = 2.0f;
        private float c = 1.0f;
        private float scale = 20f;
        private float rotationX = 45f;
        private float rotationY = 30f;

        public Form1()
        {
            InitializeComponent();
            // или создать элементы в конструкторе
            InitializeGameOfLife();
            Setup3DGraph();
            this.DoubleBuffered = true;
        }

        private void InitializeGameOfLife()
        {
            currentGrid = new bool[gridSize, gridSize];
            nextGrid = new bool[gridSize, gridSize];

            // Инициализация начального состояния - "планер"
            InitializeGlider();

            gameTimer = new Timer();
            gameTimer.Interval = 150; // ~6.5 FPS
            gameTimer.Tick += GameTimer_Tick;
        }

        private void InitializeGlider()
        {
            // Создаем "планер" - известную конфигурацию
            int centerX = gridSize / 2;
            int centerY = gridSize / 2;

            currentGrid[centerX, centerY] = true;
            currentGrid[centerX + 1, centerY + 1] = true;
            currentGrid[centerX + 2, centerY + 1] = true;
            currentGrid[centerX, centerY + 2] = true;
            currentGrid[centerX + 1, centerY + 2] = true;
        }

        private void Setup3DGraph()
        {
            // Инициализация параметров графика
            // Эти значения будут установлены после создания TrackBar
            if (tbA != null) a = tbA.Value;
            if (tbC != null) c = tbC.Value;
        }

        // ========== ОБРАБОТЧИКИ СОБЫТИЙ ДЛЯ ИГРЫ "ЖИЗНЬ" ==========
        private void LifePanel_Paint(object sender, PaintEventArgs e)
        {
            // Тот же код рисования...
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            // Рисуем сетку
            using (Pen gridPen = new Pen(Color.FromArgb(50, 50, 50), 1))
            {
                for (int x = 0; x <= gridSize; x++)
                {
                    g.DrawLine(gridPen,
                        x * cellSize, 0,
                        x * cellSize, gridSize * cellSize);
                }
                for (int y = 0; y <= gridSize; y++)
                {
                    g.DrawLine(gridPen,
                        0, y * cellSize,
                        gridSize * cellSize, y * cellSize);
                }
            }

            // Рисуем живые клетки
            using (Brush cellBrush = new SolidBrush(Color.Lime))
            using (Brush newCellBrush = new SolidBrush(Color.FromArgb(200, 255, 100)))
            {
                for (int x = 0; x < gridSize; x++)
                {
                    for (int y = 0; y < gridSize; y++)
                    {
                        if (currentGrid[x, y])
                        {
                            // Проверяем, новая ли это клетка
                            bool wasAlive = (nextGrid != null && x < nextGrid.GetLength(0) &&
                                           y < nextGrid.GetLength(1) && nextGrid[x, y]);

                            Brush brush = wasAlive ? cellBrush : newCellBrush;

                            g.FillRectangle(brush,
                                x * cellSize + 1,
                                y * cellSize + 1,
                                cellSize - 2,
                                cellSize - 2);
                        }
                    }
                }
            }

            // Отображаем статистику
            int aliveCount = CountAliveCells();
            using (Font font = new Font("Arial", 9, FontStyle.Bold))
            using (Brush textBrush = new SolidBrush(Color.Lime))
            {
                g.DrawString($"Живых клеток: {aliveCount}", font, textBrush, 5, 5);
                g.DrawString($"Поколение: {generation}", font, textBrush, 5, 25);
            }
        }

        private int CountAliveCells()
        {
            int count = 0;
            for (int x = 0; x < gridSize; x++)
            {
                for (int y = 0; y < gridSize; y++)
                {
                    if (currentGrid[x, y]) count++;
                }
            }
            return count;
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            CalculateNextGeneration();
            generation++;
            lifePanel.Invalidate();
        }

        private void CalculateNextGeneration()
        {
            nextGrid = new bool[gridSize, gridSize];

            for (int x = 0; x < gridSize; x++)
            {
                for (int y = 0; y < gridSize; y++)
                {
                    int aliveNeighbors = CountAliveNeighbors(x, y);

                    if (currentGrid[x, y])
                    {
                        // Правила для живой клетки
                        nextGrid[x, y] = (aliveNeighbors == 2 || aliveNeighbors == 3);
                    }
                    else
                    {
                        // Правила для мертвой клетки
                        nextGrid[x, y] = (aliveNeighbors == 3);
                    }
                }
            }

            // Меняем поколения
            currentGrid = nextGrid;
        }

        private int CountAliveNeighbors(int x, int y)
        {
            int count = 0;

            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;

                    int nx = (x + dx + gridSize) % gridSize;
                    int ny = (y + dy + gridSize) % gridSize;

                    if (currentGrid[nx, ny]) count++;
                }
            }

            return count;
        }

        // ========== ОБРАБОТЧИКИ КНОПОК ИГРЫ "ЖИЗНЬ" ==========
        private void BtnStartStop_Click(object sender, EventArgs e)
        {
            isRunning = !isRunning;

            if (isRunning)
            {
                gameTimer.Start();
                if (btnStartStop != null)
                {
                    btnStartStop.Text = "⏸ Стоп";
                    btnStartStop.BackColor = Color.FromArgb(200, 0, 0);
                }
            }
            else
            {
                gameTimer.Stop();
                if (btnStartStop != null)
                {
                    btnStartStop.Text = "▶ Старт";
                    btnStartStop.BackColor = Color.FromArgb(0, 150, 0);
                }
            }
        }

        private void BtnStep_Click(object sender, EventArgs e)
        {
            CalculateNextGeneration();
            generation++;
            lifePanel.Invalidate();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            currentGrid = new bool[gridSize, gridSize];
            generation = 0;
            lifePanel.Invalidate();
        }

        private void BtnRandom_Click(object sender, EventArgs e)
        {
            for (int x = 0; x < gridSize; x++)
            {
                for (int y = 0; y < gridSize; y++)
                {
                    currentGrid[x, y] = random.Next(0, 4) == 1; // 25% вероятность
                }
            }
            generation = 0;
            lifePanel.Invalidate();
        }

        // ========== ОБРАБОТЧИКИ ДЛЯ 3D ГРАФИКА ==========
        private void GraphPanel_Paint(object sender, PaintEventArgs e)
        {
            // Тот же код рисования графика...
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            g.Clear(Color.Black);

            int centerX = graphPanel.Width / 2;
            int centerY = graphPanel.Height / 2;

            // Рисуем оси координат
            using (Pen axisPen = new Pen(Color.Gray, 2))
            using (Pen gridPen = new Pen(Color.FromArgb(40, 40, 40), 1))
            {
                // Основные оси
                g.DrawLine(axisPen, centerX, 0, centerX, graphPanel.Height); // Ось Y
                g.DrawLine(axisPen, 0, centerY, graphPanel.Width, centerY);  // Ось X

                // Сетка
                for (int i = -5; i <= 5; i++)
                {
                    int offset = i * 50;
                    g.DrawLine(gridPen, centerX + offset, 0, centerX + offset, graphPanel.Height);
                    g.DrawLine(gridPen, 0, centerY + offset, graphPanel.Width, centerY + offset);
                }
            }

            // Подписи осей
            using (Font axisFont = new Font("Arial", 10, FontStyle.Bold))
            using (Brush axisBrush = new SolidBrush(Color.White))
            {
                g.DrawString("X", axisFont, axisBrush, graphPanel.Width - 20, centerY - 20);
                g.DrawString("Y", axisFont, axisBrush, centerX + 10, 10);
                g.DrawString("Z", axisFont, axisBrush, centerX + 10, centerY + 10);
            }

            // Рисуем поверхность
            Draw3DSurface(g, centerX, centerY);

            // Подпись уравнения
            using (Font font = new Font("Arial", 10, FontStyle.Bold))
            using (Brush textBrush = new SolidBrush(Color.Cyan))
            {
                string equation = $"Уравнение поверхности: (x² - y²)/{a:F1} - z/{c:F1} = 0";
                string transformed = $"Преобразовано: z = {c:F1}·(x² - y²)/{a:F1}";

                g.DrawString(equation, font, textBrush, 10, 10);
                g.DrawString(transformed, font, textBrush, 10, 30);
            }

            // Информация о параметрах
            using (Font infoFont = new Font("Arial", 9))
            using (Brush infoBrush = new SolidBrush(Color.Yellow))
            {
                string info = $"Параметры: a = {a:F1}, c = {c:F1}\n" +
                             $"Масштаб: {scale:F1}, Вращение: X={rotationX}°, Y={rotationY}°";
                g.DrawString(info, infoFont, infoBrush, 10, graphPanel.Height - 50);
            }
        }

        private void Draw3DSurface(Graphics g, int centerX, int centerY)
        {
            // Тот же код рисования поверхности...
            int steps = 30;
            float stepSize = 0.3f;

            PointF[,] points = new PointF[steps, steps];
            float[,] zValues = new float[steps, steps];

            // Преобразуем 3D координаты в 2D с проекцией
            for (int i = 0; i < steps; i++)
            {
                for (int j = 0; j < steps; j++)
                {
                    float x = (i - steps / 2) * stepSize;
                    float y = (j - steps / 2) * stepSize;

                    // Вычисляем z по уравнению: (x² - y²)/a - z/c = 0 => z = c*(x² - y²)/a
                    zValues[i, j] = c * (x * x - y * y) / a;

                    // Ограничиваем z для лучшей визуализации
                    if (zValues[i, j] > 10) zValues[i, j] = 10;
                    if (zValues[i, j] < -10) zValues[i, j] = -10;

                    // 3D вращение
                    float xRot = x * (float)Math.Cos(rotationY * Math.PI / 180) -
                                zValues[i, j] * (float)Math.Sin(rotationY * Math.PI / 180);
                    float yRot = y * (float)Math.Cos(rotationX * Math.PI / 180) -
                                (x * (float)Math.Sin(rotationY * Math.PI / 180) +
                                 zValues[i, j] * (float)Math.Cos(rotationY * Math.PI / 180)) *
                                (float)Math.Sin(rotationX * Math.PI / 180);

                    // Проекция на 2D
                    points[i, j] = new PointF(
                        centerX + xRot * scale,
                        centerY - yRot * scale
                    );
                }
            }

            // Рисуем сетку поверхности с градиентом по высоте
            for (int i = 0; i < steps - 1; i++)
            {
                for (int j = 0; j < steps - 1; j++)
                {
                    if (IsPointVisible(points[i, j]) && IsPointVisible(points[i, j + 1]) &&
                        IsPointVisible(points[i + 1, j]) && IsPointVisible(points[i + 1, j + 1]))
                    {
                        // Вычисляем цвет в зависимости от высоты z
                        float avgZ = (zValues[i, j] + zValues[i, j + 1] +
                                     zValues[i + 1, j] + zValues[i + 1, j + 1]) / 4;

                        Color lineColor = GetColorForHeight(avgZ);

                        using (Pen surfacePen = new Pen(lineColor, 1.5f))
                        {
                            // Рисуем квадрат ячейки
                            g.DrawLine(surfacePen, points[i, j], points[i, j + 1]);
                            g.DrawLine(surfacePen, points[i, j], points[i + 1, j]);
                            g.DrawLine(surfacePen, points[i + 1, j], points[i + 1, j + 1]);
                            g.DrawLine(surfacePen, points[i, j + 1], points[i + 1, j + 1]);
                        }
                    }
                }
            }

            // Рисуем точки в вершинах
            using (Brush pointBrush = new SolidBrush(Color.Yellow))
            {
                for (int i = 0; i < steps; i += 2)
                {
                    for (int j = 0; j < steps; j += 2)
                    {
                        if (IsPointVisible(points[i, j]))
                        {
                            g.FillEllipse(pointBrush,
                                points[i, j].X - 2,
                                points[i, j].Y - 2, 4, 4);
                        }
                    }
                }
            }
        }

        private Color GetColorForHeight(float z)
        {
            // Градиент от синего (низ) через зеленый к красному (верх)
            int r, g, b;

            if (z < 0)
            {
                // Синий для отрицательных значений
                int intensity = (int)(255 * (1 - Math.Abs(z) / 10));
                r = 0;
                g = 0;
                b = Math.Max(100, intensity);
            }
            else
            {
                // От зеленого к красному для положительных значений
                float factor = Math.Min(z / 10, 1);
                r = (int)(255 * factor);
                g = (int)(255 * (1 - factor));
                b = 0;
            }

            return Color.FromArgb(r, g, b);
        }

        private bool IsPointVisible(PointF point)
        {
            return point.X >= -100 && point.X <= graphPanel.Width + 100 &&
                   point.Y >= -100 && point.Y <= graphPanel.Height + 100;
        }

        // ========== ОБРАБОТЧИКИ ДЛЯ УПРАВЛЕНИЯ ГРАФИКОМ ==========
        private void TbA_Scroll(object sender, EventArgs e)
        {
            if (tbA != null)
            {
                a = tbA.Value;
                if (lblAValue != null) lblAValue.Text = $"{a:F1}";
                graphPanel.Invalidate();
            }
        }

        private void TbC_Scroll(object sender, EventArgs e)
        {
            if (tbC != null)
            {
                c = tbC.Value;
                if (lblCValue != null) lblCValue.Text = $"{c:F1}";
                graphPanel.Invalidate();
            }
        }

        private void BtnGraphInfo_Click(object sender, EventArgs e)
        {
            string message = "ГИПЕРБОЛИЧЕСКИЙ ПАРАБОЛОИД (Седловая поверхность)\n\n" +
                           "Уравнение: (x² - y²)/a - z/c = 0\n\n" +
                           "Свойства поверхности:\n" +
                           "• Имеет форму седла\n" +
                           "• Две линии пересечения с плоскостью z=0\n" +
                           "• Поверхность безгранична\n" +
                           "• Имеет две оси симметрии\n\n" +
                           "Параметры:\n" +
                           "• a - контролирует крутизну поверхности\n" +
                           "• c - масштабирует высоту поверхности";

            MessageBox.Show(message, "Информация о поверхности",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}