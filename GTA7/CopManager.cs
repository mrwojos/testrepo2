using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace GTA7
{
    internal static class CopManager
    {
        private const float SpawnIntervalSeconds = 15f; //How often cops spawn in seconds

        private static List<Cop> copList = new List<Cop>();
        private static Random random = new Random();
        private static Texture2D highwayCopTexture;
        private static float spawnTimer;

        public static void LoadCopContent(ContentManager content)
        {
            highwayCopTexture = content.Load<Texture2D>("images/cops/Highwaycop_Car");
        }

        public static void Reset(Player player, GameWindow window)
        {
            copList.Clear();
            spawnTimer = SpawnIntervalSeconds;
            AddHighwayCop(player, window);
        }

        private static void AddHighwayCop(Player player, GameWindow window)
        {
            int width = window.ClientBounds.Width;
            int height = window.ClientBounds.Height;
            float halfCopWidth = highwayCopTexture.Width / 2f;
            float halfCopHeight = highwayCopTexture.Height / 2f;
            Vector2 position;

            switch (random.Next(4)) //Randomises position on the sides
            {
                case 0:
                    position = new Vector2(halfCopWidth, random.Next((int)halfCopHeight, height - (int)halfCopHeight));
                    break;
                case 1:
                    position = new Vector2(width - halfCopWidth, random.Next((int)halfCopHeight, height - (int)halfCopHeight));
                    break;
                case 2:
                    position = new Vector2(random.Next((int)halfCopWidth, width - (int)halfCopWidth), halfCopHeight);
                    break;
                default:
                    position = new Vector2(random.Next((int)halfCopWidth, width - (int)halfCopWidth), height - halfCopHeight);
                    break;
            }

            copList.Add(new Cop(highwayCopTexture, position.X, position.Y, 0f, 0f));
        }

        /// <summary>
        /// Updates the cop.
        /// </summary>
        /// <param name="player"></param>
        /// <param name="worldOffset"></param>
        /// <param name="deltaTime"></param>
        /// <param name="window"></param>
        /// <returns>True if a cop collides with the player. False if no cop collision happens with the player.</returns>
        public static bool Update(Player player, Vector2 worldOffset, float deltaTime, GameWindow window)
        {
            spawnTimer -= deltaTime;
            if (spawnTimer <= 0f)
            {
                AddHighwayCop(player, window);
                spawnTimer = SpawnIntervalSeconds;
            }

            //Checks if cops are alive /collisions
            for (int i = copList.Count - 1; i >= 0; i--)
            {
                Cop cop = copList[i];
                cop.Update(player, worldOffset, deltaTime);

                if (!cop.IsAlive)
                {
                    copList.RemoveAt(i);
                    continue;
                }

                if (cop.CheckCollision(player))
                {
                    return true;
                }
            }

            //Adds a cop if there are none.
            if (copList.Count == 0)
            {
                AddHighwayCop(player, window);
                spawnTimer = SpawnIntervalSeconds;
            }

            return false;
        }

        public static void Draw(SpriteBatch spriteBatch)
        {
            foreach (Cop cop in copList)
            {
                cop.Draw(spriteBatch);
            }
        }



    }
}
