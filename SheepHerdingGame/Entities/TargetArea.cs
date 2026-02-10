using System;
using System.Drawing;

namespace SheepHerdingGame.Entities
{
    public class TargetArea
    {
        public Rectangle Bounds { get; private set; }
        private Random _random = new Random();
        private Size _screenSize;

        public TargetArea(Size screenSize)
        {
            _screenSize = screenSize;
        }

        public void Generate(int level)
        {
            float minPercent, maxPercent;

            if (level < 10)
            {
                minPercent = 0.15f;
                maxPercent = 0.20f;
            }
            else
            {
                minPercent = 0.10f;
                maxPercent = 0.15f;
            }

            // Calculate random size
            int width = (int)(_screenSize.Width * (minPercent + _random.NextDouble() * (maxPercent - minPercent)));
            int height = (int)(_screenSize.Height * (minPercent + _random.NextDouble() * (maxPercent - minPercent)));

            // Calculate random position
            int x = _random.Next(0, _screenSize.Width - width);
            int y = _random.Next(0, _screenSize.Height - height);

            Bounds = new Rectangle(x, y, width, height);
        }

        public void Draw(Graphics g)
        {
            // Green rectangle
            using (Brush brush = new SolidBrush(Color.FromArgb(100, 0, 255, 0))) // Semi-transparent green
            {
                g.FillRectangle(brush, Bounds);
            }
            g.DrawRectangle(Pens.Green, Bounds);
        }
    }
}
