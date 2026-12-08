using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace Monogame_5_Making_a_Baddie_Class
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        List<Texture2D> ghostTextures;

        Texture2D titleTexture;
        Texture2D backgroundTexture;
        Texture2D endTetxure;
        Texture2D marioTexture;

        MouseState mouseState;

        Random random;

        enum Screen
        {
            Title,
            House,
            End
        }

        Screen screen;
        Rectangle window;

        Ghost ghost1;


        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            ghostTextures = new List<Texture2D>();

            random = new Random();

            window = new Rectangle(0, 0, 800, 600);
            _graphics.PreferredBackBufferWidth  = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();

            base.Initialize();

            ghost1 = new Ghost(ghostTextures, new Rectangle(150, 250, 40, 40));

        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here


           
            titleTexture = Content.Load<Texture2D>("haunted-title");
            backgroundTexture = Content.Load<Texture2D>("haunted-background");
            endTetxure = Content.Load<Texture2D>("haunted-end-screen");
            marioTexture = Content.Load<Texture2D>("mario");

           
            ghostTextures.Add(Content.Load<Texture2D>("boo-stopped"));

          
            for (int i = 1; i <= 8; i++)
            {
                ghostTextures.Add(Content.Load<Texture2D>("boo-move-" + i));
            }



        }



        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here


            mouseState = Mouse.GetState();
            ghost1.Update(mouseState);

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Azure);

            // TODO: Add your drawing code here

            _spriteBatch.Begin();
            _spriteBatch.Draw(backgroundTexture, window, Color.White);
            ghost1.Draw(_spriteBatch);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
