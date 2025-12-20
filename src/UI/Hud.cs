using Godot;
using System;

public partial class Hud : Control
{
	[Export] private Workshop _workshop;
	[Export] private TextureProgressBar _hpBar;
	[Export] private Label _waveLabel;
	[Export] private Label _currencyLabel;

	public override void _Ready()
	{
		base._Ready();
		
		_workshop.OnHpChanged += OnWorkshopHpChanged;
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		
		_waveLabel.Text = $"Wave: {EnemySpawner.Instance.CurrentWaveIndex} - {EnemySpawner.Instance.EnemiesAlive} / {EnemySpawner.Instance.TotalEnemiesSpawned} Enemies Left";
		_currencyLabel.Text = GameplayManager.Instance.Currency.ToString();
	}

	private void OnWorkshopHpChanged(int arg1, int arg2)
	{
		_hpBar.Value = arg1;
		_hpBar.MaxValue = arg2;
	}
}
