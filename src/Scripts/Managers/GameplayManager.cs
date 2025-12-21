using Godot;
using System;
using System.Collections.Generic;
using Environment = Godot.Environment;

public partial class GameplayManager : InstancedNode<GameplayManager>
{
	private Node2D _workshop;
	
	public int Currency = 25;
	
	public bool PlacingTurret = false;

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
		if (TowerLevels.ContainsKey(typeToLevelUp))
		{
			TowerLevels[typeToLevelUp]++;
		}
		else
		{
			TowerLevels[typeToLevelUp] = 1;
		}
		
		Hud.Instance.ShowMessage($"[b]Wave Cleared![/b]{System.Environment.NewLine}{TowerTypeToName[typeToLevelUp]} leveled up to level {TowerLevels[typeToLevelUp]}!");
	}
}
