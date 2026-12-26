using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GTA7
{
    internal class GameObject
    {
        protected Texture2D texture;
        protected Vector2 position;

        public GameObject(Texture2D texture, float X, float Y)
        {
            this.texture = texture;
            this.position.X = X;
            this.position.Y = Y;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            //TODO: metod
        }

        //====================
        // EGENSKAPER
        //====================

        public float X
        {
            get {  return position.X; }
        }

        public float Y
        {
            get { return position.Y; }
        }

        public float Width
        {
            get { return texture.Width; }
        }

        public float Height
        { 
            get { return texture.Height; } 
        }




    }
}
