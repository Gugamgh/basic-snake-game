using System.Text.Json;
using System.Text.Json.Nodes;
using SnakeGame;
using Timer = System.Windows.Forms.Timer;

namespace BasicSnakeGame;

public partial class SnakeGame : Form
{
    // ---------- Board ----------
    private const int CellSize = 40;
    private const int Cols = 30;
    private const int Rows = 20;
    private const int HeaderHeight = 55;
    private const int BoardWidth = Cols * CellSize;
    private const int BoardHeight = Rows * CellSize + HeaderHeight;

    // ---------- Game ----------
    private const int TickMs = 120;
    private const int InitialLength = 3;
    private readonly Font titleFont = new("Segoe UI", 36);
    private readonly Font textFont = new("Segoe UI", 16);
    private readonly Font hintFont = new("Segoe UI", 12);

    // ---------- State ----------

    // snake[0] is the head of the snake
    private readonly List<Point> snake = new();

    // (1,0) right, (-1,0) left, (0,-1) up, (0,1) down
    private Point dir;
    private Point apple;
    private SaveData saveData = SaveData.Load();
    private int score;
    private int highScore;
    private bool isGameStarted;
    private bool isGameOver;
    private bool isGamePaused;
    private bool drawHighScores;
    private readonly Random rng = new();
    private readonly Timer timer = new();
    
    public SnakeGame()
    {
        InitializeComponent();
        ClientSize = new Size(BoardWidth, BoardHeight);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        DoubleBuffered = true;
        BackColor = Color.Black;
        Text = "SnakeGame";

        isGameStarted = false;
        timer.Interval = TickMs;
        timer.Tick += (s, e) => { Step(); Invalidate(); };
    }

    private void SetupGame()
    {
        snake.Clear();
        for (int i = 0; i < InitialLength; i++)
        {
            snake.Add(new Point(Cols / 2 - i, Rows / 2));
        }
        dir = new Point(1, 0);
        score = 0;
        highScore = GetHighScore();
        isGameOver = false;
        isGamePaused = false;
        PlaceApple();
        timer.Start();
    }
    
    private void PlaceApple()
    {
        do
        {
            apple = new Point(rng.Next(Cols), rng.Next(Rows));
        } while (snake.Contains(apple));
    }

    private void Step()
    {
        if (isGameOver) return;

        Point newHead = new Point(snake[0].X + dir.X, snake[0].Y + dir.Y);

        if (IsOutOfBounds(newHead))
        {
            if (dir == new Point(0, 1)) newHead = new Point(newHead.X, 0);
            else if (dir == new Point(0, -1)) newHead = new Point(newHead.X, Rows - 1);
            else if (dir == new Point(1, 0)) newHead = new Point(0, newHead.Y);
            else if (dir == new Point(-1, 0)) newHead = new Point(Cols - 1, newHead.Y);
        }

        if (IsSelfCollision(newHead))
        {
            GameOver();
            return;
        }

        snake.Insert(0, newHead);

        if (newHead == apple)
        {
            score++;
            PlaceApple();
        }
        else
        {
            snake.RemoveAt(snake.Count - 1);
        }
    }

    private bool IsOutOfBounds(Point cell)
    {
        return cell.X < 0 || cell.X >= Cols || cell.Y < 0 || cell.Y >= Rows;
    }

    private bool IsSelfCollision(Point cell)
    {
        return cell != snake[snake.Count - 1] && snake.Contains(cell);
    }

    private void GameOver()
    {
        isGameOver = true;
        HandleHighScores();
        timer.Stop();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (drawHighScores)
        {
            if (e.KeyCode == Keys.Escape)
            {
                drawHighScores = false;
                Invalidate();
            }
            return;
        }

        if (!isGameStarted)
        {
            if (e.KeyCode == Keys.Enter)
            {
                isGameStarted = true;
                SetupGame();
                Invalidate();
            }

            if (e.KeyCode == Keys.H) 
            {
                drawHighScores = true;
                Invalidate();
            }
            
            return;
        }

        if (e.KeyCode == Keys.H && (isGamePaused || isGameOver))
        {
            drawHighScores = true;
            Invalidate();
            return;
        }

        if (e.KeyCode == Keys.P && !isGameOver)
        {
            TogglePause();
            Invalidate();
            return;
        }

        if (e.KeyCode == Keys.Space && isGameOver)
        {
            SetupGame();
            Invalidate();
            return;
        }

        if (isGamePaused || isGameOver) return;

        if (e.KeyCode == Keys.Up || e.KeyCode == Keys.W)
        {
            if (dir != new Point(0, 1)) dir = new Point(0, -1);
        }
        else if (e.KeyCode == Keys.Down || e.KeyCode == Keys.S)
        {
            if (dir != new Point(0, -1)) dir = new Point(0, 1);
        }
        else if (e.KeyCode == Keys.Left || e.KeyCode == Keys.A)
        {
            if (dir != new Point(1, 0)) dir = new Point(-1, 0);
        }
        else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.D)
        {
            if (dir != new Point(-1, 0)) dir = new Point(1, 0);
        }
    }

    private void TogglePause()
    {
        isGamePaused = !isGamePaused;
        if (isGamePaused) timer.Stop();
        else timer.Start();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;

        if (drawHighScores)
        {
            DrawHighScores(g);
            return;
        }

        if (!isGameStarted)
        {
            DrawGameInit(g);
            return;
        }

        DrawHeader(g);
        DrawApple(g);
        DrawSnake(g);
        if (isGameOver) DrawGameOver(g);
        if (isGamePaused) DrawGamePaused(g);
        if (drawHighScores) DrawHighScores(g);
    }

    private Rectangle CellToRect(Point cell)
    {
        int x = cell.X * CellSize;
        int y = cell.Y * CellSize + HeaderHeight;

        return new Rectangle(x, y, CellSize, CellSize);
    }

    private void DrawSnake(Graphics g)
    {
        for (int i = 1; i < snake.Count; i++)
        {
            g.FillRectangle(Brushes.Green, CellToRect(snake[i]));
        }

        g.FillRectangle(Brushes.LimeGreen, CellToRect(snake[0]));
    }

    private void DrawApple(Graphics g)
    {
        g.FillRectangle(Brushes.Red, CellToRect(apple));
    }

    private void DrawHeader(Graphics g)
    {
        g.FillRectangle(Brushes.DarkGreen, 0, 0, BoardWidth, HeaderHeight);
        g.DrawString("Score: " + score, textFont, Brushes.White, 10, 10);
        SizeF highSize = g.MeasureString("High Score: " + highScore, textFont);
        g.DrawString("High Score: " + highScore, textFont, Brushes.White, BoardWidth - highSize.Width - 10, 10);
    }

    private void DrawCenteredLines(Graphics g, params (string Text, Font Font, Brush Brush)[] lines)
    {
        const int spacing = 10;

        SizeF[] sizes = lines.Select(l => g.MeasureString(l.Text, l.Font)).ToArray();
        float totalHeight = sizes.Sum(s => s.Height) + spacing * (lines.Length - 1);
        float y = (BoardHeight - totalHeight) / 2;

        for (int i = 0; i < lines.Length; i++)
        {
            float x = (BoardWidth - sizes[i].Width) / 2;
            g.DrawString(lines[i].Text, lines[i].Font, lines[i].Brush, x, y);
            y += sizes[i].Height + spacing;
        }
    }

    private void DrawGameInit(Graphics g) => 
        DrawCenteredLines(g,
        ("Welcome to C# Snake!", titleFont, Brushes.LimeGreen),
        ("Press either WASD or Arrow keys to move", hintFont, Brushes.Gray),
        ("Press P to Pause", hintFont, Brushes.Gray),
        ("Press H to see your highscores", hintFont, Brushes.White),
        ("Press Enter to start", textFont, Brushes.White));

    private void DrawGameOver(Graphics g) => 
        DrawCenteredLines(g,
        ("Game Over :(", titleFont, Brushes.White),
        ($"Score: {score}", textFont, Brushes.LimeGreen),
        ("Press H to see your highscores", hintFont, Brushes.Gray),
        ("Press Space to restart", hintFont, Brushes.Gray));

    private void DrawHighScores(Graphics g)
    {
        int[] scores = saveData.Highscores;
        var arr = new (string Text, Font Font, Brush Brush)[scores.Length + 2];
        arr[0] = ("HIGH SCORES", titleFont, Brushes.LimeGreen);

        for (int i = 0; i < scores.Length; i++)
        {
            string value = scores[i] > 0 ? scores[i].ToString() : "---";
            string line = $"{i + 1}. {value}";
            arr[i + 1] = (line, textFont, Brushes.White);
        }

        arr[^1] = ("Press Esc to go back", hintFont, Brushes.Gray);

        DrawCenteredLines(g, arr);
    }

    private void DrawGamePaused(Graphics g) => 
        DrawCenteredLines(g,
            ("Game Paused", titleFont, Brushes.White),
            ("Press H to see your highscores", hintFont, Brushes.Gray),
            ("Press P to continue", hintFont, Brushes.Gray));

    private int GetHighScore() => highScore = SaveData.Load().HighScore;

    private void HandleHighScores()
    {
        if (saveData.TryAddScore(score)) saveData.Save();
        highScore = saveData.HighScore;
        Invalidate();
    }
}