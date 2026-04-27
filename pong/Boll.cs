public class Boll
{
    public int X { get; set; }
    public int Y { get; set; }
    public int Speed { get; set; }
    public int DirectionX { get; set; }
    public int DirectionY { get; set; }

    public Boll(int startX, int startY, int speed, int directionX, int directionY)
    {
        X = startX;
        Y = startY;
        Speed = speed;
        DirectionX = directionX;
        DirectionY = directionY;
    }

    public void UpdatePosition()
    {
        X += Speed * DirectionX;
        Y += Speed * DirectionY;
    }
}