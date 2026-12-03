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
        public const float RADIUS = 25;
        public const float MAX_SPEED = 75;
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
            // TURRET AIMING
            Vector2 directionToMouse = Input.GetMousePosition() - PLAYER_CENTER;
            if (directionToMouse.LengthSquared() > 0)
            {
                float radians = MathF.Atan2(directionToMouse.X, -directionToMouse.Y);
                turretRotation = (radians * (180f / MathF.PI) + 360f) % 360f;
            }

            // SPRITE
            DrawPlayer();

            // SHOOTING
            if (Input.IsKeyboardKeyPressed(KeyboardKey.Space))
            {
                float radians = turretRotation * (MathF.PI / 180f);
                Vector2 direction = new Vector2(MathF.Sin(radians), -MathF.Cos(radians));
                pellets.Add(new Pellet(
                    PLAYER_CENTER + direction * 45f,
                    direction * 400f));
            }

            for (int i = pellets.Count - 1; i >= 0; i--)
            {
                Pellet pellet = pellets[i];
                pellet.position += pellet.velocity * Time.DeltaTime;

                Draw.SetFillColor(255, 220, 0);
                Draw.Circle(pellet.position, 5);

                if (pellet.position.X < -10 || pellet.position.X > Window.Width + 10 ||
                    pellet.position.Y < -10 || pellet.position.Y > Window.Height + 10)
                {
                    pellets.RemoveAt(i);
                }
            }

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
