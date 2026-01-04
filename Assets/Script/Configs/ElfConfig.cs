using UnityEngine;


[System.Serializable]
public class ElfConfig : EnemyConfig
{
	[Header("Elf Specific")]
	public float accuracy = 0.95f;
	public int magicPower = 30;
}
