using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Text.Encodings.Web;

namespace MohawkGame2D;

public class Asteroid
{
    // Variables
    public float rotation = 0;
    public float rotationspeed = 10;
    public float health = 100;
    public float speed = 100;
    public float radius = 40;

    public Vector2 spawnPosition = Vector2.Zero;

    // State

    public bool alive = true;
    public void DrawAsteroid()
    {
        Graphics.Rotation = rotation;
        Graphics.Tint = Color.White;

        // Asteroid
        Graphics.DrawSubset(
          SpriteManager.testSpriteSheet,
          WorldPositionManager.GetScreenPosition(spawnPosition),
          SpriteManager.asteroidPos,
          SpriteManager.asteroidSize,
          SpriteManager.asteroidRotation
         );
    }

    public void Update()
    {
        DrawAsteroid();

        // kill asteroid
        if (health <= 0) { Destroy(); }  

        // rotation, constantly spinning
        rotation += rotationspeed;
        if (rotation >= 360) { rotation = 0; }
    }

    public void New(Vector2 spawnScreenPosition)
    {
        spawnPosition= spawnScreenPosition;
        rotationspeed = Random.Float(0, 4);
    }

    public void Destroy()
    {
        alive = false;
        SpriteManager.DrawAnimation(
            spawnPosition,
            SpriteManager.brokeAsteriodPos,
            SpriteManager.brokeAsteriodSize,
            SpriteManager.brokeAsteriodRotation,
            SpriteManager.brokeAsteriodFrames,
            SpriteManager.brokeAsteriodSpeed
        );
        AudioManager.PlaySound("RockExplosion");
    }
}
