using System.Drawing;
using System.Windows.Forms;

public abstract class GameObject
{
    public PictureBox Sprite { get; protected set; }

    public int X => Sprite.Left;
    public int Y => Sprite.Top;
    public int Width => Sprite.Width;
    public int Height => Sprite.Height;

    public Rectangle GetBounds()
    {
        return new Rectangle(X, Y, Width, Height);
    }
}
