using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    internal static class SpriteManager
    {
        // FRIENDLY SPRITE
        public static Texture2D testSpriteSheet;

        public static Vector2 playerSpaceshipPos = new Vector2(0f, 0f);
        public static Vector2 playerSpaceshipSize = new Vector2(100f, 100f);
        public static Vector2 playerSpaceshipRotation = new Vector2(50f, 50f);

        public static Vector2 playerTurretPos = new Vector2(200f, 0f);
        public static Vector2 playerTurretSize = new Vector2(100f, 100f);
        public static Vector2 playerTurretRotation = new Vector2(50f, 55f);
        // ENEMY
        public static Vector2 enemySpaceshipPos = new Vector2(100f, 0f);
        public static Vector2 enemySpaceshipSize = new Vector2(100f, 100f);
        public static Vector2 enemySpaceshipRotation = new Vector2(50f, 50f);

        public static Vector2 enemyTurretPos = new Vector2(300f, 0f);
        public static Vector2 enemyTurretSize = new Vector2(100f, 100f);
        public static Vector2 enemyTurretRotation = new Vector2(50f, 57f);

        // ASTEROID SPRITE
        public static Texture2D asteroids;

        public static Vector2 asteroidPos = new Vector2(0f, 0f);
        public static Vector2 asteroidSize = new Vector2(86f, 91f);
        public static Vector2 asteroidRotation = new Vector2(43f, 45f);



        // LOAD GRAPHICS
        public static void Setup()
        {
            testSpriteSheet = Graphics.LoadTexture("../../../assets/graphics/PlaceholderSpaceshipSprite.png");
            asteroids = Graphics.LoadTexture("../../../assets/graphics/asteroidsprite.png");
        }

        public static void DrawCharacter(Vector2 position)
        {
            Graphics.Draw(testSpriteSheet, position);
        }
    }
}
