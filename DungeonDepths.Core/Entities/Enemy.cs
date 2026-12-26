namespace DungeonDepths.Core.Entities;

public class Enemy
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public int Health { get; private set; }
    public int MaxHealth { get; }
    
    public event Action<Enemy>? Died;

    public Enemy(int x, int y)
    {
        X = x;
        Y = y;
        Health = 30;
        MaxHealth = 30;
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
        
        Console.WriteLine($"Получил {damage} урона");

        int actualDamage = Math.Min(Health, damage);
        Health -= actualDamage;

        if (Health == 0)
        {
            Died?.Invoke(this);
        }
    }
}