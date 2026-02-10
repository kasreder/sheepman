using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using SheepHerdingGame.Entities;

namespace SheepHerdingGame.Managers
{
    public class EntityManager
    {
        public List<Sheep> SheepList { get; private set; } = new List<Sheep>();
        public List<Wolf> WolfList { get; private set; } = new List<Wolf>();
        public TargetArea CurrentTargetArea { get; private set; }

        private Size _bounds;
        private Random _random = new Random();

        public int DeathCount { get; private set; }

        public void InitializeLevel(int level, int sheepCount, Size bounds)
        {
            _bounds = bounds;
            DeathCount = 0;
            SheepList.Clear();
            WolfList.Clear();

            // Create Target Area
            CurrentTargetArea = new TargetArea(bounds);
            CurrentTargetArea.Generate(level);

            // Spawn Sheep
            for (int i = 0; i < sheepCount; i++)
            {
                Vector2 pos = GetRandomPosition();
                // Ensure not spawning in target area (optional but good)
                // Prompt says: "랜덤한 방향으로 화면 안을 천천히 돌아다니며, 목표구역 안으로 진입할 경우" -> implies starts outside?
                // "화면 속의 랜덤한 위치에서 랜덤한 크기로 생성된다." (Target)
                // Sheep spawns are random.

                var sheep = new Sheep(pos, bounds);
                sheep.SetTargetArea(CurrentTargetArea.Bounds);
                SheepList.Add(sheep);
            }

            // Spawn Wolves
            // Level 5+: (Level - 4) wolves. Max 5.
            if (level >= 5)
            {
                int wolfCount = Math.Clamp(level - 4, 1, 5);
                float wolfSpeed = 100f; // Base speed

                // Speed increase after max count (Level 10+)
                if (level >= 10)
                {
                    // "최대 마리 수에 도달하면 레벨이 올라갈 때마다 이동속도가 0.1씩 증가한다."
                    // Level 10: Max count reached (5).
                    // Level 11: Speed + 0.1?
                    // "레벨이 올라갈 때마다".
                    // Does it start at level 10? Or after level 10 (Level 11)?
                    // "최대 마리 수에 도달하면... 증가한다."
                    // Usually means Level 10 is base speed? Or Level 10 is +0.1?
                    // Assuming base speed at Level 10, then +0.1 per level after.
                    // Or maybe speed is a multiplier? "0.1씩 증가" -> +10%?
                    // "0.1" implies absolute value if speed is small, or multiplier.
                    // If speed is 100, +0.1 is negligible. So likely +10% or factor 0.1 (where base is 1.0).
                    // Let's assume factor +0.1.
                    // Base factor 1.0.
                    // Level 10: 1.0?
                    // Level 11: 1.1?

                    float speedFactor = 1.0f + (level - 9) * 0.1f; // Level 10 -> 1.1? Or Level 10 -> 1.0?
                    // "최대 마리 수에 도달하면(Level 9? No 5 wolves at level 9). Level 10 (still 5).
                    // Let's assume Level 10 starts increasing.
                    // Level 10: 5 wolves. Speed increased?
                    // "레벨 5부터 마리 수가 1씩 증가하며, 최대 5마리까지 늘어난다. 최대 마리 수에 도달하면 레벨이 올라갈 때마다 이동속도가 0.1씩 증가한다."
                    // Max count reached at Level 9 (5 wolves).
                    // So from Level 10 onwards, speed increases.
                    // Increase 0.1. (Assuming factor)

                    wolfSpeed *= (1.0f + (level - 9) * 0.1f);
                }

                for (int i = 0; i < wolfCount; i++)
                {
                    Vector2 pos = GetRandomPosition();
                    // Wolves should not spawn in target area
                    while (CurrentTargetArea.Bounds.Contains((int)pos.X, (int)pos.Y))
                    {
                        pos = GetRandomPosition();
                    }

                    var wolf = new Wolf(pos, wolfSpeed, bounds);
                    wolf.SetForbiddenArea(CurrentTargetArea.Bounds);
                    WolfList.Add(wolf);
                }
            }
        }

        private Vector2 GetRandomPosition()
        {
            return new Vector2(_random.Next(_bounds.Width), _random.Next(_bounds.Height));
        }

        public void Update(float deltaTime)
        {
            // Update Sheep
            foreach (var sheep in SheepList)
            {
                sheep.Update(deltaTime);
            }

            // Update Wolves
            foreach (var wolf in WolfList)
            {
                wolf.Update(deltaTime);
            }

            // Collision Detection
            CheckCollisions();
        }

        private void CheckCollisions()
        {
            // Wolf vs Sheep
            // 늑대: 양과 접촉하면 양은 사라지고 Death가 1증가한다.
            for (int i = WolfList.Count - 1; i >= 0; i--)
            {
                var wolf = WolfList[i];
                for (int j = SheepList.Count - 1; j >= 0; j--)
                {
                    var sheep = SheepList[j];

                    // Simple circle collision
                    float dx = wolf.Position.X - sheep.Position.X;
                    float dy = wolf.Position.Y - sheep.Position.Y;
                    float distanceSquared = dx * dx + dy * dy;
                    float minDistance = wolf.Radius + sheep.Radius;

                    if (distanceSquared < minDistance * minDistance)
                    {
                        // Collision detected
                        // 양 삭제
                        SheepList.RemoveAt(j);
                        DeathCount++;
                    }
                }
            }
        }

        public void Draw(Graphics g)
        {
            // Draw Target Area
            CurrentTargetArea?.Draw(g);

            // Draw Sheep
            foreach (var sheep in SheepList)
            {
                sheep.Draw(g);
            }

            // Draw Wolves
            foreach (var wolf in WolfList)
            {
                wolf.Draw(g);
            }
        }

        public int GetSheepInTargetCount()
        {
            return SheepList.Count(s => s.IsInTarget());
        }

        public int GetDeadSheepCount()
        {
            return DeathCount;
        }

        // Input Handling Delegation
        public void HandleClick(Point clickLocation)
        {
            Vector2 clickPos = new Vector2(clickLocation.X, clickLocation.Y);

            // Handle Sheep
            foreach (var sheep in SheepList)
            {
                if (sheep.Contains(clickLocation))
                {
                    // Direct Hit
                    sheep.Flee(clickPos, true);
                }
                else
                {
                    // Check if near
                    // "바로 근처" -> Let's define near as within some radius, e.g., 50-100 pixels
                    float dist = Vector2.Distance(sheep.Position, clickPos);
                    if (dist < 100f)
                    {
                        sheep.Flee(clickPos, false);
                    }
                }
            }

            // Handle Wolves
            foreach (var wolf in WolfList)
            {
                 if (wolf.Contains(clickLocation))
                {
                    // Direct Hit
                    wolf.Flee(clickPos, true);
                }
                else
                {
                    // Check if near
                    float dist = Vector2.Distance(wolf.Position, clickPos);
                    if (dist < 100f)
                    {
                        wolf.Flee(clickPos, false);
                    }
                }
            }
        }
    }
}
