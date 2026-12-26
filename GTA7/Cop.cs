using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace GTA7
{
    internal class Cop : PhysicalObject
    {
        private int rotationAngle = 0;

        public Cop(Texture2D texture, float X, float Y, float speedX, float speedY) : base(texture, X, Y, speedX, speedY)
        {

        }

        public void Update(Player plr, Vector2 worldOffset, float deltaTime)
        {
            Vector2 direction = new Vector2(plr.X - X, plr.Y - Y);
            if (direction != Vector2.Zero)
            {
                direction.Normalize(); 
                rotationAngle = (int)Math.Round(Math.Atan2(direction.X, -direction.Y) * 180.0 / Math.PI); //Radian --> Angle
                if (rotationAngle < 0)
                {
                    rotationAngle += 360;
                }
            }

            Accelerate(direction, deltaTime);
            Vector2 desiredMovement = worldOffset + Speed * deltaTime;

            if (MapManager.WouldCollideWithStone(Bounds, -desiredMovement))
            {
                IsAlive = false;
                return;
            }

            position += desiredMovement;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            //The long draw version so we can draw the rotationangle
            spriteBatch.Draw(
                texture,
                position,
                null,
                Color.White,
                rotationAngle * (float)(Math.PI / 180),
                new Vector2(texture.Width / 2f, texture.Height / 2f),
                1f,
                SpriteEffects.None,
                0f);
        }


    }
}
