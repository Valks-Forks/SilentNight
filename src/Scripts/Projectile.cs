using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class Projectile : Node2D
{
	[Export] private Node2D _target;
	[Export] private float _speed = 16f;
	[Export] private int _damage = 1;
	
	[Export] private bool _dieAfterTime = false;
	[Export] private float _lifetime = 5f;
	[Export] private bool _isHoming = true;
	
	private bool _hasTarget = false;
	
	private Enemy _enemyTarget;
	
	private Vector2 _direction = Vector2.Zero;
	
	[Export] private bool _rotateTowardsMovement = true;
	
	[Export] private bool _areaOfEffect = false;
	
	private List<Enemy> _affectedEnemies = new List<Enemy>();
	
	public void SetTarget(Node2D target)
	{
		_target = target;
		_hasTarget = true;
		if (target is Enemy enemy)
		{
			_enemyTarget = enemy;
		}
		
		if (_rotateTowardsMovement)
		{
			Rotate();
		}
	}
	
	public void SetDirection(Vector2 direction)
	{
		_direction = direction.Normalized();
		_hasTarget = false;
		
		if (_rotateTowardsMovement)
		{
			Rotate();
		}
	}

	private void Rotate()
	{
		if (_hasTarget)
		{
			// Rotate towards the target
			var rotationAngle = GlobalPosition.AngleToPoint(_target.GlobalPosition);
			Rotation = rotationAngle;
		}
		else
		{
			// Rotate based on direction
			Rotation = _direction.Angle();
		}
	}
	
	public override void _PhysicsProcess(double delta)
	{
		if (_isHoming)
		{
			try
			{
				if (!IsInstanceValid(_target))
				{
					QueueFree();
					return;
				}
				
				var direction = (_target.GlobalPosition - GlobalPosition).Normalized();
				Position += direction * _speed * (float)delta;
				
				// Optional: Check if the projectile has reached the target
				/*if (GlobalPosition.DistanceTo(_target.GlobalPosition) < 1.0f)
				{
					if (_enemyTarget != null)
					{
						_enemyTarget.TakeDamage(_damage); // Example damage value
					}

					// Handle impact logic here (e.g., apply damage)
					QueueFree();
				}*/
			}
			catch (Exception e)
			{
				GD.PrintErr(e);
			}
		}
		else
		{
			Position += _direction * _speed * (float)delta;
		}
		
		base._PhysicsProcess(delta);
	}

	public void OnBodyEntered(Node2D body)
	{
		if (_dieAfterTime)
		{
			if (body is Enemy enemy)
			{
				enemy.TakeDamage(_damage);
				
				if (_areaOfEffect)
				{
					foreach (var affectedEnemy in _affectedEnemies.Where(e => IsInstanceValid(e) && e != enemy))
					{
						var discountedDamage = Math.Max(1, (int)(_damage * 0.5f));
						
						affectedEnemy.TakeDamage(discountedDamage);
					}
				}
				
				QueueFree();
			}
		}
		else
		{
			if (body == _target)
			{
				if (body is Enemy enemy)
				{
					enemy.TakeDamage(_damage);
					
					if (_areaOfEffect)
					{
						foreach (var affectedEnemy in _affectedEnemies.Where(e => IsInstanceValid(e) && e != enemy))
						{
							var discountedDamage = Math.Max(1, (int)(_damage * 0.5f));
						
							affectedEnemy.TakeDamage(discountedDamage);
						}
					}
				}
				else if (body is Tower tower)
				{
					tower.TakeDamage(_damage);
				}
				else if (body is Workshop workshop)
				{
					workshop.TakeDamage(_damage);
				}
			
				QueueFree();
			}
		}
	}
	
	public void OnBodyEnteredAreaOfEffect(Node2D body)
	{
		if (body is Enemy enemy && !_affectedEnemies.Contains(enemy))
		{
			_affectedEnemies.Add(enemy);
		}
	}
	
	public void OnBodyExitedAreaOfEffect(Node2D body)
	{
		if (body is Enemy enemy && _affectedEnemies.Contains(enemy))
		{
			_affectedEnemies.Remove(enemy);
		}
	}
	
	public override void _Process(double delta)
	{
		base._Process(delta);

		if (_dieAfterTime)
		{
			_lifetime -= (float)delta;
			if (_lifetime <= 0f)
			{
				QueueFree();
			}
		}
		else if (_hasTarget && !IsInstanceValid(_target))
		{
			// Target was lost
			QueueFree();
		}
	}
	
	public void SetDamage(int damage)
	{
		_damage = damage;
	}
}
