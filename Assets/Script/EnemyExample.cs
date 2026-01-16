using UnityEngine;
using System.Collections.Generic;

public class EnemyExample : MonoBehaviour
{
	[SerializeField] private EnemySpawner       _spawner;
	[SerializeField] private List<OrkConfig>    _orkConfigs    = new List<OrkConfig>();
	[SerializeField] private List<ElfConfig>    _elfConfigs    = new List<ElfConfig>();
	[SerializeField] private List<DragonConfig> _dragonConfigs = new List<DragonConfig>();

	private readonly List<EnemyConfig> _enemyConfigs = new List<EnemyConfig>();

	private void Awake ()
	{
		foreach (OrkConfig orkConfig in _orkConfigs)
		{
			_enemyConfigs.Add(orkConfig);
		}

		foreach (ElfConfig elfConfig in _elfConfigs)
		{
			_enemyConfigs.Add(elfConfig);
		}

		foreach (DragonConfig dragonConfig in _dragonConfigs)
		{
			_enemyConfigs.Add(dragonConfig);
		}
	}

	private void Start()
	{
		for (int i = 0; i < _enemyConfigs.Count; i++)
		{
			_spawner.Spawn(_enemyConfigs[i], new Vector3(i, 0, 0));
		}
	}
}
