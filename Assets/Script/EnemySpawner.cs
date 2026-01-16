using System;
using UnityEngine;
using UnityEngine.Serialization;


public class EnemySpawner : MonoBehaviour
{
	[SerializeField] private Ork _orkPrefab;
	[SerializeField] private Elf _elfPrefab;
	[SerializeField] private Dragon _dragonPrefab;

	public Enemy Spawn (EnemyConfig config, Vector3 position)
	{
		switch (config)
		{
			case OrkConfig:
				Ork ork = Instantiate(_orkPrefab, position, Quaternion.identity);
				ork.Initialize(config);
				Debug.Log($"Spawner Ork. Health: {config.Health.ToString()}, Damage: {config.Damage.ToString()}, Speed: {config.Speed.ToString()}");
				return ork;
			case ElfConfig:
				Elf elf = Instantiate(_elfPrefab, position, Quaternion.identity);
				elf.Initialize(config);
				Debug.Log($"Spawner Elf. Health: {config.Health.ToString()}, Damage: {config.Damage.ToString()}, Speed: {config.Speed.ToString()}");
				return elf;
			case DragonConfig:
				Dragon dragon = Instantiate(_dragonPrefab, position, Quaternion.identity);
				dragon.Initialize(config);
				Debug.Log($"Spawner Elf. Health: {config.Health.ToString()}, Damage: {config.Damage.ToString()}, Speed: {config.Speed.ToString()}");
				return dragon;
			default:
				throw new ArgumentException("Invalid Config");
		}
	}
}
