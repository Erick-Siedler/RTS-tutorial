public interface IDamageable
{
    bool IsDestroyed { get; }
    void TakeDamage(int damage);
}
