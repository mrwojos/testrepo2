using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GTA7
{
    internal static class GameElements
    {
        public enum State { Menu, Run, HighScore, Quit };
        public static State currentState = State.Menu;
        
        private static Player player;

        public static void Initialize()
        {

        }

        public static void LoadContent(ContentManager content, GameWindow window)
        {
            Menu.InitializeAndLoadMenuContents(content);
            MapManager.LoadMap(content, window);
            CopManager.LoadCopContent(content);
        }

        public static State MenuUpdate(GameTime gameTime)
        {
            return Menu.MenuUpdate(gameTime);
        }

        public static void MenuDraw(SpriteBatch spriteBatch)
        {
            Menu.MenuDraw(spriteBatch);
        }

        public static State RunUpdate(ContentManager content, GameWindow window, GameTime gameTime)
        {
            //Time since game start.
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            player.Update(deltaTime);

            if (MapManager.UpdateMap(player, deltaTime, out Vector2 mapOffset) == MapManager.CollisionStatus.Collision)
            {
                return State.Menu;
            }

            if (CopManager.Update(player, mapOffset, deltaTime, window))
            {
                return State.Menu;
            }

            return State.Run;
        }

        public static void RunDraw(SpriteBatch spriteBatch)
        {
            MapManager.DrawMap(spriteBatch);
            CopManager.Draw(spriteBatch);
            player.Draw(spriteBatch);
        }

        public static State HighScoreUpdate()
        {
            return State.Menu; //remove.
        }

        public static void HighScoreDraw(SpriteBatch spriteBatch)
        {

        }

        public static void Reset(GameWindow window, ContentManager content)
        {
            Texture2D playerTexture = content.Load<Texture2D>("images/player/player_car");
            player = new Player(playerTexture, window.ClientBounds.Width / 2f, window.ClientBounds.Height / 2f, 0, 0);
            CopManager.Reset(player, window);
        }

    }
}
