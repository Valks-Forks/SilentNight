using Godot;
using System;

public partial class PlayerShooter : Node2D
{
	[Export] private PackedScene _bulletScene;

	private Vector2 _direction = Vector2.Right;
	
	[Export] private float _shootCooldown = 0.75f;
	private float _timeSinceLastShot = 0f;
	
	public override void _PhysicsProcess(double delta)
	{
		if (Input.IsActionPressed("shoot") && _timeSinceLastShot >= _shootCooldown)
		{
			Shoot();
			_timeSinceLastShot = 0f;
		}
		
		_timeSinceLastShot += (float)delta;
		
		base._PhysicsProcess(delta);
	}

	public void Shoot()
	{
		if (_bulletScene == null)
			return;

		var bulletInstance = _bulletScene.Instantiate<Projectile>();
		bulletInstance.GlobalPosition = GlobalPosition;
		bulletInstance.Rotation = Rotation;

		var direction = _direction.Rotated(GlobalRotation - 17.5f);
		
		bulletInstance.SetDirection(direction);

		GetTree().Root.AddChild(bulletInstance);
	}
}
