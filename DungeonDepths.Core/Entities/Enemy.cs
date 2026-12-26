namespace DungeonDepths.Core.Entities;

public class Enemy
{
    private const int AttackDamage = 10;
    private static readonly TimeSpan AttackCooldown = TimeSpan.FromMilliseconds(1000);
    private TimeSpan _lastAttackTime = TimeSpan.FromMilliseconds(-1000);
    public int X { get; private set; }
    public int Y { get; private set; }
    public int Health { get; private set; }
    public int MaxHealth { get; }
    
    public event Action<Enemy>? Died;
    public event Action<Enemy>? Damaged;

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
        
        

        int actualDamage = Math.Min(Health, damage);
        Health -= actualDamage;
        Damaged?.Invoke(this);
        
        Console.WriteLine($"Получил {actualDamage} урона");

        if (Health == 0)
        {
            Died?.Invoke(this);
        }
    }

    public void Attack(Player player, TimeSpan totalGameTime)
    {
        TimeSpan currentTime = totalGameTime;
        if (currentTime - _lastAttackTime < AttackCooldown)
        {
            return;
        }

        int distance = Math.Abs(X - player.X) + Math.Abs(Y - player.Y);
        
        if (distance == 1)
        {
            player.TakeDamage(AttackDamage);
            _lastAttackTime = currentTime;
        }
        
    }
}