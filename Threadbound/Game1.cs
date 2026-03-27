using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using static Threadbound.MainMenu;

namespace Threadbound
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private GameState currentGameState = GameState.MainMenu;
        private SpriteFont menuFont;
        private List<MenuButton> menuButtons;
        private MouseState currentMouse;
        private MouseState previousMouse;

        private Texture2D backgroundImage;

        private Texture2D tileTexture;
        private Texture2D secondTileTexture;
        private Texture2D WitchTexture;

        ElowenaSprite Elowena;

        private Rectangle playerBounds;

        Texture2D elowenaSpriteSheet;
        int frameWidth;
        int frameHeight;

        private List<GameTile> ground;
        private List<GameTile> backgroundTiles;
        private List<GameTile> random;

        Vector2 position = new Vector2(200, 600);
        Vector2 respawnPoint = new Vector2(200, 600);
        float moveSpeed = 5f;
        float verticalVelocity = 10f;
        float gravity = 1;
        bool isGrounded = false;

        private List<Enemy> enemies = new List<Enemy>();
        private Texture2D enemyTexture;
        private Rectangle attackBox;
        private bool isAttacking = false;
        private float attackTimer = 0f;
        private const float attackDuration = 0.2f;


        private Matrix cameraTransform;
        private Vector2 cameraPosition = Vector2.Zero;
        private float cameraSpeed = 10f;

        private Texture2D debugRectangle;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            _graphics.PreferredBackBufferWidth = 1280;
            _graphics.PreferredBackBufferHeight = 1024;
        }

        protected override void Initialize()
        {
            ground = new List<GameTile>();
            backgroundTiles = new List<GameTile>();
            random = new List<GameTile>();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            debugRectangle = new Texture2D(GraphicsDevice, 1, 1);
            debugRectangle.SetData(new[] { Color.White });

            menuFont = Content.Load<SpriteFont>("MenuFont");

            menuButtons = new List<MenuButton>
            {
                new MenuButton("Start Game", new Rectangle(500, 400, 300, 60), menuFont, debugRectangle, () =>
                {
                    currentGameState = GameState.Playing;
                }),
                new MenuButton("Exit", new Rectangle(500, 480, 300, 60), menuFont, debugRectangle, () =>
                {
                    Exit();
                })
            };


            backgroundImage = Content.Load<Texture2D>("bg2"); // Don't include the extension

            elowenaSpriteSheet = Content.Load<Texture2D>("NewElowenaSprite");
            frameWidth = elowenaSpriteSheet.Width / 6; 
            frameHeight = elowenaSpriteSheet.Height / 3;

            Rectangle elowenaDisplay = new Rectangle((int)position.X, (int)position.Y + 20, 128, 128); // Desired on-screen size
            Rectangle elowenaSource = new Rectangle(0, 0, frameWidth, frameHeight); // Correct frame size from sheet
            Elowena = new ElowenaSprite(elowenaSpriteSheet, elowenaDisplay, elowenaSource, Color.White);

            tileTexture = Content.Load<Texture2D>("testtile");
            secondTileTexture = Content.Load<Texture2D>("testtile");
            WitchTexture = Content.Load<Texture2D>("Witch");

            enemyTexture = Content.Load<Texture2D>("Witch"); // Replace with your downloaded enemy

            Rectangle enemySource = new Rectangle(0, 0, enemyTexture.Width, enemyTexture.Height);

            Rectangle enemyDisplay = new Rectangle((int)position.X + 200, (int)position.Y, 128, 128);



            enemies.Add(new Enemy(enemyTexture, enemyDisplay, enemySource, Color.White));

            Rectangle tileSource = new Rectangle(0, 0, tileTexture.Width / 6, tileTexture.Height);
            Rectangle secondTileSource = new Rectangle((tileTexture.Width / 6) * 4, 0, tileTexture.Width / 6, tileTexture.Height);
            Rectangle WitchSource = new Rectangle(0, 0, WitchTexture.Width, WitchTexture.Height);
            Color tileColor = Color.White;

            for (int i = 0; i < 1; i++)
            {
                Rectangle WitchDisplay = new Rectangle(i * 64, 704, 128, 128);
                random.Add(new GameTile(WitchTexture, WitchDisplay, WitchSource, tileColor));
            }
            // Background tiles
            for (int i = 20; i <= 22; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 896, 64, 64);
                backgroundTiles.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 20; i <= 22; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 832, 64, 64);
                backgroundTiles.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 19; i <= 20; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 768, 64, 64);
                backgroundTiles.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 18; i <= 23; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 704, 64, 64);
                backgroundTiles.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 27; i <= 33; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 512, 64, 64);
                backgroundTiles.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 28; i <= 32; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 576, 64, 64);
                backgroundTiles.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 28; i <= 31; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 640, 64, 64);
                backgroundTiles.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 28; i <= 38; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 704, 64, 64);
                backgroundTiles.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 27; i <= 37; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 768, 64, 64);
                backgroundTiles.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            //ground tiles
            for (int i = 0; i <= 13; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 960, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 0; i <= 13; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 896, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 27; i <= 33; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 832, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 27; i <= 60; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 960, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 27; i <= 61; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 896, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 54; i <= 62; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 832, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 54; i <= 58; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 768, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 59; i < 63; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 768, 64, 64);
                ground.Add(new GameTile(tileTexture, tileDisplay, tileSource, tileColor));
            }
            for (int i = 54; i <= 57; i++) //start ng slope
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 704, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 58; i < 59; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 704, 64, 64);
                ground.Add(new GameTile(tileTexture, tileDisplay, tileSource, tileColor));
            }
            for (int i = 53; i <= 56; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 640, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 57; i < 58; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 640, 64, 64);
                ground.Add(new GameTile(tileTexture, tileDisplay, tileSource, tileColor));
            }
            for (int i = 52; i <= 55; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 576, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 56; i < 57; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 576, 64, 64);
                ground.Add(new GameTile(tileTexture, tileDisplay, tileSource, tileColor));
            }
            for (int i = 51; i <= 54; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 512, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 55; i < 56; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 512, 64, 64);
                ground.Add(new GameTile(tileTexture, tileDisplay, tileSource, tileColor));
            }
            for (int i = 50; i <= 53; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 448, 64, 64); //end ng slope
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 54; i < 55; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 448, 64, 64);
                ground.Add(new GameTile(tileTexture, tileDisplay, tileSource, tileColor));
            }
            for (int i = 67; i <= 71; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 768, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 68; i <= 69; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 832, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 68; i <= 75; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 896, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 68; i <= 74; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 960, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            // Grass Tiles
            for (int i = 0; i <= 13; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 832, 64, 64);
                ground.Add(new GameTile(tileTexture, tileDisplay, tileSource, tileColor));
            }

            for (int i = 17; i <= 26; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 960, 64, 64);
                ground.Add(new GameTile(tileTexture, tileDisplay, tileSource, tileColor));
            }

            for (int i = 21; i <= 27; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 768, 64, 64);
                ground.Add(new GameTile(tileTexture, tileDisplay, tileSource, tileColor));
            }
            for (int i = 17; i <= 24; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 640, 64, 64);
                ground.Add(new GameTile(tileTexture, tileDisplay, tileSource, tileColor));
            }
            for (int i = 26; i <= 34; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 448, 64, 64);
                ground.Add(new GameTile(tileTexture, tileDisplay, tileSource, tileColor));
            }
            for (int i = 32; i <= 39; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 640, 64, 64);
                ground.Add(new GameTile(tileTexture, tileDisplay, tileSource, tileColor));
            }
            for (int i = 34; i <= 53; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 832, 64, 64);
                ground.Add(new GameTile(tileTexture, tileDisplay, tileSource, tileColor));
            }
            for (int i = 50; i <= 54; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 448, 64, 64);
                ground.Add(new GameTile(tileTexture, tileDisplay, tileSource, tileColor));
            }
            for (int i = 67; i <= 71; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 704, 64, 64);
                ground.Add(new GameTile(tileTexture, tileDisplay, tileSource, tileColor));
            }
            for (int i = 70; i <= 75; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 832, 64, 64);
                ground.Add(new GameTile(tileTexture, tileDisplay, tileSource, tileColor));
            }
            for (int i = 43; i <= 46; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 512, 64, 64);
                ground.Add(new GameTile(tileTexture, tileDisplay, tileSource, tileColor));
            }

            //witch cottage
            for (int i = 77; i <= 83; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 960, 64, 64);
                ground.Add(new GameTile(tileTexture, tileDisplay, tileSource, tileColor));
            }
            for (int i = 84; i <= 88; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 960, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 84; i <= 88; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 896, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 85; i <= 88; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 832, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 86; i <= 88; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 768, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 85; i <= 88; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 704, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 85; i <= 88; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 640, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 84; i <= 88; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 576, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 82; i <= 88; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 512, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 79; i <= 88; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 448, 64, 64);
                ground.Add(new GameTile(tileTexture, tileDisplay, tileSource, tileColor));
            }

            //WITCH COTTAGE MISMO
            for (int i = 81; i <= 87; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 384, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 81; i <= 87; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 320, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 81; i <= 87; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 256, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 82; i <= 86; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 192, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }
            for (int i = 83; i <= 85; i++)
            {
                Rectangle tileDisplay = new Rectangle(i * 64, 128, 64, 64);
                ground.Add(new GameTile(secondTileTexture, tileDisplay, secondTileSource, tileColor));
            }

        }

        protected override void Update(GameTime gameTime)
        {
            currentMouse = Mouse.GetState();

            if (currentGameState == GameState.MainMenu)
            {
                foreach (var button in menuButtons)
                    button.Update(currentMouse, previousMouse);
                previousMouse = currentMouse;
                return;
            }

            KeyboardState state = Keyboard.GetState();

            if (state.IsKeyDown(Keys.Escape))
                Exit();

            float previousX = position.X;
            bool isMoving = false;

            // === Dying Logic ===
            if (!Elowena.IsDying())
            {
                // Movement input
                if (state.IsKeyDown(Keys.Left))
                {
                    position.X -= moveSpeed;
                    Elowena.FacingRight = false;
                    isMoving = true;
                }
                if (state.IsKeyDown(Keys.Right))
                {
                    position.X += moveSpeed;
                    Elowena.FacingRight = true;
                    isMoving = true;
                }
            }

            // Horizontal collision
            int hitboxOffsetX = 40;
            int hitboxOffsetY = 10;
            int hitboxWidth = Elowena.ElowenaDisplay.Width - 2 * hitboxOffsetX;
            int hitboxHeight = Elowena.ElowenaDisplay.Height - hitboxOffsetY;

            Rectangle playerBounds = new Rectangle(
                (int)position.X + hitboxOffsetX,
                (int)position.Y + hitboxOffsetY,
                hitboxWidth,
                hitboxHeight
            );

            foreach (GameTile tile in ground)
            {
                if (tile.TileTexture == tileTexture && playerBounds.Intersects(tile.TileDisplay))
                {
                    position.X = previousX;
                    break;
                }
            }

            // Gravity
            verticalVelocity += gravity;
            position.Y += verticalVelocity;

            // Vertical collision
            playerBounds = new Rectangle(
                (int)position.X + hitboxOffsetX,
                (int)position.Y + hitboxOffsetY,
                hitboxWidth,
                hitboxHeight
            );

            bool touchingGround = false;
            foreach (GameTile tile in ground)
            {
                if (tile.TileTexture == tileTexture && playerBounds.Intersects(tile.TileDisplay))
                {
                    Rectangle tileBounds = tile.TileDisplay;

                    if (verticalVelocity > 0 &&
                        playerBounds.Bottom >= tileBounds.Top &&
                        playerBounds.Bottom <= tileBounds.Top + verticalVelocity + 2 &&
                        playerBounds.Top < tileBounds.Top)
                    {
                        position.Y = tileBounds.Top - Elowena.ElowenaDisplay.Height;
                        verticalVelocity = 0;
                        touchingGround = true;
                        break;
                    }
                    else if (verticalVelocity < 0 &&
                             playerBounds.Top <= tileBounds.Bottom &&
                             playerBounds.Bottom > tileBounds.Bottom)
                    {
                        position.Y = tileBounds.Bottom;
                        verticalVelocity = 0;
                        break;
                    }
                }
            }

            isGrounded = touchingGround;

            // Jumping
            if (!Elowena.IsDying() && state.IsKeyDown(Keys.Up) && isGrounded)
            {
                verticalVelocity = -25f;
                isGrounded = false;
            }

            // Press D to die
            if (state.IsKeyDown(Keys.D))
            {
                Elowena.SetDying();
            }

            // Respawn logic
            if (position.Y > _graphics.PreferredBackBufferHeight + 100 ||
                position.X < -200 || position.X > 6000)
            {
                position = respawnPoint;
                verticalVelocity = 0;
            }

            // Update Elowena's position
            Elowena.SetPosition(position);

            // === Animation logic ===
            if (Elowena.IsDying() && !Elowena.DeathAnimationComplete)
            {
                Elowena.DeadAnimation(gameTime);
            }

            else if (!isGrounded)
            {
                Elowena.JumpAnimation(verticalVelocity);
            }
            else if (isMoving)
            {
                Elowena.RunAnimation(gameTime);
            }
            else
            {
                Elowena.ElowenaSource = new Rectangle(0, 0, Elowena.ElowenaSource.Width, Elowena.ElowenaSource.Height);
            }

            // === CAMERA ===
            cameraPosition = position;

            int worldWidth = 5696;
            int worldHeight = 1024;
            int screenWidth = _graphics.PreferredBackBufferWidth;
            int screenHeight = _graphics.PreferredBackBufferHeight;

            cameraPosition.X = MathHelper.Clamp(cameraPosition.X, screenWidth / 2, worldWidth - screenWidth / 2);
            cameraPosition.Y = MathHelper.Clamp(cameraPosition.Y, screenHeight / 2, worldHeight - screenHeight / 2);

            cameraTransform = Matrix.CreateTranslation(new Vector3(
                -cameraPosition.X + screenWidth / 2,
                -cameraPosition.Y + screenHeight / 2,
                0
            ));

            // === ATTACK ===
            if (!Elowena.IsDying() && state.IsKeyDown(Keys.Space) && !isAttacking)
            {
                isAttacking = true;
                attackTimer = attackDuration;

                int attackWidth = 60;
                int attackHeight = 80;
                int offsetX = Elowena.FacingRight ? Elowena.ElowenaDisplay.Width : -attackWidth;


                attackBox = new Rectangle(
                    (int)position.X + offsetX,
                    (int)position.Y + 20,
                    attackWidth,
                    attackHeight
                );

                foreach (var enemy in enemies)
                {
                    if (enemy.Intersects(attackBox))
                    {
                        enemy.TakeDamage();
                    }
                }
            }

            if (isAttacking)
            {
                attackTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (attackTimer <= 0)
                {
                    isAttacking = false;
                }
            }

            //// === ENEMIES FOLLOW ===
            //foreach (var enemy in enemies)
            //{
            //    enemy.Draw(_spriteBatch, debugRectangle); // Add the second argument
            //}
            foreach (var enemy in enemies)
            {
                enemy.Update(gameTime, position, ground, tileTexture);
            }

            // Rebuild player bounds
            playerBounds = new Rectangle(
                (int)position.X + hitboxOffsetX,
                (int)position.Y + hitboxOffsetY,
                hitboxWidth,
                hitboxHeight
            );

            // Check if any enemy is attacking
            foreach (var enemy in enemies)
            {
                if (enemy.CanAttack(playerBounds) && !Elowena.IsDying())
                {
                    Elowena.SetDying();  // Elowena dies
                    break;
                }
            }

            previousMouse = currentMouse;
            base.Update(gameTime);
        }





        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            if (currentGameState == GameState.MainMenu)
            {
                _spriteBatch.Begin();
                foreach (var button in menuButtons)
                    button.Draw(_spriteBatch);
                _spriteBatch.End();
                return;
            }


            int screenWidth = _graphics.PreferredBackBufferWidth;    // 1280
            int screenHeight = _graphics.PreferredBackBufferHeight;  // 1024

            int worldWidth = 5696;
            int bgWidth = backgroundImage.Width;    // 2048
            int bgHeight = backgroundImage.Height;  // 548

            // Scale the background vertically only to fit the screen
            float scale = (float)screenHeight / bgHeight;
            int scaledBgWidth = (int)(bgWidth * scale);

            // Compute scroll ratio of camera across the world
            float scrollRatio = cameraPosition.X / (worldWidth - screenWidth);

            // Compute X offset to draw background so it pans with the camera
            int maxScroll = scaledBgWidth - screenWidth;
            int bgX = (int)(-scrollRatio * maxScroll);

            // Background destination rectangle
            Rectangle bgDest = new Rectangle(bgX, 0, scaledBgWidth, screenHeight);

            _spriteBatch.Begin();
            _spriteBatch.Draw(backgroundImage, bgDest, Color.White);
            _spriteBatch.End();



            _spriteBatch.Begin(transformMatrix: cameraTransform, samplerState: SamplerState.PointClamp);

            // Debug boxes
            _spriteBatch.Draw(debugRectangle, Elowena.ElowenaDisplay, Color.Red * 0.5f);
            _spriteBatch.Draw(debugRectangle, playerBounds, Color.Red * 0.4f);

            // 1. ✅ Draw background tiles FIRST
            foreach (GameTile tile in backgroundTiles)
            {
                _spriteBatch.Draw(tile.TileTexture, tile.TileDisplay, tile.TileSource, tile.TileColor);
            }

            // 2. ✅ THEN draw Elowena
            SpriteEffects flip = Elowena.FacingRight ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            _spriteBatch.Draw(
                Elowena.ElowenaTexture,
                Elowena.ElowenaDisplay,
                Elowena.ElowenaSource,
                Elowena.ElowenaColor,
                0f,
                Vector2.Zero,
                flip,
                0f
            );

            // 3. Attack box (optional)
            if (isAttacking)
            {
                _spriteBatch.Draw(debugRectangle, attackBox, Color.Yellow * 0.5f);
            }

            // 4. ✅ Then enemies
            foreach (var enemy in enemies)
            {
                enemy.Draw(_spriteBatch, debugRectangle); // Add the second argument
            }

            // 5. ✅ Then ground tiles
            foreach (GameTile tile in ground)
            {
                _spriteBatch.Draw(tile.TileTexture, tile.TileDisplay, tile.TileSource, tile.TileColor);
            }

            // 6. Any other decorative or random tiles
            foreach (GameTile tile in random)
            {
                _spriteBatch.Draw(tile.TileTexture, tile.TileDisplay, tile.TileSource, tile.TileColor);
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
