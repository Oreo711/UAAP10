using UnityEngine;
using UnityEngine.Serialization;


public class EnemySpawner : MonoBehaviour
{
	[SerializeField] private GameObject _orkPrefab;
	[SerializeField] private GameObject _elfPrefab;
	[SerializeField] private GameObject _dragonPrefab;

	public Enemy SpawnOrk(OrkConfig config, Vector3 position)
	{
		Ork ork = Instantiate(_orkPrefab, position, Quaternion.identity).GetComponent<Ork>();
		ork.Initialize(config);
		return ork;
	}

	public Enemy SpawnElf(ElfConfig config, Vector3 position)
	{
		Elf elf = Instantiate(_elfPrefab, position, Quaternion.identity).GetComponent<Elf>();
		elf.Initialize(config);
		return elf;
	}

	public Enemy SpawnDragon(DragonConfig config, Vector3 position)
	{
		Dragon dragon = Instantiate(_dragonPrefab, position, Quaternion.identity).GetComponent<Dragon>();
		dragon.Initialize(config);
		return dragon;
	}
}
