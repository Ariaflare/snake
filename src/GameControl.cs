using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class GameControl : UserControl
{
    private PictureBox pbGameArea;
    private Timer gameTimer;
    private Label lblScore;
    private Button btnQuit;

    private List<Point> snake;
    private Point food;
    private int direction; // 0: up, 1: right, 2: down, 3: left
    private bool gameOver;
    private int score;
    private bool isPaused;
    private Image foodSpriteSheet;
    private int foodSpriteIndex;
    private int numberOfFoodSprites;
    private int foodSpriteWidth;
    private int foodSpriteHeight;
    private Image groundTexture;
    private Image snakeSpriteSheet;

    public event EventHandler GameOver;

    public GameControl()
    {
        Dock = DockStyle.Fill;
        BackColor = Color.Black;

        // Score Label
        lblScore = new Label();
        lblScore.Font = new Font("Arial", 16, FontStyle.Bold);
        lblScore.ForeColor = Color.White;
        lblScore.AutoSize = false;
        lblScore.TextAlign = ContentAlignment.MiddleCenter;
        lblScore.Size = new Size(820, 30);
        lblScore.Location = new Point(0, 10);
        Controls.Add(lblScore);

        // Game Area
        pbGameArea = new PictureBox();
        pbGameArea.Size = new Size(400, 400);
        pbGameArea.BackColor = Color.DarkGray;
        pbGameArea.Paint += PbGameArea_Paint;
        Controls.Add(pbGameArea);

        gameTimer = new Timer();
        gameTimer.Interval = 200; // Snake speed
        gameTimer.Tick += GameTimer_Tick;

        Resize += (sender, e) =>
        {
            pbGameArea.Location = new Point((Width - pbGameArea.Width) / 2, (Height - pbGameArea.Height) / 2);
            lblScore.Size = new Size(Width, 30);
            if (btnQuit != null)
            {
                btnQuit.Location = new Point((Width - btnQuit.Width) / 2, (Height - btnQuit.Height) / 2 + 50);
            }
        };

        // Quit Button
        btnQuit = new Button();
        btnQuit.Text = "Quit Game";
        btnQuit.Size = new Size(150, 40);
        btnQuit.BackColor = Color.Red;
        btnQuit.ForeColor = Color.White;
        btnQuit.Font = new Font("Arial", 12, FontStyle.Bold);
        btnQuit.Visible = false;
        btnQuit.Click += (sender, e) => GameOver?.Invoke(this, EventArgs.Empty);
        Controls.Add(btnQuit);

        try
        {
            foodSpriteSheet = Image.FromFile("asset/Food_2.png");
            // Calculate number of sprites based on total width and individual sprite width
            // With 3791px total width and 22 sprites: ~172px per sprite
            numberOfFoodSprites = 22; // Explicitly set to 22 since we know there are 22 food items
            foodSpriteWidth = foodSpriteSheet.Width / numberOfFoodSprites; // ~172px
            foodSpriteHeight = foodSpriteSheet.Height; // 161px
        }
        catch (Exception ex)
        {
            MessageBox.Show("Failed to load food sprite sheet: " + ex.Message);
            foodSpriteSheet = null;
        }

        try
        {
            groundTexture = Image.FromFile("asset/ground.png");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Failed to load ground texture: " + ex.Message);
            groundTexture = null;
        }

        try
        {
            snakeSpriteSheet = Image.FromFile("asset/Snake.png");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Failed to load snake sprite sheet: " + ex.Message);
            snakeSpriteSheet = null;
        }
    }

    public void StartGame()
    {
        snake = new List<Point>();
        // Initialize with 3 segments, with the head at position (12, 10), body at (11, 10), tail at (10, 10)
        // The snake is moving right, so we place segments going from left to right
        snake.Add(new Point(12, 10)); // Head
        snake.Add(new Point(11, 10)); // Body
        snake.Add(new Point(10, 10)); // Tail
        direction = 1; // Start moving right
        gameOver = false;
        score = 0;
        lblScore.Text = "Score: 0";
        isPaused = false;
        btnQuit.Visible = false;
        gameTimer.Interval = 200;

        PlaceFood();

        gameTimer.Start();
        Focus();
    }

    private void UpdateScore(int amount)
    {
        int oldScore = score;
        score += amount;
        lblScore.Text = "Score: " + score;

        if (score / 500 > oldScore / 500)
        {
            gameTimer.Interval = Math.Max(50, gameTimer.Interval - 5);
        }
    }

    private void PlaceFood()
    {
        Random rand = new Random();
        if (foodSpriteSheet != null)
        {
            foodSpriteIndex = rand.Next(0, numberOfFoodSprites);
        }

        Point newFoodPosition;
        do
        {
            int x = rand.Next(0, pbGameArea.Width / 20);
            int y = rand.Next(0, pbGameArea.Height / 20);
            newFoodPosition = new Point(x, y);
        } while (snake.Contains(newFoodPosition));
        food = newFoodPosition;
    }

    private void GameTimer_Tick(object sender, EventArgs e)
    {
        if (isPaused)
        {
            return;
        }

        if (gameOver)
        {
            gameTimer.Stop();
            GameOver?.Invoke(this, EventArgs.Empty);
            return;
        }

        UpdateScore(1);
        MoveSnake();
        CheckCollision();
        pbGameArea.Invalidate(); // Redraw the game area
    }

    private void MoveSnake()
    {
        Point head = snake[0];
        Point newHead = head;

        switch (direction)
        {
            case 0: newHead.Y--; break; // Up
            case 1: newHead.X++; break; // Right
            case 2: newHead.Y++; break; // Down
            case 3: newHead.X--; break; // Left
        }

        snake.Insert(0, newHead);

        if (newHead == food)
        {
            UpdateScore(100);
            PlaceFood();
        }
        else
        {
            snake.RemoveAt(snake.Count - 1);
        }
    }

    private void CheckCollision()
    {
        Point head = snake[0];

        if (head.X < 0 || head.X >= pbGameArea.Width / 20 || head.Y < 0 || head.Y >= pbGameArea.Height / 20)
        {
            gameOver = true;
        }

        for (int i = 1; i < snake.Count; i++)
        {
            if (head == snake[i])
            {
                gameOver = true;
                return;
            }
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        switch (e.KeyCode)
        {
            case Keys.Up: case Keys.W: if (direction != 2) direction = 0; break;
            case Keys.Right: case Keys.D: if (direction != 3) direction = 1; break;
            case Keys.Down: case Keys.S: if (direction != 0) direction = 2; break;
            case Keys.Left: case Keys.A: if (direction != 1) direction = 3; break;
            case Keys.Escape:
                isPaused = !isPaused;
                btnQuit.Visible = isPaused;
                if (isPaused)
                {
                    btnQuit.BringToFront();
                }
                pbGameArea.Invalidate();
                break;
        }
    }

    private void PbGameArea_Paint(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;

        // Draw ground texture as background
        if (groundTexture != null)
        {
            using (TextureBrush groundBrush = new TextureBrush(groundTexture))
            {
                g.FillRectangle(groundBrush, 0, 0, pbGameArea.Width, pbGameArea.Height);
            }
        }
        else
        {
            // Fallback to dark gray if ground texture fails to load
            g.FillRectangle(Brushes.DarkGray, 0, 0, pbGameArea.Width, pbGameArea.Height);
        }

        // Draw the snake with different sprites for head, body, and tail
        if (snakeSpriteSheet != null && snake.Count > 0)
        {
            // Draw the body segments (middle segments) - sprite at x=0
            for (int i = 1; i < snake.Count - 1; i++)
            {
                Rectangle srcRect = new Rectangle(0, 0, 40, 40); // Body is at x=0
                Rectangle destRect = new Rectangle(snake[i].X * 20, snake[i].Y * 20, 20, 20);
                g.DrawImage(snakeSpriteSheet, destRect, srcRect, GraphicsUnit.Pixel);
            }

            // Draw the tail (last segment) - sprite at x=80 with rotation based on direction
            if (snake.Count > 1)
            {
                Rectangle srcRect = new Rectangle(80, 0, 40, 40); // Tail is at x=80
                Rectangle destRect = new Rectangle(snake[snake.Count - 1].X * 20, snake[snake.Count - 1].Y * 20, 20, 20);
                
                // Determine the tail's direction based on the relative position of the second-to-last segment
                // The tail points toward the segment in front of it (same logic as head but for tail's position)
                int tailDirection = 1; // Default to right
                if (snake.Count >= 2)
                {
                    Point tailPos = snake[snake.Count - 1];
                    Point secondLastPos = snake[snake.Count - 2];
                    
                    // Determine direction from tail to the segment in front of it
                    if (secondLastPos.X > tailPos.X) // Segment in front is to the right
                    {
                        tailDirection = 1; // Tail faces right
                    }
                    else if (secondLastPos.X < tailPos.X) // Segment in front is to the left
                    {
                        tailDirection = 3; // Tail faces left
                    }
                    else if (secondLastPos.Y > tailPos.Y) // Segment in front is below
                    {
                        tailDirection = 2; // Tail faces down
                    }
                    else if (secondLastPos.Y < tailPos.Y) // Segment in front is above
                    {
                        tailDirection = 0; // Tail faces up
                    }
                }
                
                // Save the current transformation matrix
                System.Drawing.Drawing2D.Matrix transformMatrix = g.Transform;
                
                // Calculate the center point of the destination rectangle for rotation
                float centerX = destRect.X + destRect.Width / 2.0f;
                float centerY = destRect.Y + destRect.Height / 2.0f;
                
                // Move the transformation origin to the center of the destination rectangle
                g.TranslateTransform(centerX, centerY);
                
                // The tail should face opposite to where the second-to-last segment is going
                // Since the tail sprite is facing right by default, apply rotation accordingly
                switch (tailDirection)
                {
                    case 0: // Tail should face up - 270 degrees clockwise (or -90)
                        g.RotateTransform(270);
                        break;
                    case 1: // Tail should face right - no rotation
                        break;
                    case 2: // Tail should face down - 90 degrees clockwise
                        g.RotateTransform(90);
                        break;
                    case 3: // Tail should face left - 180 degrees
                        g.RotateTransform(180);
                        break;
                }
                
                // Move the transformation origin back to the top-left corner
                g.TranslateTransform(-centerX, -centerY);
                
                // Draw the rotated image
                g.DrawImage(snakeSpriteSheet, destRect, srcRect, GraphicsUnit.Pixel);
                
                // Restore the original transformation matrix
                g.Transform = transformMatrix;
            }

            // Draw the head (first segment) - sprite at x=40 with rotation based on direction
            if (snake.Count > 0)
            {
                Rectangle srcRect = new Rectangle(40, 0, 40, 40); // Head is at x=40
                Rectangle destRect = new Rectangle(snake[0].X * 20, snake[0].Y * 20, 20, 20);
                
                // Save the current transformation matrix
                System.Drawing.Drawing2D.Matrix transformMatrix = g.Transform;
                
                // Calculate the center point of the destination rectangle for rotation
                float centerX = destRect.X + destRect.Width / 2.0f;
                float centerY = destRect.Y + destRect.Height / 2.0f;
                
                // Move the transformation origin to the center of the destination rectangle
                g.TranslateTransform(centerX, centerY);
                
                // Since the sprite is facing right by default, adjust the rotation accordingly:
                // Up (direction 0): needs -90 degrees (or 270) to face up
                // Right (direction 1): no rotation needed
                // Down (direction 2): needs 90 degrees to face down
                // Left (direction 3): needs 180 degrees to face left
                switch (direction)
                {
                    case 0: // Up - 270 degrees clockwise (or -90)
                        g.RotateTransform(270);
                        break;
                    case 1: // Right - no rotation
                        break;
                    case 2: // Down - 90 degrees clockwise
                        g.RotateTransform(90);
                        break;
                    case 3: // Left - 180 degrees
                        g.RotateTransform(180);
                        break;
                }
                
                // Move the transformation origin back to the top-left corner
                g.TranslateTransform(-centerX, -centerY);
                
                // Draw the rotated image
                g.DrawImage(snakeSpriteSheet, destRect, srcRect, GraphicsUnit.Pixel);
                
                // Restore the original transformation matrix
                g.Transform = transformMatrix;
            }
        }
        else
        {
            // Fallback: draw snake as green rectangles
            foreach (Point p in snake)
            {
                g.FillRectangle(Brushes.Green, p.X * 20, p.Y * 20, 20, 20);
            }
        }

        if (foodSpriteSheet != null)
        {
            Rectangle srcRect = new Rectangle(foodSpriteIndex * foodSpriteWidth, 0, foodSpriteWidth, foodSpriteHeight);
            Rectangle destRect = new Rectangle(food.X * 20, food.Y * 20, 20, 20);
            g.DrawImage(foodSpriteSheet, destRect, srcRect, GraphicsUnit.Pixel);
        }
        else
        {
            g.FillRectangle(Brushes.Red, food.X * 20, food.Y * 20, 20, 20);
        }

        if (isPaused)
        {
            using (Font font = new Font("Arial", 24))
            {
                string pauseMessage = "Paused";
                SizeF messageSize = g.MeasureString(pauseMessage, font);
                PointF messageLocation = new PointF((pbGameArea.Width - messageSize.Width) / 2, (pbGameArea.Height - messageSize.Height) / 2);
                g.DrawString(pauseMessage, font, Brushes.White, messageLocation);
            }
        }
    }
    
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            foodSpriteSheet?.Dispose();
            groundTexture?.Dispose();
            snakeSpriteSheet?.Dispose();
        }
        base.Dispose(disposing);
    }

    protected override bool IsInputKey(Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Up:
            case Keys.Down:
            case Keys.Left:
            case Keys.Right:
                return true;
            default:
                return base.IsInputKey(keyData);
        }
    }
}
