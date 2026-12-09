using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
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
        public const float MAX_SPEED = 200;
        public const float TURN_SPEED = 1;
        public const float ACCELERATION_SPEED = 1;
        public static int MAX_HEALTH = 100;

        // VARIABLES
        public static int health = MAX_HEALTH;
        public static float speed = 0;
        public static float firerate = 0;
        public static float turretRotation = 0;
        public static float playerSpeed = 0;
        public static float playerRotation = 0;
        public static Vector2 playerDirection = Vector2.Zero;
        //

        // DRAW PLAYER'S SPRITE
        private static void DrawPlayer()
        {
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
                playerRotation -= TURN_SPEED;
            }
            else if (keyboardInputRight) // TURN RIGHT
            {
                if (playerRotation >= 360)
                    playerRotation = 0;
                playerRotation += TURN_SPEED;
            }

            // ACCELERATION
            if (keyboardInputUp) // INCREASE SPEED
            {
                playerSpeed += playerSpeed < MAX_SPEED ? ACCELERATION_SPEED : 0;
            }
            else if (keyboardInputDown) // DECREASE SPEED
            {
                playerSpeed -= playerSpeed > 0 ? ACCELERATION_SPEED : 0;
            }
 

        }
    }
}
