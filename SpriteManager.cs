using System;
using System.Collections.Generic;
using System.Data;
using System.Numerics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MohawkGame2D
{
    internal static class SpriteManager
    {
        // FRIENDLY SPRITE
        public static Texture2D testSpriteSheet;

        public static Vector2 playerSpaceshipPos = new Vector2(0f, 0f);
        public static Vector2 playerSpaceshipSize = new Vector2(100f, 100f);
        public static Vector2 playerSpaceshipRotation = new Vector2(50f, 50f);

        public static Vector2 playerTurretPos = new Vector2(0f, 100f);
        public static Vector2 playerTurretSize = new Vector2(100f, 100f);
        public static Vector2 playerTurretRotation = new Vector2(50f, 57f);
        // ENEMY
        public static Vector2 enemySpaceshipPos = new Vector2(100f, 0f);
        public static Vector2 enemySpaceshipSize = new Vector2(100f, 100f);
        public static Vector2 enemySpaceshipRotation = new Vector2(50f, 57f);

        public static Vector2 enemyTurretPos = new Vector2(100f, 100f);
        public static Vector2 enemyTurretSize = new Vector2(100f, 100f);
        public static Vector2 enemyTurretRotation = new Vector2(50f, 57f);

        public static Vector2 laserPos = new Vector2(400f, 0f);
        public static Vector2 laserSize = new Vector2(100f, 100f);
        public static Vector2 laserRotation = new Vector2(50f, 50f);

        public static Vector2 pulsePos = new Vector2(400f, 200f);
        public static Vector2 pulseSize = new Vector2(100f, 100f);
        public static Vector2 pulseRotation = new Vector2(50f, 50f);

        public static Vector2 asteroidPos = new Vector2(500f, 0f);
        public static Vector2 asteroidSize = new Vector2(100f, 100f);
        public static Vector2 asteroidRotation = new Vector2(50f, 50f);

        public static Vector2 shieldPos = new Vector2(500f, 100f);
        public static Vector2 shieldSize = new Vector2(100f, 100f);
        public static Vector2 shieldRotation = new Vector2(50f, 50f);

        public static Vector2 explosionPos = new Vector2(0f, 200f);
        public static Vector2 explosionSize = new Vector2(100f, 100f);
        public static Vector2 explosionRotation = new Vector2(50f, 50f);
        public static int explosionFrames = 4; // Amount of sprites in sequence
        public static float explosionSpeed = 0.1f; // Time each sprite is shown for 

        public static Vector2 starPos = new Vector2(400f, 100f);
        public static Vector2 starSize = new Vector2(100f, 100f);
        public static Vector2 starRotation = new Vector2(50f, 50f);

        public static Vector2 exhaustPos = new Vector2(0f, 300f);
        public static Vector2 exhaustSize = new Vector2(100f, 100f);
        public static Vector2 exhaustRotation = new Vector2(50f, 50f);
        public static int exhaustFrames = 4; // Amount of sprites in sequence
        public static float exhaustSpeed = 0.1f; // Time each sprite is shown for 

        public static Vector2 brokeAsteriodPos = new Vector2(400f, 300f);
        public static Vector2 brokeAsteriodSize = new Vector2(100f, 100f);
        public static Vector2 brokeAsteriodRotation = new Vector2(50f, 50f);
        public static int brokeAsteriodFrames = 2; // Amount of sprites in sequence
        public static float brokeAsteriodSpeed = 0.1f; // Time each sprite is shown for 

        // LISTS
        public static List<(
            Vector2 position,
            Vector2 spritePosition,
            Vector2 spriteSize,
            Vector2 spriteRotation,
            int currentFrame,
            int frames,
            float delayTime,
            float speed
        )> animations = new();


        // LOAD GRAPHICS
        public static void Setup()
        {
            testSpriteSheet = Graphics.LoadTexture("../../../assets/graphics/PlaceholderSpaceshipSprite.png");
        }

        // DRAW AN ANIMATION
        public static async Task DrawAnimation(
            Vector2 worldPosition,
            Vector2 spritePosition,
            Vector2 spriteSize,
            Vector2 spriteRotation,
            int frames,
            float speed
            )
        {
            animations.Add((
                worldPosition, // Position
                spritePosition, // Sprite position
                spriteSize, // Sprite size
                spriteRotation, // Sprite rotation
                0, // Current frame
                frames, // total frames
                0f, // Delay
                speed // Speed
            ));
        }

        public static void Update()
        {
            for (int i = 0; i < animations.Count; i++)
            {
                // Pull anim data
                var anim = animations[i];


                // Update delay
                anim.delayTime += Time.DeltaTime;

                // Remove the animation if animation is done
                if (anim.currentFrame >= (anim.frames - 1) && anim.delayTime >= anim.speed)
                {
                    animations.RemoveAt(i);
                    i--; // Adjust index after removal
                    continue;
                }

                // Add frame every iteration
                if (anim.delayTime >= anim.speed)
                {
                    anim.currentFrame++;
                    anim.delayTime -= anim.speed;
                }

                // Set anim data
                anim.currentFrame %= anim.frames;

                // Draw sprite
                Graphics.Rotation = 0;
                Graphics.Tint = Color.White;
                Graphics.DrawSubset(
                    testSpriteSheet,
                    WorldPositionManager.GetScreenPosition(anim.position),
                    anim.spritePosition + new Vector2(100 * anim.currentFrame, 0),
                    anim.spriteSize,
                    anim.spriteRotation
                );

                animations[i] = anim;
            }
        }
        //public static void DrawCharacter(Vector2 position)
        //{
        //    Graphics.Draw(testSpriteSheet, position);
        //}
    }
}
