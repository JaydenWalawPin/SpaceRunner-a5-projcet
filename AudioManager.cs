using Raylib_cs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;

namespace MohawkGame2D
{

    public static class AudioManager
    {
        // Lists
        private static Dictionary<string, Sound> sounds = new();
        private static Dictionary<string, Music> music = new();

        // Load all the sounds and music

        public static void LoadSounds()
        {
            sounds["ShipExplosion"] = Audio.LoadSound("../../../assets/audio/ShipExplosion.mp3");
            sounds["LaserExplosion"] = Audio.LoadSound("../../../assets/audio/LaserExplosion.mp3");
            sounds["LaserFire"] = Audio.LoadSound("../../../assets/audio/LaserFire.mp3");
            sounds["EnemyLaserFire"] = Audio.LoadSound("../../../assets/audio/EnemyLaserFire.mp3");
            sounds["PulseFire"] = Audio.LoadSound("../../../assets/audio/PulseFire.mp3");
            sounds["ShieldCharge"] = Audio.LoadSound("../../../assets/audio/ShieldCharge.mp3");
            sounds["RockExplosion"] = Audio.LoadSound("../../../assets/audio/RockExplosion.mp3");
            sounds["Warp"] = Audio.LoadSound("../../../assets/audio/Warp.mp3");

            music["BattleMusic"] = Audio.LoadMusic("../../../assets/audio/BattleMusic.mp3");
        }

        // Play sound effect from name
        public static void PlaySound(string name)
        {
            if (sounds.TryGetValue(name, out Sound sound))
            {
                float pitch = Random.Float(90 / 100) / 100;
                Audio.SetPitch(sound, pitch);
                Audio.Play(sound);
            }
        }
        public static void PlayMusic(string name)
        {
            if (music.TryGetValue(name, out Music musicTrack))
            {
                Audio.Play(musicTrack);
            }
        }

    }
}
