using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace Threadbound
{
    public class Enemy
    {
        public Texture2D Texture;
        public Rectangle Display;
        public Rectangle Source;
        public Color Color;

        private bool isAlive = true;
        private float attackCooldown = 1.0f;
        private float attackTimer = 0f;
        private Rectangle attackBox;
        private bool isAttacking = false;

        private float verticalVelocity = 0f;
        private float gravity = 1f;
        private bool isGrounded = false;


        public Enemy(Texture2D texture, Rectangle display, Rectangle source, Color color)
        {
            Texture = texture;
            Display = display;
            Source = source;
            Color = color;
        }

        public void Update(GameTime gameTime, Vector2 playerPosition, List<GameTile> ground, Texture2D collisionTile)
        {
            if (!isAlive) return;

            attackTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;

            // === Movement toward player (horizontal only)
            if (playerPosition.X < Display.X) Display.X -= 1;
            else if (playerPosition.X > Display.X) Display.X += 1;

            // === Apply gravity
            verticalVelocity += gravity;
            Display.Y += (int)verticalVelocity;

            // === Vertical collision with ground tiles
            isGrounded = false;

            foreach (var tile in ground)
            {
                if (tile.TileTexture == collisionTile && Display.Intersects(tile.TileDisplay))
                {
                    // Check if falling onto the tile
                    if (verticalVelocity > 0 &&
                        Display.Bottom >= tile.TileDisplay.Top &&
                        Display.Bottom <= tile.TileDisplay.Top + verticalVelocity + 2)
                    {
                        Display.Y = tile.TileDisplay.Top - Display.Height;
                        verticalVelocity = 0f;
                        isGrounded = true;
                        break;
                    }
                }
            }

            // === Create attack box (remake after position update)
            int attackRange = 40;
            attackBox = new Rectangle(
                Display.X + (Display.Width / 2) - (attackRange / 2),
                Display.Y,
                attackRange,
                Display.Height
            );
        }


        public bool CanAttack(Rectangle playerBounds)
        {
            if (!isAlive) return false;
            if (attackTimer <= 0 && attackBox.Intersects(playerBounds))
            {
                attackTimer = attackCooldown;
                return true;
            }
            return false;
        }

        public bool Intersects(Rectangle rect)
        {
            return isAlive && Display.Intersects(rect);
        }

        public void TakeDamage()
        {
            isAlive = false;
        }

        public void Draw(SpriteBatch spriteBatch, Texture2D debugTex)
        {
            if (!isAlive) return;

            spriteBatch.Draw(Texture, Display, Source, Color);

            // Optional debug
            spriteBatch.Draw(debugTex, attackBox, Color.Purple * 0.4f);
        }
    }

}
