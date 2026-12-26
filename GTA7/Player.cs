using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace GTA7
{
    internal class Player : Vehicle
    {
        private string name;
        private int score;
        private int highScore;

        /// <summary>
        /// In degrees.
        /// </summary>
        private int rotationAngle = 0;

        public Player(Texture2D texture, float X, float Y, float speedX, float speedY) : base(texture, X, Y, speedX, speedY)
        {

        }

        public void Update(float deltaTime)
        {
            //Starts with no direction. /Last direction
            Vector2 direction = Vector2.Zero;

            if (InputManager.KeyboardState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.W)) direction.Y -= 1f;
            if (InputManager.KeyboardState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.S)) direction.Y += 1f;
            if (InputManager.KeyboardState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.A)) direction.X -= 1f;
            if (InputManager.KeyboardState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.D)) direction.X += 1f;

            //Only update texture when car is moving.
            if (direction != Vector2.Zero)
            {
                //To not go quicker diagonally.
                direction.Normalize();

                //Radian --> Angle
                rotationAngle = (int)Math.Round(Math.Atan2(direction.X, -direction.Y) * 180.0 / Math.PI);
                if (rotationAngle < 0)
                {
                    rotationAngle += 360;
                }
            }

            Accelerate(direction, deltaTime);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(texture, position, null, Color.White, (rotationAngle * (float)(Math.PI / 180)), new Vector2(texture.Width / 2, texture.Height / 2), 1.0f, SpriteEffects.None, 0f);
        }

        public string Name
        {
            get { return name; }
        }

        public int Score 
        {
            get { return score; }
        }

        public int HighScore
        {
            get { return highScore; }
        }

        public int RotationAngle
        {
            get { return rotationAngle; }
        }

    }
}
