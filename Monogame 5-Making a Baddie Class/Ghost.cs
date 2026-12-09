using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;


namespace Monogame_5_Making_a_Baddie_Class
{
    public class Ghost
    {
        private List<Texture2D> _textures;
        private Vector2 _speed;
        private Rectangle _location;
        private int _textureIndex; // Allows us to control what texture is drawn
        private SpriteEffects _direction;
        private float _animationSpeed;
        private float _seconds;

        public void Update(GameTime gameTime, MouseState mouseState)
        {

            // Horizontal movement
            if (mouseState.X < _location.X)
            {
                _direction = SpriteEffects.FlipHorizontally;
                _speed.X = -1;
            }
            else if (mouseState.X > _location.X)
            {
                _direction = SpriteEffects.None;
                _speed.X = 1;
            }

            // Vertical movement
            if (mouseState.Y < _location.Y)
            {
                _speed.Y = -1;
            }
            else if (mouseState.Y > _location.Y)
            {
                _speed.Y = 1;
            }

            //Only move if the mouse button is down
            if (mouseState.LeftButton == ButtonState.Released)
            {
                _speed = Vector2.Zero; //Sets speed to zero if mouse not clicked
                _textureIndex = 0; //This displays the correct texture,-
                _seconds = 0f; //and resets our frame timer
            }


            // Apply movement
            _location.Offset(_speed);

        }




        public Rectangle Rect
        {
            get { return _location; }
            // Allows the user access (get) the location Rectangle, but not change it.
            //Add a set if you want to allow the user to change it directly

        }

        public Ghost(List<Texture2D> textures, Rectangle location)//The Constructor
        {
            _textures = textures;
            _textureIndex = 0;
            _speed = Vector2.Zero;
            _location = location;
            _direction = SpriteEffects.None;
            _location.Offset(_speed);
            _animationSpeed = 0.2f;
            _seconds = 0;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_textures[_textureIndex], _location, null, Color.White, 0f, Vector2.Zero, _direction, 1);
            
            //_textures[0] specified the texture to draw
            //_location specifes the rectangle to draw into
            //_direction applies the SpriteEffects

        }


    }



}










