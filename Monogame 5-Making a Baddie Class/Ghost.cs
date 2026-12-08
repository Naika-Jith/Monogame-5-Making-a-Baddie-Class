using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;


namespace Monogame_5_Making_a_Baddie_Class
{
    public class Ghost
    {
        private List<Texture2D> _textures;
        private Vector2 _speed;
        private Rectangle _location;
        private int _textureIndex; // Allows us to control what texture is drawn
        private SpriteEffects _direction;

        public void Update(MouseState mouseState)
        {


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
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_textures[0], _location, Color.White);
        }








    }



}










