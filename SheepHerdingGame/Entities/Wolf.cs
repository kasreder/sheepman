using System;
using System.Drawing;
using System.Numerics;

namespace SheepHerdingGame.Entities
{
    public class Wolf : Animal
    {
        private Rectangle _forbiddenArea;

        public Wolf(Vector2 startPos, float speed, Size bounds) : base(startPos, speed, bounds)
        {
            Color = Brushes.Red;
            Radius = 10f; // Wolf size
        }

        public void SetForbiddenArea(Rectangle forbiddenArea)
        {
            _forbiddenArea = forbiddenArea;
        }

        public override void Update(float deltaTime)
        {
             // Flee Logic Update
            if (_isFleeing)
            {
                if ((DateTime.Now - _fleeStartTime).TotalSeconds >= 1.0)
                {
                    _isFleeing = false;
                    CurrentSpeed = BaseSpeed;
                }
            }
            else
            {
                 // Random direction change
                 if (_random.NextDouble() < 0.02)
                 {
                     SetRandomVelocity();
                 }
            }

            Vector2 nextPos = Position + Velocity * CurrentSpeed * deltaTime;

            // Avoid Target Area (Forbidden Area)
            // 목표 구역 안으로는 절대 들어갈 수 없다.
            // Check if next position would be inside the forbidden area
            if (_forbiddenArea.Contains((int)nextPos.X, (int)nextPos.Y))
            {
                // Bounce off the forbidden area
                // Determine which side was hit
                // Simple approach: reverse velocity if hitting.
                // Better approach: check intersection with rect bounds.

                // If moving towards the center of rect, reverse.
                Vector2 rectCenter = new Vector2(_forbiddenArea.X + _forbiddenArea.Width / 2f, _forbiddenArea.Y + _forbiddenArea.Height / 2f);
                Vector2 toCenter = rectCenter - Position;

                // If velocity is generally in direction of center, reflect
                if (Vector2.Dot(Velocity, toCenter) > 0)
                {
                     Velocity = -Velocity;
                     // Slight randomization to avoid getting stuck
                     float angle = (float)(_random.NextDouble() * 0.5 - 0.25);
                     float ca = (float)Math.Cos(angle);
                     float sa = (float)Math.Sin(angle);
                     Velocity = new Vector2(Velocity.X * ca - Velocity.Y * sa, Velocity.X * sa + Velocity.Y * ca);
                }
                 nextPos = Position + Velocity * CurrentSpeed * deltaTime; // Recalculate
            }

            // Screen Bounds Check
            if (nextPos.X < Radius || nextPos.X > _bounds.Width - Radius)
            {
                Velocity = new Vector2(-Velocity.X, Velocity.Y);
                nextPos.X = Math.Clamp(nextPos.X, Radius, _bounds.Width - Radius);
            }
            if (nextPos.Y < Radius || nextPos.Y > _bounds.Height - Radius)
            {
                Velocity = new Vector2(Velocity.X, -Velocity.Y);
                nextPos.Y = Math.Clamp(nextPos.Y, Radius, _bounds.Height - Radius);
            }

            Position = nextPos;
        }
    }
}
