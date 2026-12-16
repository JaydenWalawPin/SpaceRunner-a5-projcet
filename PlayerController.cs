using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Reflection.Metadata;
using System.Text;

namespace MohawkGame2D
{
    internal static class PlayerController
    {
        // WORLD
        public static Vector2 WINDOW_CENTER = new Vector2(Window.Width / 2, Window.Height / 2);
        public static Vector2 PLAYER_CENTER = WINDOW_CENTER + new Vector2(0, Window.Height / 8);

        // SETTINGS
        public const float RADIUS = 40;
        public const float MAX_SPEED = 125;
        public const float TURN_SPEED = 1.1f;
        public const float ACCELERATION_SPEED = 1;
        public static int MAX_HEALTH = 200;
        public static float FIRERATE = 0.3f;

        // VARIABLES
        public static int health = MAX_HEALTH;
        public static float speed = 0;
        public static float firerate = 0;
        public static float turretRotation = 0;
        public static float playerSpeed = 0;
        public static float playerRotation = 0;
        public static Vector2 playerDirection = Vector2.Zero;
        private static readonly List<Pellet> pellets = new List<Pellet>();

        private sealed class Pellet
        {
            public Vector2 position;
            public Vector2 velocity;

            public Pellet(Vector2 position, Vector2 velocity)
            {
                this.position = position;
                this.velocity = velocity;
            }
        }
        
        public static float deathDelay = 0;
        public static float deathDelayTime = 2;

        public static int exhaustFrame = 0;
        public static float exhaustTime = 0f;

        public static bool shieldActive = false;
        public static float shieldTimer = 0;
        public static float shieldCooldown = 0;
        public static float SHIELD_TIME = 2;
        public static float SHIELD_COOLDOWN_TIME = 8;

        public static float abilityDelay = 0f;
        public static float ABILITY_TIME = 4f;

        public static float warpTimer = 0;
        public static float warpCooldown = 0;
        public static float WARP_TIME = 1;
        public static float WARP_COOLDOWN_TIME = 10;
        //

        public static float deathDelay = 0;
        public static float deathDelayTime = 2;

        public static int exhaustFrame = 0;
        public static float exhaustTime = 0f;

        public static bool shieldActive = false;
        public static float shieldTimer = 0;
        public static float shieldCooldown = 0;
        public static float SHIELD_TIME = 2;
        public static float SHIELD_COOLDOWN_TIME = 8;

        public static float abilityDelay = 0f;
        public static float ABILITY_TIME = 4f;

        public static float warpTimer = 0;
        public static float warpCooldown = 0;
        public static float WARP_TIME = 1;
        public static float WARP_COOLDOWN_TIME = 10;

        // DRAW PLAYER'S SPRITE
        private static void DrawPlayer()
        {
            // DON'T DRAW IF DEAD
            if (health <= 0)
                return;

            // DRAW PLAYER'S SPRITE
            Graphics.Tint = Color.White;

            Graphics.Rotation = playerRotation;
            // BODY
            Graphics.DrawSubset(
              SpriteManager.testSpriteSheet,
              PLAYER_CENTER,
              SpriteManager.playerSpaceshipPos,
              SpriteManager.playerSpaceshipSize,
              SpriteManager.playerSpaceshipRotation
             );

            // TURRET
            Graphics.Rotation = turretRotation;

            Graphics.DrawSubset(
              SpriteManager.testSpriteSheet,
              PLAYER_CENTER,
              SpriteManager.playerTurretPos,
              SpriteManager.playerTurretSize,
              SpriteManager.playerTurretRotation
             );

            if (shieldActive)
            {
                Graphics.Rotation = playerRotation;
                Graphics.DrawSubset(
                  SpriteManager.testSpriteSheet,
                  PLAYER_CENTER,
            // TURRET AIMING
            Vector2 directionToMouse = Input.GetMousePosition() - PLAYER_CENTER;
            if (directionToMouse.LengthSquared() > 0)
            {
                float radians = MathF.Atan2(directionToMouse.X, -directionToMouse.Y);
                turretRotation = (radians * (180f / MathF.PI) + 360f) % 360f;
            }
                  SpriteManager.shieldPos,
                  SpriteManager.shieldSize,
                  SpriteManager.shieldRotation
                 );
            }
        }

        // SETUP
        public static void Setup()
        {

        }

        // UPDATE
        public static void Update()
        {

            // SPRITE
            DrawPlayer();

            // CONTROLS

            // INPUTS (WASD + Arrorws)
            bool keyboardInputLeft = Input.IsKeyboardKeyDown(KeyboardKey.A) || Input.IsKeyboardKeyDown(KeyboardKey.Left);
            bool keyboardInputRight = Input.IsKeyboardKeyDown(KeyboardKey.D) || Input.IsKeyboardKeyDown(KeyboardKey.Right);
            bool keyboardInputUp = Input.IsKeyboardKeyDown(KeyboardKey.W) || Input.IsKeyboardKeyDown(KeyboardKey.Up);
            bool keyboardInputDown = Input.IsKeyboardKeyDown(KeyboardKey.S) || Input.IsKeyboardKeyDown(KeyboardKey.Down);

            // TURNING
            if (keyboardInputLeft) // TURN LEFT
            {
                if (playerRotation < 0)
                    playerRotation = 360;
                playerRotation -= TURN_SPEED + (1 - (playerSpeed / MAX_SPEED));
            }
            else if (keyboardInputRight) // TURN RIGHT
            {
                if (playerRotation >= 360)
                    playerRotation = 0;
                playerRotation += TURN_SPEED + (1 - (playerSpeed / MAX_SPEED));
            }

            // ACCELERATION
            if (keyboardInputUp) // INCREASE SPEED
            {
                playerSpeed += playerSpeed < MAX_SPEED ? ACCELERATION_SPEED : 0;
            }
            else // if (keyboardInputDown) // DECREASE SPEED
            {
                playerSpeed -= playerSpeed > 0 ? ACCELERATION_SPEED : 0;
            }


            // WHEN THE PLAYER DIES RESET THE GAME
            if (health <= 0)
            {
                // INITIAL EXPLOSION
                if (deathDelay == 0)
                {
                    EnemyManager.ClearEnemies();
                }

                // INCREASE TIME
                if (deathDelay < deathDelayTime)
                {
                    deathDelay += Time.DeltaTime;
                }
                else if (health <= 0 && deathDelay >= deathDelayTime)
                {
                    // RESET GAME
                    WorldPositionManager.playerWorldPosition = Vector2.Zero;
                    deathDelay = 0;
                    playerSpeed = 0;
                    playerRotation = 0;
                    Scoreboard.currentScore = 0;
                    health = MAX_HEALTH;

                }
            }

            // EXHAUST SPRITE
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
            if (playerSpeed > MAX_SPEED * 0.25 && health > 0)
            { 
                Graphics.Tint = Color.White;
                Graphics.Rotation = playerRotation;
                
                Graphics.DrawSubset(
                  SpriteManager.testSpriteSheet,
                  PLAYER_CENTER,
                  SpriteManager.exhaustPos + new Vector2(100 * exhaustFrame, 0),
                  SpriteManager.exhaustSize,
                  SpriteManager.exhaustRotation
                 );
            }

            // SHIELD
            if(Input.IsKeyboardKeyPressed(KeyboardKey.Q) && shieldActive == false && shieldCooldown <= 0)
            {
                AudioManager.PlaySound("ShieldCharge");
                shieldActive = true;
                shieldTimer = SHIELD_TIME;
                shieldCooldown = SHIELD_COOLDOWN_TIME;
            }
            if (shieldTimer > 0)
            {
                shieldTimer -= Time.DeltaTime;
            }
            else
            {
                shieldActive = false;
            }
            if (shieldCooldown > 0)
                shieldCooldown -= Time.DeltaTime;

            // SPECIAL ABILITY
            if (Input.IsKeyboardKeyPressed(KeyboardKey.E) && abilityDelay <= 0)
            {
                LaserManager.SpawnLaser(
                     WorldPositionManager.GetWorldPosition(PlayerController.PLAYER_CENTER),
                     WorldPositionManager.GetWorldPosition(Input.GetMousePosition()),
                     "player",
                     "pulse"
                );
                abilityDelay = ABILITY_TIME;
            }
            if (abilityDelay > 0)
            {
                abilityDelay -= Time.DeltaTime;
            }

            // WARP (SPEED BOOST)
            if (Input.IsKeyboardKeyPressed(KeyboardKey.LeftShift) && warpCooldown <= 0)
            {
                AudioManager.PlaySound("Warp");
                warpTimer = WARP_TIME;
                warpCooldown = WARP_COOLDOWN_TIME;
                playerSpeed = MAX_SPEED * 2;
            }
            if (warpTimer > 0)
            {
                playerSpeed = MAX_SPEED * 2;
                warpTimer -= Time.DeltaTime;
            }
            else if (playerSpeed > MAX_SPEED)
            {
                playerSpeed = MAX_SPEED;
            }
            if (warpCooldown > 0)
                warpCooldown -= Time.DeltaTime;

        }
    }
}
