using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace pong;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private SpriteFont font;
    private Texture2D pixel;
    private Random random = new Random();
    private int leftY = 450;
    private int leftX = 100;
    private int rightY = 450;
    private int rightX = 880;
    private bool gameStarted = false;
    private bool gameOver = false;
    private int defaultSpeed = 4;
    private int P1score = 0;
    private int P2score = 0;
    private int[] onWall = { 0, 990 }; //0 upp, 990 ner

    List<Boll> bollar; //deklarerar en lista som heter bollar med objekt som heter boll

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        _graphics.PreferredBackBufferWidth = 1000;
        _graphics.PreferredBackBufferHeight = 1000;
        _graphics.ApplyChanges();

        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        //skapar en pixel som man kan använda för att rita rektanglar
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        pixel = new Texture2D(GraphicsDevice, 1, 1);
        font = Content.Load<SpriteFont>("Arial");
        pixel.SetData(new[] { Color.White });

        bollar = new List<Boll>();
        //X, Y, Speed, DirectionX, DirectionY
        bollar.Add(new Boll(random.Next(500, 600), random.Next(400, 600), defaultSpeed, 1, 1));
        bollar.Add(new Boll(random.Next(500, 600), random.Next(400, 600), defaultSpeed, 1, 1));
        bollar.Add(new Boll(random.Next(500, 600), random.Next(400, 600), defaultSpeed, 1, 1));

        // TODO: use this.Content to load your game content here
    }

    protected override void Update(GameTime gameTime)
    {
        if (!gameStarted && Keyboard.GetState().IsKeyDown(Keys.Space))
        {
            gameStarted = true;
        }

    if (gameStarted)
    {

        //vänster upp
        if (Keyboard.GetState().IsKeyDown(Keys.W))
        {
            leftY -= 10;
        }
        //vänster ner
        if (Keyboard.GetState().IsKeyDown(Keys.S))
        {
            leftY += 10;
        }
        //höger upp
        if (Keyboard.GetState().IsKeyDown(Keys.Up))
        {
            rightY -= 10;
        }
        //höger ner
        if (Keyboard.GetState().IsKeyDown(Keys.Down))
        {
            rightY += 10;
        }
        

        if (gameOver && Keyboard.GetState().IsKeyDown(Keys.R))
        {
            //randomizar Y riktning för bollarna vid återställning
            int randomDirY = random.Next(0, 2) == 0 ? -1 : 1;

            //återställer bollarnas position, hastighet och riktning. Ger även random värde på position och riktning (bara X riktning)
            foreach (var boll in bollar)
            {
                boll.Speed = defaultSpeed;
                boll.X = random.Next(500, 600);
                boll.Y = random.Next(400, 600);
                boll.DirectionX = random.Next(0, 2) == 0 ? -1 : 1;
                boll.DirectionY = randomDirY;
            }

            gameOver = false;
            leftY = 450;
            rightY = 450;
        }

            leftY = Math.Clamp(leftY, 0, _graphics.PreferredBackBufferHeight - 125);
            rightY = Math.Clamp(rightY, 0, _graphics.PreferredBackBufferHeight - 125);

        if (!gameOver)
        {
            //allt gäller för varenda boll objekt i listan "bollar"
            foreach (var boll in bollar)
            {
                boll.UpdatePosition();

                // studs mot väggar
                if (boll.Y <= onWall[0] || boll.Y >= onWall[1])
                {
                    boll.DirectionY *= -1;
                }

                if (boll.X < 0)
                {
                    boll.Speed = 0;
                    gameOver = true;
                    P2score += 1;
                }
                else if (boll.X >= 990)
                {
                    boll.Speed = 0;
                    gameOver = true;
                    P1score += 1;
                }

                // studs mot paddlar (vänster)
                if (boll.X <= leftX + 20 && boll.X > leftX && boll.Y >= leftY - 10 && boll.Y <= leftY + 125)
                    boll.DirectionX = 1;

                // studs mot paddlar (höger)
                if (boll.X >= rightX - 10 && boll.X < rightX && boll.Y >= rightY - 10 && boll.Y <= rightY + 125)
                    boll.DirectionX = -1;
            }
        }    
    }

        // TODO: Add your update logic here

            base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin();

        if (!gameStarted)
        {
            _spriteBatch.DrawString(font, "Pong - Press space to start", new Vector2(200,300), Color.White);
        }

        else
        {
        //vänster
        _spriteBatch.Draw(pixel, new Rectangle(leftX, leftY, 20, 125), Color.White);

        //höger
        _spriteBatch.Draw(pixel, new Rectangle(rightX, rightY, 20, 125), Color.White);
        
        //boll, ritar en enskild boll för alla boll objekt i bollar listan
        foreach (var boll in bollar)
        {
            _spriteBatch.Draw(pixel, new Rectangle(boll.X, boll.Y, 10, 10), Color.White);
        }
        
        //poäng
        _spriteBatch.DrawString(font, "P1: " + P1score, new Vector2(50, 75), Color.White);

        _spriteBatch.DrawString(font, "P2: " + P2score, new Vector2(825, 75), Color.White);

        //Game Over text om gameOver == true
        if (gameOver)
        {
            _spriteBatch.DrawString(font, "Game Over! Press R to restart", new Vector2(150, 300), Color.White);
        }
        }

        _spriteBatch.End();

        // TODO: Add your drawing code here

        base.Draw(gameTime);
    }
}