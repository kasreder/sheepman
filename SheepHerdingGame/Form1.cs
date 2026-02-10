using System;
using System.Drawing;
using System.Windows.Forms;
using SheepHerdingGame.Managers;

namespace SheepHerdingGame
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer _gameTimer;
        private EntityManager _entityManager;
        private InputManager _inputManager;
        private UIManager _uiManager;

        public Form1()
        {
            InitializeComponent();

            // Setup Window
            this.Text = "Sheep Herding Game";
            this.ClientSize = new Size(1024, 768);
            this.DoubleBuffered = true;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Initialize Managers
            _entityManager = new EntityManager();
            // Pass the singleton instance to UIManager
            _uiManager = new UIManager(GameManager.Instance);

            // Initialize GameManager with dependencies
            GameManager.Instance.Initialize(this.ClientSize, _entityManager, _uiManager);

            // Input Manager
            _inputManager = new InputManager(_entityManager);

            // Setup Game Loop
            _gameTimer = new System.Windows.Forms.Timer();
            _gameTimer.Interval = 16; // ~60 FPS
            _gameTimer.Tick += GameLoop;
            _gameTimer.Start();

            // Input Event
            this.MouseClick += (s, e) => _inputManager.HandleMouseClick(e);
        }

        private void GameLoop(object? sender, EventArgs e)
        {
            // Fixed DeltaTime for simplicity (16ms = 0.016s)
            float deltaTime = 0.016f;

            GameManager.Instance.Update(deltaTime);

            // Request Redraw
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Background is drawn by form, but we can clear it to black
            g.Clear(Color.Black);

            // Draw Game
            GameManager.Instance.Draw(g);
        }
    }
}
