
using System.Collections.Generic;

public class GameManager
{
    public Player player;
    public List<Enemy> enemies;
    public List<Bullet> bullets;

    public int Score;

    public GameManager()
    {
        player = new Player(200, 350);

        enemies = new List<Enemy>();
        bullets = new List<Bullet>();

        Score = 0;
    }
}
