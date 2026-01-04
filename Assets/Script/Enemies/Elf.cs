public class Elf : Enemy
{
    public float Accuracy   { get; private set; }
    public int   MagicPower { get; private set; }

    public override void Initialize(EnemyConfig config)
    {
        base.Initialize(config);
        ElfConfig elfConfig = config as ElfConfig;

        if (elfConfig != null)
        {
            Accuracy   = elfConfig.accuracy;
            MagicPower = elfConfig.magicPower;
        }
    }
}
