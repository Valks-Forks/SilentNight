using Godot;
using System;

public partial class Hud : InstancedControl<Hud>
{
	[Export] private Workshop _workshop;
	[Export] private TextureProgressBar _hpBar;
	[Export] private Label _waveLabel;
	[Export] private Label _currencyLabel;

	[Export] private RichTextLabel _messageLabel;

	public override void _Process(double delta)
	{
		base._Process(delta);
		
		_hpBar.MaxValue = _workshop.GetMaxHp();
		_hpBar.Value = _workshop.GetHp();
		
		_waveLabel.Text = $"Wave: {EnemySpawner.Instance.CurrentWaveIndex} - {EnemySpawner.Instance.EnemiesAlive} / {EnemySpawner.Instance.TotalEnemiesSpawned} Enemies Left";
		_currencyLabel.Text = GameplayManager.Instance.Currency.ToString();
	}
	
	public void ShowMessage(string message, float duration = 3.0f)
	{
		_messageLabel.Text = message;
		_messageLabel.Visible = true;
		
		_messageLabel.GetTree().CreateTimer(duration).Timeout += () =>
		{
			_messageLabel.Visible = false;
		};
	}
}
