using System.Drawing;

public class Player : GameObject
{
    public Player(int x, int y)
        : base(x, y, 50, 50)
    {
    }

    public override void Draw(Graphics g)
    {
        g.FillRectangle(Brushes.Blue, X, Y, Width, Height);
    }
}