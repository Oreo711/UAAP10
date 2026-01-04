using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Serialization;


public class EnemyExample : MonoBehaviour
{
	[SerializeField] private EnemySpawner       _spawner;
	[SerializeField] private List<OrkConfig>    _orkConfigs    = new List<OrkConfig>();
	[SerializeField] private List<ElfConfig>    _elfConfigs    = new List<ElfConfig>();
	[SerializeField] private List<DragonConfig> _dragonConfigs = new List<DragonConfig>();

	private void Start()
	{
		for (int i = 0; i < 3; i++)
		{
			OrkConfig config = _orkConfigs[Random.Range(0, _orkConfigs.Count)];
			Enemy enemy  = _spawner.SpawnOrk(config, new Vector3(i * 2, 0, 0));
			Debug.Log($"Spawned Ork: Health={enemy.Health}, Damage={enemy.Damage}, Speed={enemy.Speed}, Rage Bonus={((Ork)enemy).RageDamageBonus}, Stamina={((Ork)enemy).Stamina}");
		}

		for (int i = 0; i < 3; i++)
		{
			ElfConfig config = _elfConfigs[Random.Range(0, _elfConfigs.Count)];
			Enemy enemy  = _spawner.SpawnElf(config, new Vector3(i * 2,  0, 2));
			Debug.Log($"Spawned Elf: Health={enemy.Health}, Damage={enemy.Damage}, Speed={enemy.Speed}, Accuracy={((Elf)enemy).Accuracy}, Magic Power={((Elf)enemy).MagicPower}");
		}

		for (int i = 0; i < 3; i++)
		{
			DragonConfig config = _dragonConfigs[Random.Range(0, _dragonConfigs.Count)];
			Enemy enemy  = _spawner.SpawnDragon(config, new Vector3(i * 2, 0, 4));
			Debug.Log($"Spawned Dragon: Health={enemy.Health}, Damage={enemy.Damage}, Speed={enemy.Speed} Fire Damage={((Dragon)enemy).FireDamage}, Fire Range={((Dragon)enemy).FireRange}");
		}
	}
}
