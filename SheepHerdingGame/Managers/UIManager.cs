using System;
using System.Drawing;
using System.Windows.Forms;

namespace SheepHerdingGame.Managers
{
    public class UIManager
    {
        private GameManager _gameManager;
        private Font _font;
        private Brush _brush;

        public UIManager(GameManager gameManager)
        {
            _gameManager = gameManager;
            _font = new Font("Arial", 16);
            _brush = Brushes.White;
        }

        public void Draw(Graphics g)
        {
            // Draw Stats
            // Level: Current Level
            // Target: Count
            // Live: Count
            // Death: Count

            string stats = $"Level: {_gameManager.Level}   Target: {_gameManager.TargetCount}   Live: {_gameManager.LiveCount}   Death: {_gameManager.DeathCount}";
            g.DrawString(stats, _font, _brush, new PointF(10, 10));
        }

        public void ShowLevelClear()
        {
            // ‘레벨 클리어’ 창과 확인 버튼이 뜬다. 확인 버튼을 누르면 다음 레벨이 시작된다.
            DialogResult result = MessageBox.Show($"Level {_gameManager.Level} Clear!", "Level Clear", MessageBoxButtons.OK);
            if (result == DialogResult.OK)
            {
                _gameManager.NextLevel();
            }
        }

        public void ShowGameOver()
        {
            // ‘게임 패배’ 창이 뜨면서 게임이 종료된다. ‘게임 패배’ 창에는 다시하기 버튼이 있으며 플레이어가 이 버튼을 누르면 해당 레벨을 다시 시작한다.
            DialogResult result = MessageBox.Show("Game Over! Try again?", "Game Over", MessageBoxButtons.RetryCancel);
            if (result == DialogResult.Retry)
            {
                _gameManager.RestartLevel();
            }
            else
            {
                Application.Exit();
            }
        }
    }
}
