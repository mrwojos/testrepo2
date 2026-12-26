using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GTA7
{
    internal class MenuItem
    {
        public enum Type { Start, HighScores, Quit}
        public enum State { None = 0, Hovered = 1, Clicked = 2}
        Type type;
        Texture2D texture_active; //Den som används
        Texture2D texture_normal; //Den normala
        Texture2D texture_hover;  //Den som visas när musen hoverar.
        Vector2 position;

        public MenuItem(Type type, Texture2D texture_normal, Texture2D texture_hover, int positionX, int positionY)
        {
            this.type = type;
            texture_active = texture_normal;
            this.texture_normal = texture_normal;
            this.texture_hover = texture_hover;
            position.X = positionX;
            position.Y = positionY;
        }

        /// <summary>
        /// Checks the buttonstate, beetween None, Hoevered or Clicked.
        /// </summary>
        /// <returns>Returns the buttonstate</returns>
        public State GetButtonState()
        {
            Rectangle mouseRectangle = new Rectangle(InputManager.MouseState.Position, new Point(1,1));
            Rectangle itemRectangle = new Rectangle(new Point((int)position.X, (int)position.Y), new Point(texture_active.Width, texture_active.Height));


            if (itemRectangle.Contains(mouseRectangle))
            {
                if (InputManager.MouseState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed)
                {
                    return State.Clicked;
                }

                return State.Hovered;

            }

            return State.None;  
        }

        public Vector2 Position { get { return position; } }

        public Type ButtonType {  get { return type; } }

        public void ChangeToHover()
        {
            texture_active = texture_hover;
        }

        public void ChangeToNormal()
        {
            texture_active = texture_normal;
        }

        public Texture2D GetActiveTexture()
        {
            return texture_active;
        }
    }
}
