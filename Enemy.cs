using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Reflection.Emit;
using System.Text;

namespace MohawkGame2D
{
    internal class Enemy
    {
        // SETTINGS
        public float RADIUS = 25;
        public int MAX_HEALTH = 100;
        public float MAX_SPEED = 150;
        public float TURN_SPEED = 1f;
        public float ACCELERATION_SPEED = 0.8f;
        public float FIRERATE = 5f; // SECONDS
        public float TURRET_SPEED = 2f;
        public float TURN_TOLERANCE = 5f; // DEGREES
        public float RANGE = 250f; // UNITS

        // VARIABLES
        public int health = 100;
        public float speed = 0;
        public float firerate = 0;
        public float turretRotation = 0;
        public Vector2 worldPosition = Vector2.Zero;
        public float rotation = 0;

        public int exhaustFrame = 0;
        public float exhaustTime = 0f;

        public int enemyType = 0;

        // STATES
        public bool alive = true;

        // DRAW SPRITE
        public void DrawEnemy()
        {
            Vector2 drawPosition = WorldPositionManager.GetScreenPosition(worldPosition);
            Graphics.Rotation = rotation;
            Graphics.Tint = Color.White;

            // BODY
            Graphics.DrawSubset(
              SpriteManager.testSpriteSheet,
              drawPosition,
              SpriteManager.enemySpaceshipPos + new Vector2(100 * enemyType, 0),
              SpriteManager.enemySpaceshipSize,
              SpriteManager.enemySpaceshipRotation
             );

            // TURRET
            Graphics.Rotation = 0f;

            Graphics.DrawSubset(
              SpriteManager.testSpriteSheet,
              drawPosition,
              SpriteManager.enemyTurretPos + new Vector2(100 * enemyType, 0),
              SpriteManager.enemyTurretSize,
              SpriteManager.enemyTurretRotation
             );
        }

        // SETUP
        public void New(Vector2 spawnWorldPosition)
        {
            // RANDOMIZE SHIP
            int randomNumber = Random.Integer(0, 10);
            Console.WriteLine($"Ship {randomNumber}");
            if (randomNumber <= 5)
            {
                enemyType = 0;
            }
            else if (randomNumber <= 6)
            {
                enemyType = 1;
                MAX_SPEED *= 1.6f;
                TURN_SPEED *= 1.5f;
                FIRERATE = 3f;
            }
            else if (randomNumber <= 10)
            {
                enemyType = 2;
                MAX_HEALTH *= 2;
                TURN_SPEED *= 0.8f;
                FIRERATE = 6f;
            }

            // Set values
            worldPosition = spawnWorldPosition;
            health = MAX_HEALTH;
            firerate = Random.Float(0, FIRERATE);
        }

        // UPDATE
        public void Update()
        {
            DrawEnemy();

            // DESTROY ENEMY SPACESHIP
            if (health <= 0)
            {
                AudioManager.PlaySound("ShipExplosion");
                alive = false;
                SpriteManager.DrawAnimation(
                    worldPosition,
                    SpriteManager.explosionPos,
                    SpriteManager.explosionSize,
                    SpriteManager.explosionRotation,
                    SpriteManager.explosionFrames,
                    SpriteManager.explosionSpeed
                );
            }

            // ROTATION
            float angleToTarget = GetTargetAngle();

            float difference = (angleToTarget - rotation + 540f) % 360f - 180f;
            if (MathF.Abs(difference) > TURN_TOLERANCE)
            {
                rotation -= MathF.Sign(difference) * TURN_SPEED * speed/MAX_SPEED;
            }

            // SPEED
            float distanceToTarget = GetDistanceToTarget();
            if (distanceToTarget > RANGE)
            {
                speed += ACCELERATION_SPEED;
            }
            else
            {
                speed -= ACCELERATION_SPEED;
            }
            speed = Math.Clamp(speed, 0, MAX_SPEED);

            // COMBAT
            firerate += Time.DeltaTime;
            if (firerate >= FIRERATE) //  && distanceToTarget <= RANGE
            {
                firerate = 0;
                string laserType = enemyType == 2 ? "pulse" : "laser";
                LaserManager.SpawnLaser(worldPosition, WorldPositionManager.playerWorldPosition, "enemy", laserType);
            }

            // MANAGE EXHAUST
            exhaustTime += Time.DeltaTime;
            if (exhaustTime >= SpriteManager.exhaustSpeed)
            {
                if (exhaustFrame >= SpriteManager.exhaustFrames - 1)
                    exhaustFrame = 0;
                else
                    exhaustFrame++;

                exhaustTime = 0;
            }

            // DRAW EXHAUST
            if (speed > MAX_SPEED * 0.25 && health > 0)
            {
                Graphics.Tint = Color.White;
                Graphics.Rotation = rotation;

                Graphics.DrawSubset(
                  SpriteManager.testSpriteSheet,
                  WorldPositionManager.GetScreenPosition(worldPosition),
                  SpriteManager.exhaustPos + new Vector2(100 * exhaustFrame, 10),
                  SpriteManager.exhaustSize,
                  SpriteManager.exhaustRotation
                 );
            }

        }

        // GET ANGLE TO THE PLAYER'S POSITION
        public float GetTargetAngle()
        {
            // DEBUG //
            //Text.Draw($"Enemy World Position: {Math.Round(worldPosition.X)}, {Math.Round(worldPosition.Y)}", new Vector2(10, 115));
            //Text.Draw($"Enemy Rotation: {rotation}", new Vector2(10, 70));
            //Text.Draw($"Enemy Speed: {speed}", new Vector2(10, 85));
            //Text.Draw($"Distance to Player: {Math.Round(GetDistanceToTarget())}", new Vector2(10, 100));
            //////////

            float distanceX = worldPosition.X - WorldPositionManager.playerWorldPosition.X;
            float distanceY = worldPosition.Y - WorldPositionManager.playerWorldPosition.Y;
            float radians = MathF.Atan2(distanceX, -distanceY);
            float degrees = radians * (180f / MathF.PI);
            return (degrees + 360f) % 360f;
        }

        // GET DISTANCE TO TARGET
        public float GetDistanceToTarget()
        {
            float distance = Vector2.Distance(worldPosition, WorldPositionManager.playerWorldPosition);
            return distance;
        }

        // CHECK IF COLLIDING WITH OTHER ENEMY SHIP
        public Vector2 GetSeparation()
        {
            Vector2 separation = Vector2.Zero;

            foreach (Enemy enemy in EnemyManager.enemies)
            {
                if (enemy == this)
                    continue;

                Vector2 difference = worldPosition - enemy.worldPosition;
                float distance = difference.Length();

                if (distance < RADIUS * 3)
                {
                    separation += Vector2.Normalize(difference) * (RADIUS * 3 - distance);
                }
            }
            return separation;
        }

    }
}
