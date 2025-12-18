using Godot;
using System;

public partial class PlayerShooter : Node2D
{
	[Export] private PackedScene _bulletScene;

	private Vector2 _direction = Vector2.Right;
	
	public override void _PhysicsProcess(double delta)
	{
		if (Input.IsActionJustPressed("shoot"))
		{
			Shoot();
		}
		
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
