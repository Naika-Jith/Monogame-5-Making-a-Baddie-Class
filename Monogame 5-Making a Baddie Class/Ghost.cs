using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Monogame_5_Making_a_Baddie_Class
{
    public class Ghost
    {
        private List<Texture2D> _texture;
        private Vector2 _speed;
        private Rectangle _location;
        private int _textureIndex; // Allows us to control what texture is drawn


        public Rectangle Rect
        {
            get { return _location; }
            // Allows the user access (get) the location Rectangle, but not change it.
            //Add a set if you want to allow the user to change it directly

        }

        public Ghost(List<Texture2D> textures, Rectangle location)
        {
            _texture = textures;
            _textureIndex = 0;
            _speed = Vector2.Zero;
            _location = location;
        }









    }



}










