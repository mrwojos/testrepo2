using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static GTA7.GameElements;

namespace GTA7
{
    internal static class Menu
    {
        static List<MenuItem> buttons = new List<MenuItem>();

        static Texture2D menuBackground;
        static Vector2 menuBackgroundPosition;

        static Texture2D menuLogo;
        static Vector2 menuLogoPosition;

        static Texture2D menuItemStart;
        static Texture2D menuItemStartHover;

        static Texture2D menuItemHighscores;
        static Texture2D menuItemHighscoresHover;

        static Texture2D menuItemExit;
        static Texture2D menuItemExitHover;

        static Texture2D menuHighScoresBox;
        static Vector2 menuHighScoresBoxPosition;

        static Texture2D menuItemBackActive;
        static Texture2D menuItemBack;
        static Texture2D menuItemBackHover;
        static Vector2 menuItemBackPosition;

        /// <summary>
        /// Loads all menusprites into memory.
        /// </summary>
        /// 
        public static void InitializeAndLoadMenuContents(ContentManager content)
        {
            menuBackground = content.Load<Texture2D>("images/menu/menu_background");
            menuLogo = content.Load<Texture2D>("images/logos/gta7-256");
            menuItemStart = content.Load<Texture2D>("images/menu/menu_item_start");
            menuItemHighscores = content.Load<Texture2D>("images/menu/menu_item_highscores");
            menuItemExit = content.Load<Texture2D>("images/menu/menu_item_exit");
            menuItemBack = content.Load<Texture2D>("images/menu/menu_item_back");
            menuHighScoresBox = content.Load<Texture2D>("images/menu/menu_highscores");

            menuItemStartHover = content.Load<Texture2D>("images/menu/hover/menu_item_start_hover");
            menuItemHighscoresHover = content.Load<Texture2D>("images/menu/hover/menu_item_highscores_hover");
            menuItemExitHover = content.Load<Texture2D>("images/menu/hover/menu_item_exit_hover");
            menuItemBackHover = content.Load<Texture2D>("images/menu/hover/menu_item_back_hover");

            menuBackgroundPosition.X = 0;
            menuBackgroundPosition.Y = 0;

            menuLogoPosition.X = 500 - menuLogo.Width / 2;
            menuLogoPosition.Y = 300 - menuLogo.Height / 2;


            buttons.Add(new MenuItem(MenuItem.Type.Start, menuItemStart, menuItemStartHover, 500 - menuItemStart.Width / 2, 500 - menuItemStart.Height/2));
            buttons.Add(new MenuItem(MenuItem.Type.HighScores, menuItemHighscores, menuItemHighscoresHover, 500 - menuItemHighscores.Width / 2, 650 - menuItemHighscores.Height / 2));
            buttons.Add(new MenuItem(MenuItem.Type.Quit, menuItemExit, menuItemExitHover, 500 - menuItemExit.Width / 2, 800 - menuItemExit.Height / 2));




            // SetupMenuPositions();
        }

        /// <summary>
        /// Sets up menu positions.
        /// </summary>
        public static void SetupMenuPositions()
        {

            menuHighScoresBoxPosition.X = 500 - menuHighScoresBox.Width / 2;
            menuHighScoresBoxPosition.Y = 400 - menuHighScoresBox.Height / 2;

            menuItemBackPosition.X = 500 - menuItemBack.Width / 2;
            menuItemBackPosition.Y = 850 - menuItemBack.Height / 2;
        }

        /// <summary>
        /// Updaterar menyn varje frame när den är akriv
        /// </summary>
        /// <param name="gameTime"></param>
        /// <returns>Returnerar spelstaten, och om den ska ändras</returns>
        public static State MenuUpdate(GameTime gameTime)
        {
            foreach (MenuItem i in buttons)
            {
                switch (i.GetButtonState())
                {
                    case MenuItem.State.Clicked:
                        switch (i.ButtonType)
                        {
                            case MenuItem.Type.Start:
                                GameElements.currentState = State.Run;
                                return State.Run;
                            case MenuItem.Type.HighScores:
                                GameElements.currentState = State.HighScore;
                                return State.HighScore;
                            case MenuItem.Type.Quit:
                                return State.Quit;
                        }
                        break;
                    case MenuItem.State.Hovered:
                        i.ChangeToHover();
                        break;
                    case MenuItem.State.None:
                        i.ChangeToNormal();
                        break;
                }
            }
            return State.Menu; //remove.
        }


        /// <summary>
        /// Draws out the menu.
        /// </summary>
        /// <param name="spriteBatch"></param>
        public static void MenuDraw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(menuBackground, menuBackgroundPosition, Color.White);
            spriteBatch.Draw(menuLogo, menuLogoPosition, Color.White);

            foreach (MenuItem i in buttons)
            {
                spriteBatch.Draw(i.GetActiveTexture(), i.Position, Color.White);

            }
        }

        public static void MenuHighScoresDraw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(menuHighScoresBox, menuHighScoresBoxPosition, Color.White);
            spriteBatch.Draw(menuItemBack, menuItemBackPosition, Color.White);
        }
    }
}
