using System;
using System.Collections.Generic;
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
        public int MAX_HEALTH = 1000;
        public float MAX_SPEED = 100;
        public float TURN_SPEED = 1f;
        public float ACCELERATION_SPEED = 0.8f;
        public float FIRERATE = 5f; // SECONDS
        public float TURRET_SPEED = 2f;
        public float TURN_TOLERANCE = 5f; // DEGREES
        public float RANGE = 200f; // UNITS

        // VARIABLES
        public int health = 1000;
        public float speed = 0;
        public float firerate = 0;
        public float turretRotation = 0;
        public Vector2 worldPosition = Vector2.Zero;
        public float rotation = 0;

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
              SpriteManager.enemySpaceshipPos,
              SpriteManager.enemySpaceshipSize,
              SpriteManager.enemySpaceshipRotation
             );

            // TURRET
            Graphics.Rotation = 0f;

            Graphics.DrawSubset(
              SpriteManager.testSpriteSheet,
              drawPosition,
              SpriteManager.enemyTurretPos,
              SpriteManager.enemyTurretSize,
              SpriteManager.enemyTurretRotation
             );
        }

        // SETUP
        public void New(Vector2 spawnWorldPosition)
        {
            worldPosition = spawnWorldPosition;
        }

        // UPDATE
        public void Update()
        {
            DrawEnemy();

            // DESTROY ENEMY SPACESHIP
            if (health <= 0)
            {
                alive = false;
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
                LaserManager.SpawnLaser(worldPosition, WorldPositionManager.playerWorldPosition, "enemy");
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

    }
}
