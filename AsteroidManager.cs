using System;
using System.Collections.Generic;
using System.Numerics;
using System.Linq;
using System.Text;
using System.Runtime.ExceptionServices;

namespace MohawkGame2D;

public class AsteroidManager
{
    // Spawn
    private const int SpawnAmount = 200;
    // vars
    public static int AsteroidsLeft = 0;
    public static int AsteroidsDestroyed = 0;
    // list. I don't know what this does exactly, but I was told to use it
    public static List<Asteroid> asteroids = new List<Asteroid>();

    public static void Create()
    {
        Asteroid asteroid = new Asteroid();
        Vector2 randomScreenPosition = GetRandomSpawnPosition();
        asteroid.New(randomScreenPosition);
        asteroids.Add(asteroid);
        AsteroidsLeft++;
    }

    public static void SpawnAsteroid()
    {
        for (int i = 0; i < SpawnAmount; i++)
        {
            i = AsteroidsLeft;
            Create();
        }
    }

    public static void Update()
    {
        foreach (Asteroid asteroid in asteroids.ToList())
        {
            asteroid.Update();
            // Remove the enemy if it's not alive
            if (!asteroid.alive)
            {
                asteroids.Remove(asteroid);
                AsteroidsDestroyed++;
                AsteroidsLeft--;
            }
        }
    }

    // asteroid spawn location
    public static Vector2 GetRandomSpawnPosition()
    {
        Vector2 SpawnPosition = new Vector2(Random.Float(-1000, 1000), Random.Float(1000, -10000));
        return SpawnPosition;
    }
}