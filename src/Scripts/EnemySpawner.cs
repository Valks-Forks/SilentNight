using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GameDevLibrary.Extensions;
using GameDevLibrary.Models;

public partial class EnemySpawner : InstancedNode<EnemySpawner>
{
	[Export] private EnemySpawn[] _enemies = Array.Empty<EnemySpawn>();
	[Export] private EnemySpawn _bossSpawn;
	[Export] private float _timeBetweenWaves = 5f;
	[Export] private float _timeBetweenSpawns = 1f; // wait between each enemy spawn
	private int _currentWaveIndex = 0;
	
	[Export] public Curve MinAmountPath;
	[Export] public Curve MaxAmountPath;

	[Export] private Node2D[] _spawnedEnemies = Array.Empty<Node2D>();
	
	private bool AllEnemiesDefeated => _spawnedEnemies.All(e => !IsInstanceValid(e));
	
	public int CurrentWaveIndex => _currentWaveIndex;
	public int EnemiesAlive => _spawnedEnemies.Count(e => IsInstanceValid(e));
	public int TotalEnemiesSpawned => _spawnedEnemies.Length;
	
	private bool _isSpawningWave = false;
	
	private int _timeBeforeNextWaveCounter = 0;
	private int _timeBeforeNextWaveThreshold = 5;

	private bool _levelUp = false;
	
	private bool _victoryMessageShown = false;
	
	public override void _Process(double delta)
	{
		if ((_currentWaveIndex == 0 || AllEnemiesDefeated) && !_isSpawningWave)
		{
			if (_currentWaveIndex == 15)
			{
				if (!_victoryMessageShown)
				{
					GameplayManager.Instance.Victory();
					_victoryMessageShown = true;
				}
				
				return;
			}
			
			_currentWaveIndex++;

			if (_currentWaveIndex > 1)
			{
				GameplayManager.Instance.WaveCleared(GameplayManager.Instance.GetRandomTowerType());
			}
			
			_= SpawnWave();
		}

		base._Process(delta);
	}
	
	private async Task SpawnWave()
	{
		_isSpawningWave = true;
		
		var spawnPosition = GlobalPosition;
		
		if (_currentWaveIndex == 15)
		{
			_spawnedEnemies = new Node2D[1];
			
			var enemyInstance = _bossSpawn.EnemyScene.Instantiate<Node2D>();
			enemyInstance.GlobalPosition = spawnPosition;
			
			GetParent().AddChild(enemyInstance);
			
			_spawnedEnemies[0] = enemyInstance;
		}
		else
		{
			var possibleEnemies = _enemies.Where(e => e.WaveCount <= _currentWaveIndex).ToList();

			var enemiesToSpawn = GetAmountOfEnemiesToSpawn(_currentWaveIndex);
			_spawnedEnemies = new Node2D[enemiesToSpawn];

			for (int i = 0; i < enemiesToSpawn; i++)
			{
				await Task.Delay(TimeSpan.FromSeconds(_timeBetweenSpawns));

				if (possibleEnemies.Count == 0)
					continue;

				var enemySpawn = possibleEnemies.Random();
				var enemyInstance = enemySpawn.EnemyScene.Instantiate<Node2D>();

				enemyInstance.GlobalPosition = spawnPosition;

				GetParent().AddChild(enemyInstance);

				var index = i; // capture loop index
				_spawnedEnemies[index] = enemyInstance;
			}
		}

		_isSpawningWave = false;
	}
	
	public int GetAmountOfEnemiesToSpawn(int waveProgression)
	{
		var minAmount = (int)MinAmountPath.Sample(waveProgression);
		var maxAmount = (int)MaxAmountPath.Sample(waveProgression);
		return GD.RandRange(minAmount, maxAmount);
	}
}
