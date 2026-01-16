using UnityEngine;


[System.Serializable]
public class ElfConfig : EnemyConfig
{
	[Header("Elf Specific")]
	private float _accuracy = 0.95f;
	private int _magicPower = 30;

	public float Accuracy   => _accuracy;
	public int   MagicPower => _magicPower;
}
