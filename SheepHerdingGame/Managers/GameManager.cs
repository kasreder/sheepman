using System;
using System.Drawing;
using System.Windows.Forms;
using SheepHerdingGame.Entities;

namespace SheepHerdingGame.Managers
{
    public class GameManager
    {
        private static GameManager _instance;
        public static GameManager Instance => _instance ??= new GameManager();

        // Game State
        public int Level { get; private set; } = 1;
        public int TargetCount { get; private set; }
        public int LiveCount { get; private set; }
        public int DeathCount { get; private set; }
        public int InitialSheepCount { get; private set; }

        public bool IsGameOver { get; private set; } = false;
        public bool IsLevelClear { get; private set; } = false;

        private EntityManager _entityManager;
        private UIManager _uiManager;
        private Size _screenSize;

        private GameManager() { }

        public void Initialize(Size screenSize, EntityManager entityManager, UIManager uiManager)
        {
            _screenSize = screenSize;
            _entityManager = entityManager;
            _uiManager = uiManager;
            StartLevel(1);
        }

        public void StartLevel(int level)
        {
            Level = level;
            IsGameOver = false;
            IsLevelClear = false;
            LiveCount = 0;
            DeathCount = 0;

            // Calculate Counts
            InitialSheepCount = 2 + (Level - 1);
            if (InitialSheepCount > 10) InitialSheepCount = 10;

            TargetCount = (int)(InitialSheepCount * 0.7f);
            // Ensure at least 1 if >0 sheep
            if (TargetCount == 0 && InitialSheepCount > 0) TargetCount = 1;

            _entityManager.InitializeLevel(Level, InitialSheepCount, _screenSize);
        }

        public void Update(float deltaTime)
        {
            if (IsGameOver || IsLevelClear) return;

            _entityManager.Update(deltaTime);

            // Check Win/Loss conditions
            LiveCount = _entityManager.GetSheepInTargetCount();
            DeathCount = _entityManager.GetDeadSheepCount();

            // Win Condition
            if (LiveCount >= TargetCount)
            {
                IsLevelClear = true;
                _uiManager.ShowLevelClear();
            }

            // Loss Condition
            // Death >= 30% of initial sheep
            int maxDeath = (int)(InitialSheepCount * 0.3f);
            if (DeathCount >= maxDeath && maxDeath > 0) // Ensure at least 1 death triggers if 30% allows it. Actually, if 30% is 0, any death triggers?
            // "30% 이상이 되면" -> >= 30%.
            // If Initial is 2. 30% is 0.6. So 1 death is > 0.6. So 1 death is lose.
            // If Initial is 10. 30% is 3. So 3 deaths is lose.
            {
                 IsGameOver = true;
                 _uiManager.ShowGameOver();
            }
             else if (DeathCount > 0 && maxDeath == 0) // Special case for small numbers where 30% < 1
            {
                 IsGameOver = true;
                 _uiManager.ShowGameOver();
            }
        }

        public void Draw(Graphics g)
        {
            _entityManager.Draw(g);
            _uiManager.Draw(g);
        }

        public void RestartLevel()
        {
            StartLevel(Level);
        }

        public void NextLevel()
        {
            StartLevel(Level + 1);
        }
    }
}
