
using System.Drawing;

public class Enemy : GameObject
{
    public Enemy(int x, int y)
        : base(x, y, 40, 40)
    {
    }

    public override void Draw(Graphics g)
    {
        g.FillRectangle(Brushes.Red, X, Y, Width, Height);
    }
}
