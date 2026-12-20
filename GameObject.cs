using System.Drawing;

public class GameObject
{
    public int X;
    public int Y;
    public int Width;
    public int Height;

    public GameObject(int x, int y, int width, int height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public virtual void Draw(Graphics g)
    {
        g.FillRectangle(Brushes.White, X, Y, Width, Height);
    }
}