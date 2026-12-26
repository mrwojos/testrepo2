using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace GTA7
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            //Windowsize
            _graphics.PreferredBackBufferWidth = 1000;
            _graphics.PreferredBackBufferHeight = 1000;
            _graphics.ApplyChanges();

        }

        protected override void Initialize()
        {
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            GameElements.LoadContent(Content, Window);
        }

        protected override void Update(GameTime gameTime)
        {
            InputManager.UpdateStates();


            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            if (GameElements.currentState == GameElements.State.Menu)
            {
                GameElements.State previousState = GameElements.currentState;
                GameElements.currentState = GameElements.MenuUpdate(gameTime);

                if (previousState == GameElements.State.Menu && GameElements.currentState == GameElements.State.Run)
                {
                    GameElements.Reset(Window, Content);
                }
            }
            else if (GameElements.currentState == GameElements.State.Run)
            {
                GameElements.currentState = GameElements.RunUpdate(Content, Window, gameTime);
            }
            else if (GameElements.currentState == GameElements.State.HighScore)
            {
                GameElements.currentState = GameElements.HighScoreUpdate();
            }
            else if (GameElements.currentState == GameElements.State.Quit)
            {
                Exit();
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin();            

            if (GameElements.currentState == GameElements.State.Menu)
            {
                GameElements.MenuDraw(_spriteBatch);
            }
            else if (GameElements.currentState == GameElements.State.Run)
            {
                GameElements.RunDraw(_spriteBatch);
            }
            else if (GameElements.currentState == GameElements.State.HighScore)
            {
                GameElements.HighScoreDraw(_spriteBatch);
            }

            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
