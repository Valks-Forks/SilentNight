using Godot;
using System;
using System.Collections.Generic;
using Environment = Godot.Environment;

public partial class GameplayManager : InstancedNode<GameplayManager>
{
	private Node2D _workshop;
	
	public int Currency = 25;
	
	public bool PlacingTurret = false;

	private int _lvlUpAfterWaves = 4;
	
	private double _waitBeforeClearingMessages = 2;
	
	public enum TowerType
	{
		Candle,
		ChristmasLight,
		ChristmasTree
	}
	
	public Dictionary<TowerType, int> TowerLevels = new Dictionary<TowerType, int>()
	{
		{ TowerType.Candle, 1 },
		{ TowerType.ChristmasLight, 1 },
		{ TowerType.ChristmasTree, 1 }
	};

	public Dictionary<TowerType, string> TowerTypeToName = new Dictionary<TowerType, string>()
	{
		{ TowerType.Candle, "Candle Tower" },
		{ TowerType.ChristmasLight, "Christmas Light Tower" },
		{ TowerType.ChristmasTree, "Christmas Tree Tower" }
	};
	
	private bool _gameOver = false;
	private bool _victory = false;
	
	public void RestartGame()
	{
		Currency = 25;
		TowerLevels[TowerType.Candle] = 1;
		TowerLevels[TowerType.ChristmasLight] = 1;
		TowerLevels[TowerType.ChristmasTree] = 1;
		PlacingTurret = false;
		_gameOver = false;
		_victory = false;
		Hud.Instance.HideMessage();
	}
	
	public void GameOver()
	{
		_gameOver = true;
		_waitBeforeClearingMessages = 1.5;
		Hud.Instance.ShowMessage($"[b][font_size=64]Game Over![/font_size][/b]{System.Environment.NewLine}The workshop has been destroyed!{System.Environment.NewLine}Press any key to continue or <ESC> to quit to TitleScreen...", persistent: true);
	}

	public void Victory()
	{
		_waitBeforeClearingMessages = 1.5;
		_victory = true;
		Hud.Instance.ShowMessage($"[b][font_size=64]Victory![/font_size][/b]{System.Environment.NewLine}Christmas has been saved from the Krampus!{System.Environment.NewLine}Press any key to continue or <ESC> to quit to TitleScreen...", persistent: true);
	}
	
	public int GetTowerLevel(TowerType type)
	{
		if (TowerLevels.ContainsKey(type))
		{
			return TowerLevels[type];
		}
		return 1;
	}
	
	public Node2D Workshop
	{
		get => _workshop;	
		set => _workshop = value;
	}

	public override void _Notification(int what)
	{
		base._Notification(what);

		if (what == NotificationWMCloseRequest || what == NotificationWMGoBackRequest)
		{
			SettingsManager.Instance.SaveSettings();
		}
	}
	
	public TowerType GetRandomTowerType()
	{
		var values = Enum.GetValues(typeof(TowerType));
		var randomIndex = GD.Randi() % values.Length;
		return (TowerType)values.GetValue(randomIndex);
	}
	
	public void WaveCleared(TowerType typeToLevelUp)
	{
		if (EnemySpawner.Instance.CurrentWaveIndex > _lvlUpAfterWaves)
		{
			if (TowerLevels.ContainsKey(typeToLevelUp))
			{
				TowerLevels[typeToLevelUp]++;
			}
			else
			{
				TowerLevels[typeToLevelUp] = 1;
			}
			
			Hud.Instance.ShowMessage($"[b][font_size=64]Wave Cleared![/font_size][/b]{System.Environment.NewLine}{TowerTypeToName[typeToLevelUp]} leveled up to level {TowerLevels[typeToLevelUp]}!");

		}
		else if (EnemySpawner.Instance.CurrentWaveIndex == _lvlUpAfterWaves)
		{
			Hud.Instance.ShowMessage($"[b][font_size=64]Wave Cleared![/font_size][/b]{System.Environment.NewLine}Towers will begin leveling up after this wave!");
		}
		else
		{
			Hud.Instance.ShowMessage($"[b][font_size=64]Wave Cleared![/font_size][/b]{System.Environment.NewLine}{_lvlUpAfterWaves - EnemySpawner.Instance.CurrentWaveIndex} waves until you can start leveling up towers!");
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);

		if ((_gameOver || _victory))
		{
			if (_waitBeforeClearingMessages > 0)
			{
				_waitBeforeClearingMessages -= delta;
				return;
			}
			
			if (Input.IsKeyPressed(Key.Escape))
			{
				GetTree().ChangeSceneToFile("res://Scenes/titlescreen.tscn");
			}
			else if (Input.IsAnythingPressed())
			{
				RestartGame();
				GetTree().ChangeSceneToFile("res://Scenes/game.tscn");
			}
		}
	}
}
