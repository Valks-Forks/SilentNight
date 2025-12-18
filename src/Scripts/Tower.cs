using Godot;
using System;
using SilentNight.Scripts.MethodExtensions;

public partial class Tower : Node2D
{
	[Export] private float _executionInterval = 0.5f;
	[Export] private TowerArea _detectionArea;
	private double _timeSinceLastShot = 0.0;
	
	public enum TargetingMode
	{
		Nearest,
		AreaEffect
	}
	
	[Export] private TargetingMode _targetingMode = TargetingMode.Nearest;

	public override void _Process(double delta)
	{
		_timeSinceLastShot += delta;

		if (_timeSinceLastShot >= _executionInterval && _detectionArea.IsEnemyInRange)
		{
			Node2D target;
			
			var enemies = _detectionArea.EnemiesInRange;
			
			switch (_targetingMode)
			{
				case TargetingMode.Nearest:
					var nearestEnemy = enemies.GetNearest(this);
					
					if (nearestEnemy != null)
					{
						ExecuteAttack(nearestEnemy);
					}
					
					break;
				case TargetingMode.AreaEffect:
					foreach (var enemy in enemies)
					{
						ExecuteAttack(enemy);
					}
					break;
			}
			
			_timeSinceLastShot = 0.0;
		}

		base._Process(delta);
	}

	protected virtual void ExecuteAttack(Node2D target)
	{
		// This method can be overridden in derived classes for specialized attack behavior.
	}
}
