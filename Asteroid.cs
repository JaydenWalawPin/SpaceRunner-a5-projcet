using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Text.Encodings.Web;

namespace MohawkGame2D;

public class Asteroid
{
    // Variables
    public int rotation = 0;
    public float health = 100;
    public float speed = 100;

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
        if (health <= 0) { alive = false; }

        // rotation, constantly spinning
        rotation += 1;
        if (rotation == 360) { rotation = 0; }
    }

    public void New(Vector2 spawnScreenPosition)
    {
        spawnPosition= spawnScreenPosition;
    }
}
