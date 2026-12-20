
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GamingAndAnimationClass
{
    public partial class Form1 : Form
    {
        GameManager game;
        Timer timer;
        Random random = new Random();

        bool left, right;
        int enemyCounter = 0;
        bool gameOver = false;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Space Shooter";
            this.ClientSize = new Size(500, 500);
            this.BackColor = Color.Black;
            this.DoubleBuffered = true;
            this.KeyPreview = true;

            game = new GameManager();

            timer = new Timer();
            timer.Interval = 20;
            timer.Tick += GameLoop;
            timer.Start();

            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
                left = true;

            if (e.KeyCode == Keys.Right)
                right = true;

            if (e.KeyCode == Keys.Space && !gameOver)
            {
                game.bullets.Add(
                    new Bullet(
                        game.player.X + 22,
                        game.player.Y
                    )
                );
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
                left = false;

            if (e.KeyCode == Keys.Right)
                right = false;
        }

        private void GameLoop(object sender, EventArgs e)
        {
            if (gameOver)
                return;

            if (left)
                game.player.X -= 6;

            if (right)
                game.player.X += 6;

            if (game.player.X < 0)
                game.player.X = 0;

            if (game.player.X > 450)
                game.player.X = 450;

            foreach (Bullet b in game.bullets)
                b.Move();

            game.bullets.RemoveAll(b => b.Y < 0);

            enemyCounter++;

            if (enemyCounter >= 50)
            {
                game.enemies.Add(
                    new Enemy(random.Next(0, 460), 0)
                );

                enemyCounter = 0;
            }

            foreach (Enemy enemy in game.enemies)
                enemy.Y += 3;

            for (int i = game.bullets.Count - 1; i >= 0; i--)
            {
                for (int j = game.enemies.Count - 1; j >= 0; j--)
                {
                    Rectangle bulletRect = new Rectangle(
                        game.bullets[i].X,
                        game.bullets[i].Y,
                        game.bullets[i].Width,
                        game.bullets[i].Height
                    );

                    Rectangle enemyRect = new Rectangle(
                        game.enemies[j].X,
                        game.enemies[j].Y,
                        game.enemies[j].Width,
                        game.enemies[j].Height
                    );

                    if (bulletRect.IntersectsWith(enemyRect))
                    {
                        game.bullets.RemoveAt(i);
                        game.enemies.RemoveAt(j);
                        game.Score++;
                        break;
                    }
                }
            }

            Rectangle playerRect = new Rectangle(
                game.player.X,
                game.player.Y,
                game.player.Width,
                game.player.Height
            );

            foreach (Enemy enemy in game.enemies)
            {
                Rectangle enemyRect = new Rectangle(
                    enemy.X, enemy.Y,
                    enemy.Width, enemy.Height
                );

                if (playerRect.IntersectsWith(enemyRect))
                {
                    gameOver = true;
                    timer.Stop();
                    break;
                }
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            game.player.Draw(e.Graphics);

            foreach (Enemy enemy in game.enemies)
                enemy.Draw(e.Graphics);

            foreach (Bullet bullet in game.bullets)
                bullet.Draw(e.Graphics);

            e.Graphics.DrawString(
                "Score: " + game.Score,
                new Font("Arial", 16),
                Brushes.White,
                10, 10
            );

            if (gameOver)
            {
                e.Graphics.DrawString(
                    "GAME OVER",
                    new Font("Arial", 30, FontStyle.Bold),
                    Brushes.Red,
                    130, 220
                );
            }
        }
    }
}
