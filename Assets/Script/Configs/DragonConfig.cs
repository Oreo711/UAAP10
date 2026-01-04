using UnityEngine;


[System.Serializable]
public class DragonConfig : EnemyConfig
{
    [Header("Dragon Specific")]
    public float fireRange = 10f;
    public int fireDamage = 50;
}
