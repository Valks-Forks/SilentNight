using Godot;
using System;
using SilentNight.Scripts.MethodExtensions;

public partial class Tower : RigidBody2D
{
	[Export] private float _executionInterval = 0.5f;
	[Export] private TowerArea _detectionArea;
	private double _timeSinceLastShot = 0.0;
	[Export] private int _health = 100;
	[Export] private int _maxHealth = 100;
	[Export] private TextureProgressBar _healthBar;
	
	public enum TargetingMode
	{
		Nearest,
		AreaEffect
	}
	
	[Export] private TargetingMode _targetingMode = TargetingMode.Nearest;

	private bool _isPlacing = false;
	
	public void StartPlacing()
	{
		_isPlacing = true;
		
		//Freeze = true;
	}
	
	public override void _Ready()
	{
		base._Ready();
		
		if (_healthBar != null)
		{
			_healthBar.MaxValue = _maxHealth;
			_healthBar.Value = _health;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		base._PhysicsProcess(delta);
		
		if (_isPlacing)
		{
			var mousePosition = GetGlobalMousePosition();
			GlobalPosition = mousePosition;
		}
	}

	public override void _Process(double delta)
	{
		_timeSinceLastShot += delta;

		if (Input.IsActionJustPressed("shoot") && _isPlacing)
		{
			_isPlacing = false;
			//Freeze = false;
			GameplayManager.Instance.PlacingTurret = false;
		}

		if (_isPlacing)
			return;
		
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

	public void TakeDamage(int damage)
	{
		if (_isPlacing)
			return;
		
		_health -= damage;
		if (_healthBar != null)
		{
			_healthBar.Value = _health;
		}
		
		if (_health <= 0)
		{
			QueueFree();
		}
	}
	
	protected virtual void ExecuteAttack(Node2D target)
	{
		// This method can be overridden in derived classes for specialized attack behavior.
	}
}
