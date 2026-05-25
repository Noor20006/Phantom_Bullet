using System;
using System.Collections.Generic;
using System.Windows.Forms;

public class Enemy : GameObject
{
    public enum MovementType { Horizontal, Vertical, Diagonal, Random }

    private Direction currentDirection;
    private readonly int speed = 3;
    private readonly MovementType movementType;
    private readonly Random rnd = new Random();

    public Enemy(PictureBox sprite, MovementType type)
    {
        Sprite = sprite;
        movementType = type;
        InitializeDirection();
    }

    private void InitializeDirection()
    {
        switch (movementType)
        {
            case MovementType.Horizontal:
                currentDirection = rnd.Next(2) == 0 ? Direction.Left : Direction.Right;
                break;
            case MovementType.Vertical:
                currentDirection = rnd.Next(2) == 0 ? Direction.Up : Direction.Down;
                break;
            case MovementType.Diagonal:
                currentDirection = (Direction)rnd.Next(4, 8); // Uses diagonals (UpLeft, UpRight, etc.)
                break;
            case MovementType.Random:
                currentDirection = (Direction)rnd.Next(0, 8); // Any direction
                break;
        }
    }

    public void AutoMove(List<Wall> walls)
    {
        int oldX = Sprite.Left, oldY = Sprite.Top;

        // Movement logic
        switch (movementType)
        {
            case MovementType.Horizontal:
                MoveHorizontal();
                break;
            case MovementType.Vertical:
                MoveVertical();
                break;
            case MovementType.Diagonal:
            case MovementType.Random:
                MoveGeneric();
                break;
        }

        // Wall collision
        if (CollidesWithWall(walls))
        {
            Sprite.Left = oldX;
            Sprite.Top = oldY;
            InitializeDirection(); // Change direction on collision
        }
    }

    private void MoveHorizontal()
    {
        Sprite.Left += (currentDirection == Direction.Right) ? speed : -speed;
    }

    private void MoveVertical()
    {
        Sprite.Top += (currentDirection == Direction.Down) ? speed : -speed;
    }

    private void MoveGeneric()
    {
        // Remove the const declaration and calculate directly
        int diagonalSpeed = (int)(speed * 0.707); // Now a variable

        switch (currentDirection)
        {
            // Cardinal directions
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

            // Diagonal directions
            case Direction.UpLeft:
                Sprite.Top -= diagonalSpeed;
                Sprite.Left -= diagonalSpeed;
                break;
            case Direction.UpRight:
                Sprite.Top -= diagonalSpeed;
                Sprite.Left += diagonalSpeed;
                break;
            case Direction.DownLeft:
                Sprite.Top += diagonalSpeed;
                Sprite.Left -= diagonalSpeed;
                break;
            case Direction.DownRight:
                Sprite.Top += diagonalSpeed;
                Sprite.Left += diagonalSpeed;
                break;
        }
    }

    private bool CollidesWithWall(List<Wall> walls)
    {
        foreach (var wall in walls)
            if (this.GetBounds().IntersectsWith(wall.GetBounds()))
                return true;
        return false;
    }
}