using System.Windows.Forms;

public class Player : GameObject
{
    public int Score { get; set; }
    public int Health { get; set; } = 100;
    public Direction CurrentDirection { get; private set; }

    // Tracks which keys are pressed
    private readonly bool[] keyStates = new bool[4]; // Up, Down, Left, Right

    public Player(PictureBox sprite)
    {
        Sprite = sprite;
    }

    public void SetMovement(Direction dir, bool isPressed)
    {
        keyStates[(int)dir] = isPressed;
        UpdateMovement();
    }

    private void UpdateMovement()
    {
        const int speed = 5;
        int moveX = 0, moveY = 0;

        if (keyStates[(int)Direction.Up]) { moveY -= speed; CurrentDirection = Direction.Up; }
        if (keyStates[(int)Direction.Down]) { moveY += speed; CurrentDirection = Direction.Down; }
        if (keyStates[(int)Direction.Left]) { moveX -= speed; CurrentDirection = Direction.Left; }
        if (keyStates[(int)Direction.Right]) { moveX += speed; CurrentDirection = Direction.Right; }

        Sprite.Left += moveX;
        Sprite.Top += moveY;
    }

    public Bullet Fire() => new Bullet(
        Sprite.Left + Sprite.Width / 2 - 4,
        Sprite.Top + Sprite.Height / 2 - 4,
        CurrentDirection
    );
}