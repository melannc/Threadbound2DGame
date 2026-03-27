using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace MP6
{
    internal class KnightSprite
    {
        Texture2D knightTexture;
        Rectangle knightDisplay;
        Rectangle knightSource;
        Color knightColor;
        int knightIndex;

        bool facingRight = true;

        double animationTimer = 0;
        double animationInterval = 100;

        int animationIndex = 0;

        List<Point> idleFrames = new List<Point>
        {
            new Point(0, 0),
            new Point(1, 0),
            new Point(2, 0),
            new Point(3, 0),
            new Point(4, 0),
            new Point(5, 0),
            new Point(6, 0),
            new Point(7, 0),
        };

        List<Point> runFrames = new List<Point>
        {
            new Point(8, 0),
            new Point(9, 0),
            new Point(0, 1),
            new Point(1, 1),
            new Point(2, 1),
            new Point(3, 1),
            new Point(4, 1),
        };

        List<Point> jumpFrames = new List<Point>
        {
            new Point(8, 3),
            new Point(9, 3),
        };

        List<Point> fallFrames = new List<Point>
        {
            new Point(1, 4),
            new Point(2, 4),
            new Point(3, 4),
            new Point(4, 4),
        };

        List<Point> dieFrames = new List<Point>
        {
            new Point(6, 4),
            new Point(7, 4),
            new Point(9, 4),
            new Point(0, 5),
            new Point(1, 5),
            new Point(2, 5),
            new Point(3, 5),
            new Point(4, 5),
            new Point(5, 5),
            new Point(6, 5),
            new Point(7, 5),
            new Point(8, 5),
        };

        public KnightSprite(Texture2D knightTexture, Rectangle knightDisplay, Rectangle knightSource, Color knightColor)
        {
            this.knightTexture = knightTexture;
            this.knightDisplay = knightDisplay;
            this.knightSource = knightSource;
            this.knightColor = knightColor;
        }

        public Texture2D KnightTexture
        {
            get => knightTexture;
        }

        public Rectangle KnightDisplay
        {
            get => knightDisplay;
            set => knightDisplay = value;
        }

        public Rectangle KnightSource
        {
            get => knightSource;
        }

        public Color KnightColor
        {
            get => knightColor;
        }

        public bool FacingRight
        {
            get => facingRight;
            set => facingRight = value;
        }

        public void SetPosition(Vector2 pos)
        {
            knightDisplay.X = (int)pos.X;
            knightDisplay.Y = (int)pos.Y;
        }

        public void IdleAnimation(GameTime gameTime)
        {
            animationTimer += gameTime.ElapsedGameTime.TotalMilliseconds;

            if (animationTimer > animationInterval)
            {
                animationIndex++;
                if (animationIndex >= idleFrames.Count)
                    animationIndex = 0;

                Point frame = idleFrames[animationIndex];
                knightSource.X = frame.X * knightSource.Width;
                knightSource.Y = frame.Y * knightSource.Height;

                animationTimer = 0;
            }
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
                knightSource.X = frame.X * knightSource.Width;
                knightSource.Y = frame.Y * knightSource.Height;

                animationTimer = 0;
            }
        }

        public void JumpAnimation(GameTime gameTime)
        {
            animationTimer += gameTime.ElapsedGameTime.TotalMilliseconds;

            if (animationTimer > animationInterval)
            {
                animationIndex++;
                if (animationIndex >= jumpFrames.Count)
                    animationIndex = 0;

                Point frame = jumpFrames[animationIndex];
                knightSource.X = frame.X * knightSource.Width;
                knightSource.Y = frame.Y * knightSource.Height;

                animationTimer = 0;
            }
        }

        public void FallAnimation(GameTime gameTime)
        {
            animationTimer += gameTime.ElapsedGameTime.TotalMilliseconds;

            if (animationTimer > animationInterval)
            {
                animationIndex++;
                if (animationIndex >= fallFrames.Count)
                    animationIndex = 0;

                Point frame = fallFrames[animationIndex];
                knightSource.X = frame.X * knightSource.Width;
                knightSource.Y = frame.Y * knightSource.Height;

                animationTimer = 0;
            }
        }

        public void DieAnimation(GameTime gameTime)
        {
            animationTimer += gameTime.ElapsedGameTime.TotalMilliseconds;

            if (animationTimer > animationInterval)
            {
                if (animationIndex < dieFrames.Count - 1)
                {
                    animationIndex++;
                }

                Point frame = dieFrames[animationIndex];
                knightSource.X = frame.X * knightSource.Width;
                knightSource.Y = frame.Y * knightSource.Height;

                animationTimer = 0;
            }
        }

        public void ResetAnimation()
        {
            animationIndex = 0;
            animationTimer = 0;
        }

    }
}
