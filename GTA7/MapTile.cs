using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GTA7
{
    internal class MapTile
    {
        Texture2D texture;
        Vector2 position;
        
        bool hasStone;
        Texture2D stoneTexture;


        public MapTile(Texture2D texture, Vector2 position)
        {
            this.texture = texture;
            this.position = position;
            this.hasStone = false;
        }

        public MapTile(Texture2D texture, Vector2 position, Texture2D stoneTexture)
        {
            this.texture = texture;
            this.position = position;
            this.hasStone = true;
            this.stoneTexture = stoneTexture;
        }

        public Texture2D Texture
        {
            get { return texture; }
            set { texture = value; }
        }

        public Vector2 Position
        {
            get { return position; }
            set { position = value; }
        }

        public bool IntersectsStone(Rectangle bounds, Vector2 tileOffset)
        {
            if (!hasStone)
            {
                return false;
            }

            Vector2 stonePosition = new Vector2(
                position.X + (texture.Width - stoneTexture.Width) / 2f,
                position.Y + (texture.Height - stoneTexture.Height) / 2f) + tileOffset;
            Rectangle stoneBounds = new Rectangle(
                (int)stonePosition.X,
                (int)stonePosition.Y,
                stoneTexture.Width,
                stoneTexture.Height);

            return bounds.Intersects(stoneBounds);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (hasStone)
            {
                spriteBatch.Draw(texture, position, Color.White);
                spriteBatch.Draw(stoneTexture, 
                    new Vector2(
                        (position.X + texture.Width / 2) - stoneTexture.Width / 2, 
                        (position.Y + texture.Height / 2) - stoneTexture.Height / 2), 
                    Color.White);
            }
            else
            {
                spriteBatch.Draw(texture, position, Color.White);

            }
        }



    }
}
