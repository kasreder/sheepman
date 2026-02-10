using System;
using System.Drawing;
using System.Numerics;

namespace SheepHerdingGame.Entities
{
    public abstract class Animal
    {
        public Vector2 Position { get; set; }
        public Vector2 Velocity { get; set; }
        public float BaseSpeed { get; set; }
        public float CurrentSpeed { get; set; }
        public float Radius { get; set; } = 10f;
        public Brush Color { get; set; } = Brushes.Gray;

        protected Random _random = new Random();
        protected Size _bounds;

        // Flee state variables
        protected bool _isFleeing = false;
        protected DateTime _fleeStartTime;
        protected const double FleeDuration = 1.0; // 1 second

        public Animal(Vector2 startPos, float speed, Size bounds)
        {
            Position = startPos;
            BaseSpeed = speed;
            CurrentSpeed = speed;
            _bounds = bounds;

            // Initial random velocity
            SetRandomVelocity();
        }

        protected void SetRandomVelocity()
        {
            float angle = (float)(_random.NextDouble() * 2 * Math.PI);
            Velocity = new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle));
        }

        public virtual void Update(float deltaTime)
        {
            // Flee Logic Update
            if (_isFleeing)
            {
                // 1초가 지났는지 확인
                if ((DateTime.Now - _fleeStartTime).TotalSeconds >= FleeDuration)
                {
                    _isFleeing = false;
                    CurrentSpeed = BaseSpeed; // 원래 속도로 복귀
                }
            }
            else
            {
                 // Occasionally change direction for random movement if not fleeing
                 if (_random.NextDouble() < 0.02)
                 {
                     SetRandomVelocity();
                 }
            }

            // Move
            Position += Velocity * CurrentSpeed * deltaTime;

            // Boundary Check (bounce off walls)
            if (Position.X < Radius || Position.X > _bounds.Width - Radius)
            {
                Velocity = new Vector2(-Velocity.X, Velocity.Y);
                Position = new Vector2(Math.Clamp(Position.X, Radius, _bounds.Width - Radius), Position.Y);
            }
            if (Position.Y < Radius || Position.Y > _bounds.Height - Radius)
            {
                Velocity = new Vector2(Velocity.X, -Velocity.Y);
                Position = new Vector2(Position.X, Math.Clamp(Position.Y, Radius, _bounds.Height - Radius));
            }
        }

        public virtual void Draw(Graphics g)
        {
            g.FillEllipse(Color, Position.X - Radius, Position.Y - Radius, Radius * 2, Radius * 2);
        }

        /// <summary>
        /// Flee behavior logic.
        /// </summary>
        /// <param name="dangerSource">The source of the danger (click position).</param>
        /// <param name="isDirectHit">True if the click was directly on the animal.</param>
        public void Flee(Vector2 dangerSource, bool isDirectHit)
        {
            _isFleeing = true;
            _fleeStartTime = DateTime.Now;
            CurrentSpeed = BaseSpeed * 2; // 속도 2배 증가

            if (isDirectHit)
            {
                // 직접 클릭: 랜덤한 방향으로 달아남
                SetRandomVelocity();
            }
            else
            {
                // 인근 클릭: 클릭한 위치의 반대방향으로 이동
                Vector2 direction = Position - dangerSource;
                if (direction.Length() > 0)
                {
                    Velocity = Vector2.Normalize(direction);
                }
                else
                {
                    SetRandomVelocity();
                }
            }
        }

        public bool Contains(Point p)
        {
            float dx = p.X - Position.X;
            float dy = p.Y - Position.Y;
            return (dx * dx + dy * dy) <= (Radius * Radius);
        }
    }
}
