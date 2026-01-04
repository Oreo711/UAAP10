public class Dragon : Enemy
{
    public float FireRange  { get; private set; }
    public int   FireDamage { get; private set; }

    public override void Initialize(EnemyConfig config)
    {
        base.Initialize(config);
        DragonConfig dragonConfig = config as DragonConfig;

        if (dragonConfig != null)
        {
            FireRange  = dragonConfig.fireRange;
            FireDamage = dragonConfig.fireDamage;
        }
    }
}
