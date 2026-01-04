
public class Ork : Enemy
{
    public int   RageDamageBonus { get; private set; }
    public float Stamina         { get; private set; }

    public override void Initialize(EnemyConfig config)
    {
        base.Initialize(config);
        OrkConfig orkConfig = config as OrkConfig;

        if (orkConfig != null)
        {
            RageDamageBonus = orkConfig.rageDamageBonus;
            Stamina         = orkConfig.stamina;
        }
    }
}
