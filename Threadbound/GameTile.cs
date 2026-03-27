using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Threadbound
{
    public class GameTile
    {
        Texture2D tileTexture;
        Rectangle tileDisplay;
        Rectangle tileSource;
        Color tileColor;

        public GameTile(Texture2D tileTexture, Rectangle tileDisplay, Rectangle tileSource, Color tileColor)
        {
            this.tileTexture = tileTexture;
            this.tileDisplay = tileDisplay;
            this.tileSource = tileSource;
            this.tileColor = tileColor;
        }

        public Texture2D TileTexture
        {
            get => tileTexture;
        }
        public Rectangle TileDisplay
        {
            get => tileDisplay;
        }
        public Rectangle TileSource
        {
            get => tileSource;
        }
        public Color TileColor
        {
            get => tileColor;
        }
    }
}
