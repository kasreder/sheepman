using System;
using System.Drawing;
using System.Numerics;

namespace SheepHerdingGame.Entities
{
    public class Sheep : Animal
    {
        private bool _isInTargetArea = false;
        private Rectangle _targetArea;

        public Sheep(Vector2 startPos, Size bounds) : base(startPos, 100f, bounds) // Default speed 100
        {
            Color = Brushes.White;
            Radius = 8f; // Sheep size
        }

        public void SetTargetArea(Rectangle targetArea)
        {
            _targetArea = targetArea;
        }

        public override void Update(float deltaTime)
        {
            // Base update handles movement and screen bounds
            // But we need custom logic for Target Area constraint

            // Flee Logic Update (copied from base or reuse base?)
            // Base.Update handles movement based on velocity.
            // We need to intervene if in target area.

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

            // Move
            Vector2 nextPos = Position + Velocity * CurrentSpeed * deltaTime;

            // Check if currently inside target area
            if (!_isInTargetArea && _targetArea.Contains((int)Position.X, (int)Position.Y))
            {
                _isInTargetArea = true;
            }

            if (_isInTargetArea)
            {
                // Constrain to Target Area
                // 목표구역 안으로 진입할 경우, 그 안에서만 랜덤한 방향으로 움직인다.
                if (nextPos.X < _targetArea.Left + Radius || nextPos.X > _targetArea.Right - Radius)
                {
                    Velocity = new Vector2(-Velocity.X, Velocity.Y);
                    nextPos.X = Math.Clamp(nextPos.X, _targetArea.Left + Radius, _targetArea.Right - Radius);
                }
                 if (nextPos.Y < _targetArea.Top + Radius || nextPos.Y > _targetArea.Bottom - Radius)
                {
                    Velocity = new Vector2(Velocity.X, -Velocity.Y);
                    nextPos.Y = Math.Clamp(nextPos.Y, _targetArea.Top + Radius, _targetArea.Bottom - Radius);
                }
                Position = nextPos;
            }
            else
            {
                // Normal screen bounds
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

        public bool IsInTarget()
        {
             return _isInTargetArea;
        }
    }
}
