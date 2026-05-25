using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Zombiegame
{
    public partial class Form1 : Form
    {
        private Player player;
        private List<Enemy> enemies = new List<Enemy>();
        private List<Bullet> bullets = new List<Bullet>();
        private List<Cupcake> cupcakes = new List<Cupcake>();
        private List<Wall> walls = new List<Wall>();
        private Timer gameTimer = new Timer();

        public Form1()
        {
            InitializeComponent();
            this.KeyPreview = true; 
            InitGame();
            this.DoubleBuffered = true; 
        }

        private void InitGame()
        {
            player = new Player(pictureBox9);

            foreach (Control c in this.Controls)
            {
                if (c is PictureBox pb && pb.Tag != null)
                {
                    if (pb.Tag.ToString() == "enemy")
                    {
                    
                        enemies.Add(new Enemy(pb, Enemy.MovementType.Random));
                    }
                    else if (pb.Tag.ToString() == "cupcake")
                    {
                        cupcakes.Add(new Cupcake(pb));
                    }
                    else if (pb.Tag.ToString() == "wall")
                    {
                        walls.Add(new Wall(pb));
                    }
                }
            }

            gameTimer.Interval = 20;
            gameTimer.Tick += GameLoop;
            gameTimer.Start();
            this.KeyDown += Form1_KeyDown;
            this.KeyUp += Form1_KeyUp; 
        }

        private void GameLoop(object sender, EventArgs e)
        {
          
            foreach (Enemy enemy in enemies)
            {
                enemy.AutoMove(walls); 
            }

            // 2. Move bullets & check collisions
            foreach (Bullet bullet in bullets.ToArray()) // ToArray avoids modification issues
            {
                bullet.AutoMove();

                // Remove bullets that go off-screen
                if (bullet.X < 0 || bullet.X > ClientSize.Width || bullet.Y < 0 || bullet.Y > ClientSize.Height)
                {
                    Controls.Remove(bullet.Sprite);
                    bullets.Remove(bullet);
                    continue;
                }

                // Check bullet-enemy collisions
                foreach (Enemy enemy in enemies.ToArray())
                {
                    if (bullet.GetBounds().IntersectsWith(enemy.GetBounds()))
                    {
                        Controls.Remove(bullet.Sprite);
                        bullets.Remove(bullet);
                        Controls.Remove(enemy.Sprite);
                        enemies.Remove(enemy);
                        player.Score += 50;
                        break;
                    }
                }
            }

            // 3. Check cupcake collection
            foreach (Cupcake cupcake in cupcakes)
            {
                if (cupcake.Sprite.Visible && player.GetBounds().IntersectsWith(cupcake.GetBounds()))
                {
                    cupcake.Collect();
                    player.Score += 10;
                }
            }

            // 4. Check wall collisions
            foreach (Wall wall in walls)
            {
                if (player.GetBounds().IntersectsWith(wall.GetBounds()))
                    BounceBack();
            }

            // 5. Check enemy-player collisions (reduce health)
            foreach (Enemy enemy in enemies)
            {
                if (player.GetBounds().IntersectsWith(enemy.GetBounds()))
                    player.Health -= 1;
            }

            UpdateUI(); // Update score & health display
        }

        private void UpdateUI()
        {
            maskedTextBox1.Text = $"Score: {player.Score}";
            maskedTextBox2.Text = $"Health: {player.Health}";

            if (player.Health <= 0)
            {
                gameTimer.Stop();
                MessageBox.Show("Game Over!");
            }
        }

        private void BounceBack()
        {
            const int bounceDistance = 10;
            switch (player.CurrentDirection)
            {
                case Direction.Up: player.Sprite.Top += bounceDistance; break;
                case Direction.Down: player.Sprite.Top -= bounceDistance; break;
                case Direction.Left: player.Sprite.Left += bounceDistance; break;
                case Direction.Right: player.Sprite.Left -= bounceDistance; break;
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.W:
                    player.SetMovement(Direction.Up, true);
                    break;
                case Keys.S:
                    player.SetMovement(Direction.Down, true);
                    break;
                case Keys.A:
                    player.SetMovement(Direction.Left, true);
                    break;
                case Keys.D:
                    player.SetMovement(Direction.Right, true);
                    break;
                case Keys.Space:
                    Bullet bullet = player.Fire();
                    bullets.Add(bullet);
                    Controls.Add(bullet.Sprite);
                    bullet.Sprite.BringToFront();
                    break;
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.W:
                    player.SetMovement(Direction.Up, false);
                    break;
                case Keys.S:
                    player.SetMovement(Direction.Down, false);
                    break;
                case Keys.A:
                    player.SetMovement(Direction.Left, false);
                    break;
                case Keys.D:
                    player.SetMovement(Direction.Right, false);
                    break;
            }
        }

        private void pictureBox93_Click(object sender, EventArgs e)
        {
            // Your existing click handler
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}