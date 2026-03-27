using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using Threadbound;

public class Elowena
{
    private Texture2D texture;
    private Vector2 position;
    private Vector2 velocity;

    private float gravity = 0.5f;
    private bool wasJumpKeyUp = true;
    private bool isOnGround = false;

    public Elowena(Texture2D texture, Vector2 startPosition)
    {
        this.texture = texture;
        this.position = startPosition;
        this.velocity = Vector2.Zero;
    }

    public void Update(KeyboardState state, IEnumerable<GameTile> ground, Texture2D landableTexture)
    {
        Rectangle elowenaRect = new Rectangle((int)position.X, (int)position.Y, 128, 128);

        // Reset ground check
        isOnGround = false;

        // Check ground collision BEFORE handling jump
        foreach (var tile in ground)
        {
            if (tile.TileTexture != landableTexture)
                continue;

            Rectangle tileRect = tile.TileDisplay;

            if (elowenaRect.Intersects(tileRect))
            {
                if (elowenaRect.Bottom >= tileRect.Top && elowenaRect.Top < tileRect.Top && velocity.Y >= 0)
                {
                    position.Y = tileRect.Top - elowenaRect.Height;
                    velocity.Y = 0;
                    isOnGround = true;
                }
            }
        }

        // Jumping logic using W
        if (state.IsKeyDown(Keys.W) && wasJumpKeyUp && isOnGround)
        {
            velocity.Y = -12f; // Jump force
        }

        wasJumpKeyUp = !state.IsKeyDown(Keys.W);

        // Apply gravity
        velocity.Y += gravity;

        // Horizontal movement
        if (state.IsKeyDown(Keys.A))
            velocity.X = -4;
        else if (state.IsKeyDown(Keys.D))
            velocity.X = 4;
        else
            velocity.X = 0;

        // Apply velocity to position
        position += velocity;
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D debugRect)
    {
        // Draw Elowena
        spriteBatch.Draw(texture, new Rectangle((int)position.X, (int)position.Y, 128, 128), Color.White);

        // Debug: draw red rectangle collider
        spriteBatch.Draw(debugRect, new Rectangle((int)position.X, (int)position.Y, 128, 128), Color.Red * 0.3f);
    }
}
