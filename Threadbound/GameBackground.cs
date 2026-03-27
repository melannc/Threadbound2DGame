using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Threadbound
{
    internal class GameBackground
    {
        Texture2D backgroundTexture;
        Rectangle backgroundRectangle;
        Color backgroundColor;

        public GameBackground(Texture2D backgroundTexture, Rectangle backgroundRectangle, Color backgroundColor)
        {
            this.backgroundTexture = backgroundTexture;
            this.backgroundRectangle = backgroundRectangle;
            this.backgroundColor = backgroundColor;
        }

        public Texture2D BackgroundTexture
        {
            get => backgroundTexture;
        }
        public Rectangle BackgroundRectangle
        {
            get => backgroundRectangle;
        }
        public Color BackgroundColor
        {
            get => backgroundColor;
        }
    }
}
