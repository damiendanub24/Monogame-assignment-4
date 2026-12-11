using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Monogame_assignment_4
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Rectangle window, bombRect, pliersRect;

        SpriteFont timeFont;

        float seconds;

        Texture2D bombTexture, bombBoomTexture, pliersTexture;

        MouseState mouseState;

        SoundEffect explode;

        SoundEffectInstance explodeInstance;

        Boolean exploded;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            this.Window.Title = "Monogame assignment 4";
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();

            window = new Rectangle(0, 0, 800, 500);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            bombRect = new Rectangle(50, 50, 700, 400);
            seconds = 0;
            exploded = false;
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            timeFont = Content.Load<SpriteFont>("TimeFont");
            bombTexture = Content.Load<Texture2D>("bomb");
            bombBoomTexture = Content.Load<Texture2D>("boom");
            pliersTexture = Content.Load<Texture2D>("pliers");
            explode = Content.Load<SoundEffect>("explosion");
            explodeInstance = explode.CreateInstance();
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            this.Window.Title = mouseState.Position.ToString();
            seconds += (float)gameTime.ElapsedGameTime.TotalSeconds;
            mouseState = Mouse.GetState();
            pliersRect.Location = mouseState.Position;
            _spriteBatch.Begin();
            _spriteBatch.Draw(pliersTexture, pliersRect, Color.White);
            _spriteBatch.End();
           
            if (mouseState.LeftButton == ButtonState.Pressed)
            {
                seconds = 0f;
            }
            if (seconds >= 15)
            {
                explodeInstance.Play();
                seconds = 0f;
                exploded = true;
            }

            if (exploded == true && explodeInstance.State == SoundState.Stopped)
            {
                Exit();
            }
            
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here

            _spriteBatch.Begin();

            _spriteBatch.Draw(bombTexture, bombRect, Color.White);
            _spriteBatch.DrawString(timeFont, seconds.ToString("0:00"), new Vector2(270, 200), Color.Black);
            if (exploded == true)
            {
                _spriteBatch.Draw(bombBoomTexture, bombRect, Color.White);
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
