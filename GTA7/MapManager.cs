using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GTA7
{
    internal static class MapManager
    {
        public enum CollisionStatus { Collision, NoCollision };
        static Texture2D mapTileNormal;
        static Texture2D mapStone; 

        public static void LoadMap(ContentManager content, GameWindow window)
        {
            mapTileNormal = content.Load<Texture2D>("images/map/Grass_tile");
            mapStone = content.Load<Texture2D>("images/map/Stone");

            GenerateStartTiles(window);

        }

        static void GenerateStartTiles(GameWindow window)
        {
            Vector2 screenCenter = new Vector2(
                window.ClientBounds.Width / 2f,
                window.ClientBounds.Height / 2f);
            Vector2 mapOffset = screenCenter - new Vector2(
                30 * mapTileNormal.Width,
                30 * mapTileNormal.Height);
            Random rnd = new Random();

            for (int i = 0; i < 60; i++)
            {
                for (int j = 0; j < 60; j++)
                {
                    Vector2 position = new Vector2(
                        i * mapTileNormal.Width,
                        j * mapTileNormal.Height) + mapOffset;

                    if (rnd.Next(1,20) == 1) //How often stones generate on a tile
                    { 
                        Map.MapTiles[i, j] = new MapTile(mapTileNormal, position, mapStone);
                    }
                    else
                    {
                        Map.MapTiles[i, j] = new MapTile(mapTileNormal, position);
                    }
                }
            }


        }

        public static void DrawMap(SpriteBatch spriteBatch)
        {
            foreach (MapTile tile in Map.MapTiles)
            {
                tile.Draw(spriteBatch);
            }
        }

        public static CollisionStatus UpdateMap(Player plr, float deltaTime, out Vector2 appliedOffset)
        {
            appliedOffset = -plr.Speed * deltaTime;

            if (WouldCollideWithStone(plr.Bounds, appliedOffset))
            {
                appliedOffset = Vector2.Zero;
                return CollisionStatus.Collision;
            }

            foreach (MapTile tile in Map.MapTiles)
            {
                tile.Position += appliedOffset;
            }

            return CollisionStatus.NoCollision;
        }

        public static bool WouldCollideWithStone(Rectangle vehicleBounds, Vector2 tileOffset)
        {
            foreach (MapTile tile in Map.MapTiles)
            {
                if (tile.IntersectsStone(vehicleBounds, tileOffset))
                {
                    return true;
                }
            }

            return false;
        }



    }
}
