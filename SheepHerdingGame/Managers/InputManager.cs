using System;
using System.Drawing;
using System.Windows.Forms;

namespace SheepHerdingGame.Managers
{
    public class InputManager
    {
        private EntityManager _entityManager;

        public InputManager(EntityManager entityManager)
        {
            _entityManager = entityManager;
        }

        public void HandleMouseClick(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _entityManager.HandleClick(e.Location);
            }
        }
    }
}
