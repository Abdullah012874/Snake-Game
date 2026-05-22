using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.ComponentModel;
using System.Media;

namespace SnakeGame
{
    // Main Form Class
    public class MainForm : Form
    {
        // Static variable to track the highest score across game sessions (during application run)
        private static int highestScore = 0;

        // Menu Controls
        private Label titleLabel;
        private Button startButton;
        private Button settingsButton;
        private Button instructionsButton;
        private Button highestScoreButton;
        private Button exitButton;

        // Settings Controls
        private Panel settingsPanel;
        private ComboBox difficultyComboBox;
        private ComboBox gridSizeComboBox;
        private ComboBox soundComboBox; // NEW: Sound toggle combo box
        private Button saveSettingsButton;
        private Button backToMenuButton;

        // Instructions Controls
        private Panel instructionsPanel;
        private Button backFromInstructionsButton;

        // Game Controls
        private Panel gamePanel;
        private PictureBox gameBoard;
        private Label scoreLabel;
        private Label highScoreLabel; // Dedicated label for High Score
        private Label gameOverLabel;
        private Button pauseButton;
        private Button restartButton;
        private Button backToMenuFromGameButton;
        private System.Windows.Forms.Timer gameTimer;

        // Game Variables
        private List<Point> snake;
        private Point food;
        private Direction currentDirection;
        private int score;
        private int gridSize = 20;
        private bool isGameRunning = false;
        private bool isPaused = false;

        // Game Settings
        private int gameSpeed = 150; // milliseconds
        private int initialSnakeLength = 3;
        private const int BoardDimension = 400;
        private bool soundEnabled = true; // NEW: Sound setting

        // Menu background sound
        private SoundPlayer menuMusic;
        // Food eat sound
        private SoundPlayer eatSound;
        // NEW: Game over sound
        private SoundPlayer gameOverSound;

        // Random for food generation
        private Random random = new Random();

        // Enum for directions
        private enum Direction { Up, Down, Left, Right }

        public MainForm()
        {
            SetupForm();
            InitializeMenu();
        }

        private void SetupForm()
        {
            this.Text = "Snake Game";
            this.Size = new Size(500, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(30, 30, 46);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.KeyPreview = true;
        }

        // Helper to apply common button styling
        private void StyleButton(Button btn, Color backColor)
        {
            btn.Font = new Font("Arial", 14, FontStyle.Bold);
            btn.ForeColor = Color.White;
            btn.BackColor = backColor;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Size = new Size(200, 50);
        }

        // ====================
        // MENU SECTION
        // ====================
        private void InitializeMenu()
        {
            this.Controls.Clear();
            this.Size = new Size(500, 620);

            // Title Label
            titleLabel = new Label
            {
                Text = "SNAKE GAME",
                Font = new Font("Consolas", 48, FontStyle.Bold),
                ForeColor = Color.FromArgb(166, 227, 161),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(450, 80),
                Location = new Point(25, 50)
            };

            // Start Button
            startButton = new Button { Text = "START GAME" };
            StyleButton(startButton, Color.FromArgb(137, 180, 250));
            startButton.Location = new Point(150, 160);
            startButton.Click += StartButton_Click;

            // Settings Button
            settingsButton = new Button { Text = "SETTINGS" };
            StyleButton(settingsButton, Color.FromArgb(245, 194, 231));
            settingsButton.Location = new Point(150, 220);
            settingsButton.Click += SettingsButton_Click;

            // Instructions Button
            instructionsButton = new Button { Text = "INSTRUCTIONS" };
            StyleButton(instructionsButton, Color.FromArgb(250, 179, 135));
            instructionsButton.Location = new Point(150, 280);
            instructionsButton.Click += InstructionsButton_Click;

            // Highest Score Button
            highestScoreButton = new Button { Text = "HIGH SCORE" };
            StyleButton(highestScoreButton, Color.FromArgb(100, 200, 255));
            highestScoreButton.Location = new Point(150, 340);
            highestScoreButton.Click += HighestScoreButton_Click;

            // Exit Button
            exitButton = new Button { Text = "EXIT" };
            StyleButton(exitButton, Color.FromArgb(243, 139, 168));
            exitButton.Location = new Point(150, 400);
            exitButton.Click += ExitButton_Click;

            this.Controls.Add(titleLabel);
            this.Controls.Add(startButton);
            this.Controls.Add(settingsButton);
            this.Controls.Add(instructionsButton);
            this.Controls.Add(highestScoreButton);
            this.Controls.Add(exitButton);

            // Start menu music based on sound setting
            if (soundEnabled)
            {
                StartMenuMusic();
            }
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            InitializeGame();
        }

        private void SettingsButton_Click(object sender, EventArgs e)
        {
            InitializeSettings();
        }

        private void InstructionsButton_Click(object sender, EventArgs e)
        {
            InitializeInstructions();
        }

        private void HighestScoreButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                $"The current highest score is: {highestScore}",
                "🏆 High Score",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit Game", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // ====================
        // SETTINGS SECTION
        // ====================
        private void InitializeSettings()
        {
            this.Controls.Clear();
            this.Size = new Size(500, 620); // Increased height for sound option

            settingsPanel = new Panel
            {
                Size = new Size(400, 460),
                Location = new Point((this.ClientSize.Width - 400) / 2, 40),
                BackColor = Color.FromArgb(46, 46, 66),
                Padding = new Padding(10)
            };

            Label settingsTitle = new Label
            {
                Text = "GAME SETTINGS",
                Font = new Font("Consolas", 28, FontStyle.Bold),
                ForeColor = Color.FromArgb(245, 194, 231),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(380, 50),
                Location = new Point(10, 20)
            };

            // Difficulty Setting
            Label difficultyLabel = new Label
            {
                Text = "Difficulty:",
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(150, 30),
                Location = new Point(50, 100)
            };

            difficultyComboBox = new ComboBox
            {
                Font = new Font("Arial", 14, FontStyle.Regular),
                Size = new Size(200, 30),
                Location = new Point(180, 100),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            difficultyComboBox.Items.AddRange(new object[] { "    Easy", "    Medium", "    Hard" });

            if (gameSpeed == 200)
                difficultyComboBox.SelectedIndex = 0;
            else if (gameSpeed == 150)
                difficultyComboBox.SelectedIndex = 1;
            else if (gameSpeed == 100)
                difficultyComboBox.SelectedIndex = 2;
            else
                difficultyComboBox.SelectedIndex = 1;

            // Grid Size Setting
            Label gridSizeLabel = new Label
            {
                Text = "Grid Size:",
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(150, 30),
                Location = new Point(50, 170)
            };

            gridSizeComboBox = new ComboBox
            {
                Font = new Font("Arial", 14, FontStyle.Regular),
                Size = new Size(200, 20),
                Location = new Point(180, 170),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            gridSizeComboBox.Items.AddRange(new object[] { "    Small (15x15)", "    Medium (20x20)", "    Large (25x25)" });

            if (gridSize == 15)
                gridSizeComboBox.SelectedIndex = 0;
            else if (gridSize == 20)
                gridSizeComboBox.SelectedIndex = 1;
            else if (gridSize == 25)
                gridSizeComboBox.SelectedIndex = 2;
            else
                gridSizeComboBox.SelectedIndex = 1;

            // NEW: Sound Setting
            Label soundLabel = new Label
            {
                Text = "Sound:",
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(150, 30),
                Location = new Point(50, 240)
            };

            soundComboBox = new ComboBox
            {
                Font = new Font("Arial", 14, FontStyle.Regular),
                Size = new Size(200, 30),
                Location = new Point(180, 240),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            soundComboBox.Items.AddRange(new object[] { "    ON", "    OFF" });
            soundComboBox.SelectedIndex = soundEnabled ? 0 : 1;

            // Buttons
            saveSettingsButton = new Button
            {
                Text = "SAVE SETTINGS",
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(137, 180, 250),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(250, 50),
                Location = new Point(75, 310)
            };
            saveSettingsButton.FlatAppearance.BorderSize = 0;
            saveSettingsButton.Click += SaveSettingsButton_Click;

            backToMenuButton = new Button
            {
                Text = "BACK TO MENU",
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(243, 139, 168),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(250, 50),
                Location = new Point(75, 380)
            };
            backToMenuButton.FlatAppearance.BorderSize = 0;
            backToMenuButton.Click += BackToMenuButton_Click;

            // Add controls to settings panel
            settingsPanel.Controls.Add(settingsTitle);
            settingsPanel.Controls.Add(difficultyLabel);
            settingsPanel.Controls.Add(difficultyComboBox);
            settingsPanel.Controls.Add(gridSizeLabel);
            settingsPanel.Controls.Add(gridSizeComboBox);
            settingsPanel.Controls.Add(soundLabel);
            settingsPanel.Controls.Add(soundComboBox);
            settingsPanel.Controls.Add(saveSettingsButton);
            settingsPanel.Controls.Add(backToMenuButton);

            this.Controls.Add(settingsPanel);
        }

        // Speed increase settings
        private int minGameSpeed = 50;     // Fastest possible speed (ms)
        private int speedIncreaseStep = 20; // How much speed increases each time
        private int scorePerSpeedUp = 30;   // Every 50 points → speed up


        private void SaveSettingsButton_Click(object sender, EventArgs e)
        {
            // Save difficulty setting
            switch (difficultyComboBox.SelectedIndex)
            {
                case 0:
                    gameSpeed = 200;
                    break;
                case 1:
                    gameSpeed = 150;
                    break;
                case 2:
                    gameSpeed = 100;
                    break;
            }

            // Save grid size setting
            switch (gridSizeComboBox.SelectedIndex)
            {
                case 0:
                    gridSize = 15;
                    break;
                case 1:
                    gridSize = 20;
                    break;
                case 2:
                    gridSize = 25;
                    break;
            }

            // NEW: Save sound setting
            bool newSoundSetting = soundComboBox.SelectedIndex == 0;

            // If sound was ON and now turned OFF, stop menu music
            if (soundEnabled && !newSoundSetting)
            {
                StopMenuMusic();
            }
            // If sound was OFF and now turned ON, start menu music
            else if (!soundEnabled && newSoundSetting)
            {
                StartMenuMusic();
            }

            soundEnabled = newSoundSetting;

            MessageBox.Show("Settings saved successfully!\n\nThese settings will take effect on the next game.", "Settings Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Size = new Size(500, 580);
            InitializeMenu();
        }

        private void BackToMenuButton_Click(object sender, EventArgs e)
        {
            this.Size = new Size(500, 580);
            InitializeMenu();
        }

        private void StartMenuMusic()
        {
            if (!soundEnabled) return; // Don't play if sound is disabled

            try
            {
                if (menuMusic == null)
                {
                    // Path to your sound file (.wav recommended)
                    menuMusic = new SoundPlayer("C:\\Users\\Abdullah Tanveer\\Desktop\\sGame\\mgs.wav");
                }
                menuMusic.PlayLooping(); // LOOP the sound
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading menu music:\n" + ex.Message);
            }
        }

        private void LoadGameSounds()
        {
            try
            {
                // Load eat sound
                eatSound = new SoundPlayer("C:\\Users\\Abdullah Tanveer\\Desktop\\sGame\\eatfood.wav");
                eatSound.Load(); // Preload for instant playback

                // NEW: Load game over sound
                gameOverSound = new SoundPlayer("C:\\Users\\Abdullah Tanveer\\Desktop\\sGame\\gameover.wav");
                gameOverSound.Load(); // Preload for instant playback
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading game sounds:\n" + ex.Message);
            }
        }

        private void StopMenuMusic()
        {
            if (menuMusic != null)
            {
                menuMusic.Stop();
            }
        }

        // ====================
        // INSTRUCTIONS SECTION
        // ====================
        private void InitializeInstructions()
        {
            // 1. Setup the main form properties
            this.Controls.Clear();
            this.Size = new Size(500, 620); // Keep the form size as requested

            // 2. Create the main panel for instructions
            Panel instructionsPanel = new Panel
            {
                Size = new Size(450, 550),
                // Center the panel
                Location = new Point((this.ClientSize.Width - 468) / 1, 20),
                BackColor = Color.FromArgb(46, 46, 66), // Dark background
                Padding = new Padding(10)
            };

            // 3. Create the title label
            Label instructionsTitle = new Label
            {
                Text = "🎮 HOW TO PLAY 🎮",
                Font = new Font("Consolas", 28, FontStyle.Bold),
                ForeColor = Color.FromArgb(250, 179, 135), // Contrasting title color
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(460, 40),
                Location = new Point(10, 20)
            };

            // 4. Create the instructions text box (Plain text, smaller font, no scroll bar)
            TextBox instructionsText = new TextBox
            {
                Text = @"
1. OBJECTIVE:
   - Guide your snake to eat the food (red circle) to grow longer and score points.
   - Survive as long as possible.
2. CONTROLS:
   - ARROW KEYS (↑ ↓ ← →): Change the snake's direction.
   - P KEY: Pause / Resume the game.
   - SPACEBAR: Restart the game after it ends.
   - ESC KEY: Return to the Main Menu.
3. SCORING & HIGH SCORE:
   - Each food item is worth 10 points.
   - Your highest score is saved for the current session.
4. ENDGAME:
   - The game ENDS immediately if the snake hits the boundary walls.
   - The game also ENDS if the snake collides with its own body.",

                Font = new Font("Consolas", 11, FontStyle.Regular), // Decreased font size to 11
                ForeColor = Color.White, // Changed to simple white text as requested
                BackColor = Color.FromArgb(46, 46, 66),
                Multiline = true,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                Size = new Size(440, 380), // Adjusted height to prevent scroll bar
                Location = new Point(10, 80),
                ScrollBars = ScrollBars.None // Explicitly removed scroll bar
            };

            // 5. Create the 'Back to Menu' button
            backFromInstructionsButton = new Button
            {
                Text = "← BACK TO MENU",
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(243, 139, 168),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(220, 50),
                // Center the button horizontally at the bottom of the panel
                Location = new Point((instructionsPanel.Width - 220) / 2, instructionsPanel.Height - 70)
            };

            // Customize button appearance and add event handler
            backFromInstructionsButton.FlatAppearance.BorderSize = 0;
            backFromInstructionsButton.Click += BackFromInstructionsButton_Click;

            // 6. Add controls to the panel
            instructionsPanel.Controls.Add(instructionsTitle);
            instructionsPanel.Controls.Add(instructionsText);
            instructionsPanel.Controls.Add(backFromInstructionsButton);

            // 7. Add the panel to the form
            this.Controls.Add(instructionsPanel);
        }

        private void BackFromInstructionsButton_Click(object sender, EventArgs e)
        {
            this.Size = new Size(500, 580);
            InitializeMenu();
        }

        // ====================
        // GAME SECTION
        // ====================
        private void InitializeGame()
        {
            if (gameTimer != null)
            {
                gameTimer.Stop();
            }

            LoadGameSounds(); // Now loads both eat sound and game over sound
            this.Size = new Size(BoardDimension + 100, BoardDimension + 140);

            // Initialize game state
            snake = new List<Point>();
            currentDirection = Direction.Right;
            score = 0;
            isGameRunning = true;
            isPaused = false;

            int panelWidth = BoardDimension + 80;
            int panelX = (this.ClientSize.Width - panelWidth) / 2;
            int boardX = 40;
            int boardY = 50;

            // Create game panel
            gamePanel = new Panel
            {
                Size = new Size(panelWidth, this.ClientSize.Height),
                Location = new Point(panelX, 0),
                BackColor = Color.FromArgb(30, 30, 46)
            };

            // Create game board
            gameBoard = new PictureBox
            {
                Size = new Size(BoardDimension, BoardDimension),
                Location = new Point(boardX, boardY),
                BackColor = Color.Black,
                BorderStyle = BorderStyle.FixedSingle,
                TabStop = true,
            };
            gameBoard.Paint += GameBoard_Paint;

            // Current Score Label (Left side)
            scoreLabel = new Label
            {
                Text = "SCORE: 0",
                Font = new Font("Consolas", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(166, 227, 161),
                TextAlign = ContentAlignment.MiddleLeft,
                Size = new Size(BoardDimension / 2, 30),
                Location = new Point(boardX, 10)
            };

            // NEW: High Score Label (Right side)
            highScoreLabel = new Label
            {
                // *Correctly initializes the High Score text*
                Text = $"HIGH SCORE: {highestScore}",
                Font = new Font("Consolas", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(250, 179, 135), // Different color for high score
                TextAlign = ContentAlignment.MiddleRight,
                Size = new Size(BoardDimension / 2, 30), // Correct X position to place it right after scoreLabel
                Location = new Point(boardX + BoardDimension / 2, 10)
            };

            // Game Over Label (Positioned centrally over the board)
            gameOverLabel = new Label
            {
                Text = "GAME ENDED!",
                Font = new Font("Consolas", 24, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 0, 0, 150),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(BoardDimension - 50, 200),
                Location = new Point(boardX + 25, boardY + 100),
                Visible = false
            };

            // Buttons
            pauseButton = new Button
            {
                Text = "PAUSE (P)",
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(245, 194, 231),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(110, 30),
                Location = new Point(boardX, BoardDimension + 60)
            };
            pauseButton.FlatAppearance.BorderSize = 0;
            pauseButton.Click += PauseButton_Click;

            restartButton = new Button
            {
                Text = "RESTART",
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(137, 180, 250),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(110, 30),
                Location = new Point(boardX + 135, BoardDimension + 60)
            };
            restartButton.FlatAppearance.BorderSize = 0;
            restartButton.Click += RestartButton_Click;

            backToMenuFromGameButton = new Button
            {
                Text = "MENU (ESC)",
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(250, 179, 135),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(110, 30),
                Location = new Point(boardX + 270, BoardDimension + 60)
            };
            backToMenuFromGameButton.FlatAppearance.BorderSize = 0;
            backToMenuFromGameButton.Click += BackToMenuFromGameButton_Click;

            // Add controls to game panel
            gamePanel.Controls.Add(scoreLabel);
            gamePanel.Controls.Add(highScoreLabel); // Added High Score Label
            gamePanel.Controls.Add(gameBoard);
            gamePanel.Controls.Add(gameOverLabel);
            gamePanel.Controls.Add(pauseButton);
            gamePanel.Controls.Add(restartButton);
            gamePanel.Controls.Add(backToMenuFromGameButton);

            // Ensure gameOverLabel is always on top of the gameBoard.
            gameOverLabel.BringToFront();

            this.Controls.Clear();
            this.Controls.Add(gamePanel);

            InitializeSnake();
            GenerateFood();

            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = gameSpeed;
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();

            this.Focus();
            StopMenuMusic();
        }

        private void InitializeSnake()
        {
            snake.Clear();
            int startX = gridSize / 2;
            int startY = gridSize / 2;

            for (int i = 0; i < initialSnakeLength; i++)
            {
                snake.Add(new Point(startX - i, startY));
            }
        }

        private void GenerateFood()
        {
            int maxCoord = gridSize;
            do
            {
                food = new Point(
                    random.Next(0, maxCoord),
                    random.Next(0, maxCoord)
                );
            } while (snake.Contains(food));
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (!isGameRunning || isPaused) return;

            MoveSnake();
            CheckCollisions();
            gameBoard.Invalidate();
        }

        private void MoveSnake()
        {
            Point newHead = snake[0];

            switch (currentDirection)
            {
                case Direction.Up:
                    newHead = new Point(newHead.X, newHead.Y - 1);
                    break;
                case Direction.Down:
                    newHead = new Point(newHead.X, newHead.Y + 1);
                    break;
                case Direction.Left:
                    newHead = new Point(newHead.X - 1, newHead.Y);
                    break;
                case Direction.Right:
                    newHead = new Point(newHead.X + 1, newHead.Y);
                    break;
            }

            snake.Insert(0, newHead);

            if (newHead == food)
            {
                score += 10;
                scoreLabel.Text = $"SCORE: {score}";

                // 🔥 SPEED INCREASE LOGIC
                if (score % scorePerSpeedUp == 0 && gameTimer.Interval > minGameSpeed)
                {
                    gameTimer.Interval -= speedIncreaseStep;
                }

                if (soundEnabled)
                {
                    eatSound?.Play();
                }

                GenerateFood();
            }

            else
            {
                snake.RemoveAt(snake.Count - 1);
            }
        }

        private void CheckCollisions()
        {
            Point head = snake[0];

            // Check wall collision
            if (head.X < 0 || head.X >= gridSize || head.Y < 0 || head.Y >= gridSize)
            {
                GameOver();
                return;
            }

            // Check self collision (skip first segment)
            for (int i = 1; i < snake.Count; i++)
            {
                if (head == snake[i])
                {
                    GameOver();
                    return;
                }
            }
        }

        private void GameOver()
        {
            isGameRunning = false;
            gameTimer.Stop();

            // Play game over sound if sound is enabled
            if (soundEnabled)
            {
                gameOverSound?.Play();
            }

            // Update High Score Logic
            bool newHighScore = false;
            if (score > highestScore)
            {
                highestScore = score;
                newHighScore = true;
                // Update the dedicated High Score label
                highScoreLabel.Text = $"HIGH SCORE: {highestScore}";
            }

            // Set Z-order and visibility
            gameOverLabel.BringToFront();
            gameOverLabel.Visible = true;

            // Construct the detailed message for the game over screen
            string message = "GAME ENDED!\n";
            if (newHighScore)
            {
                gameOverLabel.Font = new Font("Consolas", 16, FontStyle.Bold);
                message += "NEW HIGH SCORE!\n";
            }
            else
            {
                gameOverLabel.Font = new Font("Consolas", 20, FontStyle.Bold);
            }
            message += $"Score: {score}\n";
            message += $"High Score: {highestScore}\n";
            message += "Press SPACE to Restart";
            gameOverLabel.Text = message;
            gameOverLabel.ForeColor = Color.FromArgb(243, 139, 168);
        }

        private void GameBoard_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            float scaleX = (float)gameBoard.Width / gridSize;
            float scaleY = (float)gameBoard.Height / gridSize;

            // Draw snake
            for (int i = 0; i < snake.Count; i++)
            {
                Color snakeColor;
                if (i == 0)
                {
                    snakeColor = Color.FromArgb(137, 180, 250); // Head color
                }
                else
                {
                    int colorValue = Math.Max(100, 250 - (i * 8));
                    snakeColor = Color.FromArgb(100, colorValue, 200); // Body color gradient
                }

                float margin = 1;
                g.FillRectangle(new SolidBrush(snakeColor),
                    snake[i].X * scaleX + margin,
                    snake[i].Y * scaleY + margin,
                    scaleX - 2 * margin,
                    scaleY - 2 * margin);
            }

            // Draw food
            using (Brush foodBrush = new SolidBrush(Color.FromArgb(243, 139, 168)))
            {
                float margin = 4;
                g.FillEllipse(foodBrush,
                    food.X * scaleX + margin,
                    food.Y * scaleY + margin,
                    scaleX - 2 * margin,
                    scaleY - 2 * margin);
            }
        }

        // Keyboard controls
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (!isGameRunning)
            {
                if (e.KeyCode == Keys.Space)
                {
                    InitializeGame();
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    if (gameTimer != null)
                    {
                        gameTimer.Stop();
                    }
                    this.Size = new Size(500, 580);
                    InitializeMenu();
                }
                return;
            }

            switch (e.KeyCode)
            {
                case Keys.Up:
                    if (currentDirection != Direction.Down)
                        currentDirection = Direction.Up;
                    break;
                case Keys.Down:
                    if (currentDirection != Direction.Up)
                        currentDirection = Direction.Down;
                    break;
                case Keys.Left:
                    if (currentDirection != Direction.Right)
                        currentDirection = Direction.Left;
                    break;
                case Keys.Right:
                    if (currentDirection != Direction.Left)
                        currentDirection = Direction.Right;
                    break;
                case Keys.P:
                    TogglePause();
                    break;
                case Keys.Escape:
                    BackToMenuFromGameButton_Click(this, EventArgs.Empty);
                    break;
            }
            e.Handled = true;
        }

        private void TogglePause()
        {
            if (!isGameRunning) return;

            isPaused = !isPaused;
            pauseButton.Text = isPaused ? "RESUME (P)" : "PAUSE (P)";

            if (isPaused)
            {
                gameTimer.Stop();
                // Temporarily display pause message
                gameOverLabel.Text = "GAME PAUSED\nPress P or RESUME";
                gameOverLabel.BringToFront();
                gameOverLabel.Visible = true;
                gameOverLabel.ForeColor = Color.FromArgb(250, 179, 135);
            }
            else
            {
                gameTimer.Start();
                gameOverLabel.Visible = false;
                // Reset font for next game over state
                gameOverLabel.Font = new Font("Consolas", 24, FontStyle.Bold);
                gameOverLabel.Text = "GAME ENDED!";
                gameOverLabel.ForeColor = Color.FromArgb(243, 139, 168);
            }
        }

        private void PauseButton_Click(object sender, EventArgs e)
        {
            TogglePause();
        }

        private void RestartButton_Click(object sender, EventArgs e)
        {
            InitializeGame();
        }

        private void BackToMenuFromGameButton_Click(object sender, EventArgs e)
        {
            if (gameTimer != null)
            {
                gameTimer.Stop();
            }
            this.Size = new Size(500, 580);
            InitializeMenu();
        }
    }

    // Program entry point
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
