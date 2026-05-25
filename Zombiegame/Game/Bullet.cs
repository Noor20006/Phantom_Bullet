using System.Windows.Forms;
using System.Drawing;

public class Bullet : GameObject, IMovable
{
    private Direction direction;
    private int speed = 10;

    public Bullet(int x, int y, Direction dir)
    {
        Sprite = new PictureBox();
        Sprite.BackColor = Color.Yellow;
        Sprite.Size = new Size(8, 8);
        Sprite.Left = x;
        Sprite.Top = y;
        direction = dir;
    }

    public void Move(Direction direction)
    {
        switch (direction)
        {
            case Direction.Up:
                Sprite.Top -= speed;
                break;
            case Direction.Down:
                Sprite.Top += speed;
                break;
            case Direction.Left:
                Sprite.Left -= speed;
                break;
            case Direction.Right:
                Sprite.Left += speed;
                break;
        }
    }

    public void AutoMove()
    {
        Move(direction);
    }
}
