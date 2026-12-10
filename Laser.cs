using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Reflection.Emit;
using System.Text;
using System.Threading;

namespace MohawkGame2D
{
    internal class Laser
    {
        // SETTINGS
        public int DAMAGE = 25;
        public int BLAST_RADIUS = 100;
        public int SPEED = 400;
        public int MAX_LIFETIME = 3;

        // VARIABLES
        public Vector2 direction = Vector2.Zero;
        public float lifetime = 0;
        public float rotation = 0;
        public Vector2 worldPosition = Vector2.Zero;
        public string team = "player";
        public Vector2 laserPos;

        // STATES
        public bool alive = true;

        // DRAW SPRITE
        public void DrawLaser()
        {
            Graphics.Tint = team == "player" ? Color.Yellow : Color.Red;
            Graphics.Rotation = rotation;

            // PROJECTILE
            Graphics.DrawSubset(
              SpriteManager.testSpriteSheet,
              WorldPositionManager.GetScreenPosition(worldPosition),
              laserPos,
              SpriteManager.laserSize,
              SpriteManager.laserRotation
             );
        }

        // SETUP
        public void New(Vector2 spawnWorldPosition, Vector2 goalWorldPosition, string laserTeam, string laserType)
        {
            // Team
            team = laserTeam;

            // Sound
            if (laserType == "pulse")
            {
                AudioManager.PlaySound("PulseFire");
                laserPos = SpriteManager.pulsePos;
                DAMAGE = 100;
                SPEED = (int)(SPEED * 0.8);
            }
            else if (laserType == "laser" && team == "enemy")
            {
                AudioManager.PlaySound("EnemyLaserFire");
                laserPos = SpriteManager.laserPos;
            }
            else if(team == "player")
                        {
                AudioManager.PlaySound("LaserFire");
                laserPos = SpriteManager.laserPos;
            }

            //spawnPosition = WorldPositionManager.GetWorldPosition(spawnPosition);
            //goalPosition = WorldPositionManager.GetWorldPosition(goalPosition);

            direction = Vector2.Normalize(goalWorldPosition - spawnWorldPosition);

            float radians = MathF.Atan2(direction.X, -direction.Y);
            float degrees = radians * (180f / MathF.PI);
            rotation = degrees;

            worldPosition = spawnWorldPosition;

        }

        // UPDATE
        public void Update()
        {
            DrawLaser();

            // MANAGE LIFETIME
            if (lifetime >= MAX_LIFETIME)
            {
                Destroy();
            }   
            lifetime += Time.DeltaTime;

            // DETECT IF BULLET TOUCHED SOMETHING
            
            foreach (Asteroid asteroid in AsteroidManager.asteroids)
            {
                if (Vector2.Distance(worldPosition, asteroid.spawnPosition) < asteroid.radius)
                {
                    asteroid.health -= DAMAGE;
                    Destroy();
                    break;
                }
            }

            if (team == "enemy")
            {
                if (Vector2.Distance(worldPosition, WorldPositionManager.playerWorldPosition) < PlayerController.RADIUS)
                {
                    // damage player
                    if (PlayerController.shieldActive == false)
                        PlayerController.health -= DAMAGE;

                    Destroy();
                }
            }
            else if (team == "player")
            {
                foreach (Enemy enemy in EnemyManager.enemies)
                {
                    if (Vector2.Distance(worldPosition, enemy.worldPosition) < enemy.RADIUS)
                    {
                        enemy.health -= DAMAGE;
                        Destroy();
                        break;
                    }
                }
            }
        }

        // DESTROY BULLET 
        public void Destroy()
        {
            AudioManager.PlaySound("LaserExplosion");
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

        // COLLISION


    }
}
