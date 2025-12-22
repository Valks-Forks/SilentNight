using Godot;
using System;

public partial class Hud : InstancedControl<Hud>
{
	[Export] private Workshop _workshop;
	[Export] private TextureProgressBar _hpBar;
	[Export] private Label _waveLabel;
	[Export] private Label _currencyLabel;

	[Export] private RichTextLabel _messageLabel;
	
	[Export] private TextureProgressBar _ultimateCooldownBar;
	[Export] private Label _ultimateCooldownLabel;
	[Export] private Player _player;

	public override void _Ready()
	{
		base._Ready();
		
		_player.OnUltimateCooldownTriggered += (float cooldownTime) =>
		{
			_ultimateCooldownBar.MaxValue = cooldownTime;
		};
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		
		_hpBar.MaxValue = _workshop.GetMaxHp();
		_hpBar.Value = _workshop.GetHp();
		
		_waveLabel.Text = $"Wave: {EnemySpawner.Instance.CurrentWaveIndex} - {EnemySpawner.Instance.EnemiesAlive} / {EnemySpawner.Instance.TotalEnemiesSpawned} Enemies Left";
		_currencyLabel.Text = GameplayManager.Instance.Currency.ToString();
		
		if (_player.UltimateCooldownTimer > 0f)
		{
			_ultimateCooldownBar.Value = _player.UltimateCooldownTimer;
			_ultimateCooldownLabel.Text = $"{MathF.Ceiling(_player.UltimateCooldownTimer)}s";
			
			_ultimateCooldownLabel.Visible = true;
		}
		else
		{
			_ultimateCooldownLabel.Visible = false;
		}
	}
	
	public void ShowMessage(string message, float duration = 3.0f, bool persistent = false)
	{
		_messageLabel.Text = message;
		_messageLabel.Visible = true;

		if (persistent)
			return;
		
		_messageLabel.GetTree().CreateTimer(duration).Timeout += () =>
		{
			_messageLabel.Visible = false;
		};
	}
	
	public void HideMessage()
	{
		_messageLabel.Visible = false;
	}
}
