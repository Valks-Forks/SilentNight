using Godot;
using System;

public partial class Tower : Node2D
{
	[Export] private PackedScene _projectileScene;
	[Export] private float _shootInterval = 1.0f;
	[Export] private TowerArea _detectionArea;
	private double _timeSinceLastShot = 0.0;

	public override void _Process(double delta)
	{
		_timeSinceLastShot += delta;

		if (_timeSinceLastShot >= _shootInterval && _detectionArea.IsEnemyInRange)
		{
			ShootProjectile();
			_timeSinceLastShot = 0.0;
		}

		base._Process(delta);
	}

	private void ShootProjectile()
	{
		var projectileInstance = _projectileScene.Instantiate<Node2D>();
		projectileInstance.Position = this.Position;
		GetParent().AddChild(projectileInstance);
	}
}
