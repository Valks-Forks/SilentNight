using Godot;
using System;

public partial class TowerButton : TextureButton
{
	[Export] public PackedScene TowerScene;

	[Export] private int Cost = 25;
	[Export] private Label _CostLabel;
	[Export] private Label _LevelLabel;
	[Export] private GameplayManager.TowerType _TowerType;
	
	public override void _Ready()
	{
		base._Ready();
		
		_CostLabel.Text = Cost.ToString();
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		
		_LevelLabel.Text = $"lvl {GameplayManager.Instance.GetTowerLevel(_TowerType)}";
	}

	public override void _Pressed()
	{
		base._Pressed();
		
		if (GameplayManager.Instance.Currency < Cost)
			return;
		
		if (GameplayManager.Instance.PlacingTurret)
			return;
		
		var temptower = TowerScene.Instantiate<Node2D>();
		temptower.GlobalPosition = GetGlobalMousePosition();
		
		var tower = temptower as Tower;
		
		if (tower != null)
		{
			GameplayManager.Instance.PlacingTurret = true;
			GameplayManager.Instance.Currency -= Cost;
			tower.StartPlacing();
			GetTree().CurrentScene.AddChild(temptower);
		}
		
		
	}
}
