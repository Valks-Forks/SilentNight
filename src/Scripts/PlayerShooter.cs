using Godot;
using System;

public partial class PlayerShooter : Node2D
{
	[Export] private PackedScene _bulletScene;

	[Export] private Curve _damageCurve;
	
	private Vector2 _direction = Vector2.Right;
	
	[Export] private float _shootCooldown = 0.75f;
	private float _timeSinceLastShot = 0f;

	[Export] private string _shootSoundName = "bell_weapon";
	
	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		
		if (GameplayManager.Instance.PlacingTurret)
			return;
		
		if (Input.IsActionPressed("shoot") && !IsMouseOverUI() && _timeSinceLastShot >= _shootCooldown)
		{
			Shoot();
			_timeSinceLastShot = 0f;
		}
		
		_timeSinceLastShot += (float)delta;
	}
	
	private bool IsMouseOverUI()
	{
		var guiGetHoveredControl = GetViewport().GuiGetHoveredControl();
		return (guiGetHoveredControl != null && (guiGetHoveredControl is TextureButton || guiGetHoveredControl is Button || guiGetHoveredControl is Label || guiGetHoveredControl is TextureRect));
	}

	public void Shoot()
	{
		if (_bulletScene == null)
			return;
		
		SoundManager.Instance.PlaySFX(_shootSoundName);

		var bulletInstance = _bulletScene.Instantiate<Projectile>();
		bulletInstance.GlobalPosition = GlobalPosition;
		bulletInstance.Rotation = Rotation;

		bulletInstance.SetDamage((int)_damageCurve.Sample(EnemySpawner.Instance.CurrentWaveIndex));
		
		var direction = _direction.Rotated(GlobalRotation - 17.5f);
		
		bulletInstance.SetDirection(direction);

		GetTree().Root.AddChild(bulletInstance);
	}
}
