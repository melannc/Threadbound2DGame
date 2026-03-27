using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Threadbound
{
    public class MenuButton
    {
        public Rectangle Bounds;
        public string Text;
        public bool IsHovered;
        public bool WasClicked;

        private SpriteFont font;
        private Texture2D debugBox;
        private Action onClick; // <-- ADD THIS

        public MenuButton(string text, Rectangle bounds, SpriteFont font, Texture2D debugBox, Action onClick)
        {
            Text = text;
            Bounds = bounds;
            this.font = font;
            this.debugBox = debugBox;
            this.onClick = onClick;
        }

        public void Update(MouseState mouse, MouseState prevMouse)
        {
            Point mousePoint = new Point(mouse.X, mouse.Y);
            IsHovered = Bounds.Contains(mousePoint);

            if (IsHovered &&
                mouse.LeftButton == ButtonState.Pressed &&
                prevMouse.LeftButton == ButtonState.Released)
            {
                WasClicked = true;
                onClick?.Invoke(); // <--- This triggers your lambda
            }
            else
            {
                WasClicked = false;
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            Color color = IsHovered ? Color.Yellow : Color.White;
            spriteBatch.Draw(debugBox, Bounds, color * 0.2f);

            Vector2 textSize = font.MeasureString(Text);
            Vector2 textPos = new Vector2(
                Bounds.X + (Bounds.Width - textSize.X) / 2,
                Bounds.Y + (Bounds.Height - textSize.Y) / 2
            );

            spriteBatch.DrawString(font, Text, textPos, color);
        }
    }

}
