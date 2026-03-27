using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Threadbound
{
    internal class ElowenaSprite
    {

        Texture2D elowenaTexture;
        Rectangle elowenaDisplay;
        Rectangle elowenaSource;
        Color elowenaColor;

        int frameWidth;
        int frameHeight;

        bool isDying = false;   
        bool facingRight = true;

        double animationTimer = 0;
        double animationInterval = 100;
        double deathAnimationInterval = 300;
        int animationIndex = 0;

        private bool deathAnimationComplete = false;

        public bool DeathAnimationComplete => deathAnimationComplete;

        public void ResetDeathAnimation()
        {
            deathAnimationComplete = false;
        }

        List<Point> runFrames = new List<Point>
        {
            new Point(0, 0),
            new Point(1, 0),
            new Point(2, 0),
            new Point(3, 0),
            new Point(4, 0),
            new Point(5, 0),
        };
        List<Point> jumpFrames = new List<Point>
        {
            new Point(0, 2),
            new Point(1, 2),
            new Point(2, 2),
        };
        List<Point> deadFrames = new List<Point>
        {
            new Point(0, 1),
            new Point(1, 1),
            new Point(2, 1),
            new Point(3, 1),
        };

        public ElowenaSprite(Texture2D elowenaTexture, Rectangle elowenaDisplay, Rectangle elowenaSource, Color elowenaColor)
        {
            this.elowenaTexture = elowenaTexture;
            this.elowenaDisplay = elowenaDisplay;
            this.elowenaSource = elowenaSource;
            this.elowenaColor = elowenaColor;

            this.frameWidth = elowenaSource.Width;
            this.frameHeight = elowenaSource.Height;
        }
        public bool IsDying()
        {
            return isDying;
        }

        public Texture2D ElowenaTexture { get => elowenaTexture; set => elowenaTexture = value; }
        public Rectangle ElowenaDisplay { get => elowenaDisplay; set => elowenaDisplay = value; }
        public Rectangle ElowenaSource { get => elowenaSource; set => elowenaSource = value; }
        public Color ElowenaColor { get => elowenaColor; set => elowenaColor = value; }
        public bool FacingRight { get => facingRight; set => facingRight = value; }
        public void SetPosition(Vector2 newPosition)
        {
            elowenaDisplay = new Rectangle((int)newPosition.X, (int)newPosition.Y + 10, elowenaDisplay.Width, elowenaDisplay.Height);
        }

        public void SetDying()
        {
            isDying = true;
            animationIndex = 0;
            animationTimer = 0;
        }
        public void RunAnimation(GameTime gameTime)
        {
            animationTimer += gameTime.ElapsedGameTime.TotalMilliseconds;

            if (animationTimer > animationInterval)
            {
                animationIndex++;
                if (animationIndex >= runFrames.Count)
                    animationIndex = 0;

                Point frame = runFrames[animationIndex];
                elowenaSource.X = frame.X * frameWidth;
                elowenaSource.Y = frame.Y * frameHeight;


                animationTimer = 0;
            }
        }
        public void JumpAnimation(float verticalVelocity)
        {
            Point frame;

            if (verticalVelocity < 0f)
            {
                // Jumping upward — use first frame
                frame = jumpFrames[0];
            }
            else if (verticalVelocity >= 0f && verticalVelocity < 10f)
            {
                // Start of falling — use second frame
                frame = jumpFrames[1];
            }
            else
            {
                // Faster falling — use third frame
                frame = jumpFrames[2];
            }

            elowenaSource.X = frame.X * frameWidth;
            elowenaSource.Y = frame.Y * frameHeight;
        }
        public void DeadAnimation(GameTime gameTime)
        {
            animationTimer += gameTime.ElapsedGameTime.TotalMilliseconds;

            if (animationTimer > deathAnimationInterval)
            {
                animationIndex++;
                if (animationIndex >= deadFrames.Count)
                    animationIndex = 0;

                Point frame = deadFrames[animationIndex];
                elowenaSource.X = frame.X * frameWidth;
                elowenaSource.Y = frame.Y * frameHeight;


                animationTimer = 0;

            }
            if (animationIndex >= deadFrames.Count - 1)
            {
                deathAnimationComplete = true;
                animationIndex = deadFrames.Count - 1; // Stay on last frame
            }



        }


    }
}



