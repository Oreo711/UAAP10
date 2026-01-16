using UnityEngine;


public class Enemy : MonoBehaviour
{
    [SerializeField] protected EnemyConfig config;

    public int   Health { get; protected set; }
    public int   Damage { get; protected set; }
    public float Speed  { get; protected set; }

    public virtual void Initialize(EnemyConfig config)
    {
        this.config = config;
        Health      = config.Health;
        Damage      = config.Damage;
        Speed       = config.Speed;
    }
}
