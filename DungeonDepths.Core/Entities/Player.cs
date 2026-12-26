using DungeonDepths.Core.World;

namespace DungeonDepths.Core.Entities;

public class Player
{
    private const int AttackDamage = 10;
    private static readonly TimeSpan AttackCooldown = TimeSpan.FromMilliseconds(500);
    public event Action? Died;
    public event Action<int>? Damaged;
    public event Action<Enemy>? Attacked; 
    public int X { get; private set; }
    public int Y { get; private set; }
    public int Health { get; private set; }
    public int MaxHealth { get; }
    public Direction FacingDirection { get; private set; }
    private TimeSpan _lastAttackTime = TimeSpan.FromMilliseconds(-500);

    public Player(int x, int y)
    {
        X = x;
        Y = y;
        Health = 100;
        MaxHealth = 100;
        FacingDirection = Direction.Down;
    }

    public void Move(Direction direction, TileMap tileMap)
    {
        int newX = X;
        int newY = Y;

        switch (direction)
        {
            case Direction.Up:
                newY = Y - 1;
                FacingDirection = Direction.Up;
                break;
            case Direction.Down:
                newY = Y + 1;
                FacingDirection = Direction.Down;
                break;
            case Direction.Left:
                newX = X - 1;
                FacingDirection = Direction.Left;
                break;
            case Direction.Right:
                newX = X + 1;
                FacingDirection = Direction.Right;
                break;
            default:
                return;
        }

        if (newX < 0 || newX >= tileMap.Width ||
            newY < 0 || newY >= tileMap.Height)
        {
            return;
        }

        if (!tileMap.IsWalkable(newX, newY))
            return;

        X = newX;
        Y = newY;
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(damage), "Урон не может быть отрицательным");
        }
        
        if (Health == 0)
        {
            return;
        }

        int actualDamage = Math.Min(Health, damage);
        Health -= actualDamage;
        Damaged?.Invoke(actualDamage);

        if (Health == 0)
        {
            Died?.Invoke();
        }
    }

    public void Heal(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Лечение не может быть отрицательным");
        }

        int newHealth = Health + amount;
        Health = newHealth > MaxHealth ? MaxHealth : newHealth;
    }

    public void Attack(IReadOnlyList<Enemy> enemies, TimeSpan totalGameTime)
    {

        TimeSpan currentTime = totalGameTime;
        if (currentTime - _lastAttackTime < AttackCooldown)
        {
            return;
        }
        
        int xAttack = X;
        int yAttack = Y;

        switch (FacingDirection)
        {
            case Direction.Up:
                yAttack = Y - 1;
                break;
            case Direction.Down:
                yAttack = Y + 1;
                break;
            case Direction.Left:
                xAttack = X - 1;
                break;
            case Direction.Right:
                xAttack = X + 1;
                break;
        }
        
        Enemy? target = enemies.FirstOrDefault(
            e => e.X == xAttack && e.Y == yAttack);

        
        if (target != null)
        {
            target.TakeDamage(AttackDamage);
            Attacked?.Invoke(target);
        }
        _lastAttackTime = currentTime;
    }
}