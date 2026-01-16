using System;
using UnityEngine;

[Serializable]
public class OrkConfig : EnemyConfig
{
    [Header("Ork Specific")]
    private int _rageDamageBonus = 10;
    private float _stamina = 50f;

    public int   RageDamageBonus => _rageDamageBonus;
    public float Stamina         => _stamina;
}
