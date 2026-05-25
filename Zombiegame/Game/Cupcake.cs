using System.Windows.Forms;

public class Cupcake : GameObject, ICollectible
{
    public Cupcake(PictureBox sprite)
    {
        Sprite = sprite;
    }

    public void Collect()
    {
        Sprite.Visible = false;
    }
}
