using Godot;
using System;

public partial class Projectile : Node2D
{
	[Export] private Node2D _target;
	[Export] private float _speed = 16f;
	[Export] private int _damage = 1;
	
	private bool _hasTarget = false;
	
	private Enemy _enemyTarget;
	
	public void SetTarget(Node2D target)
	{
		_target = target;
		_hasTarget = true;
		if (target is Enemy enemy)
		{
			_enemyTarget = enemy;
		}
	}
	
	public override void _PhysicsProcess(double delta)
	{
		try
		{
			var direction = (_target.GlobalPosition - GlobalPosition).Normalized();
			Position += direction * _speed * (float)delta;

			// Optional: Check if the projectile has reached the target
			if (GlobalPosition.DistanceTo(_target.GlobalPosition) < 1.0f)
			{
				if (_enemyTarget != null)
				{
					_enemyTarget.TakeDamage(_damage); // Example damage value
				}

				// Handle impact logic here (e.g., apply damage)
				QueueFree();
			}

			base._PhysicsProcess(delta);
		}
		catch (Exception e)
		{
			GD.PrintErr(e);
		}
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		
		if (_hasTarget && !IsInstanceValid(_target))
		{
			// Target was lost
			QueueFree();
		}
	}
}
