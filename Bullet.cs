
using System.Drawing;

public class Bullet : GameObject
{
    public Bullet(int x, int y)
        : base(x, y, 5, 15)
    {
    }

    public override void Draw(Graphics g)
    {
        g.FillRectangle(Brushes.Yellow, X, Y, Width, Height);
    }

    public void Move()
    {
        Y -= 10;
    }
}
