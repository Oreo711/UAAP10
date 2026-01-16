using System;
using UnityEngine;


[Serializable]
public class DragonConfig : EnemyConfig
{
    [Header("Dragon Specific")]
    private float _fireRange = 10f;
    private int _fireDamage = 50;

    public float FireRange  => _fireRange;
    public int   FireDamage => _fireDamage;
}
