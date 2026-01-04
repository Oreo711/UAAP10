using UnityEngine;

[System.Serializable]
public class OrkConfig : EnemyConfig
{
    [Header("Ork Specific")]
    public int rageDamageBonus = 10;
    public float stamina = 50f;
}
