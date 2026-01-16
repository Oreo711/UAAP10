using System;
using UnityEngine;


[Serializable]
public class EnemyConfig
{
    [Header("Base Stats")]
    private int _health = 100;
    private int   _damage = 20;
    private float _speed  = 3f;

    public int Health => _health;
    public int Damage => _damage;
    public float Speed  => _speed;
}
