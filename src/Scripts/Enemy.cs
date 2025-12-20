using Godot;
using System;

public partial class Enemy : CharacterBody2D
{
	[Export] private int _health = 10;
	[Export] private int _damage = 1;
	[Export] private float _speed = 8f;
	[Export] private int _maxHealth = 10;
	[Export] private int _reward = 5;
	
	[Export] private TextureProgressBar _healthBar;
	
	[Export] private NavigationAgent2D _navigationAgent;
	
	private Node2D _currentTarget;

	[Export] private float _firingInterval = 1.0f;
	[Export] private PackedScene _projectileScene;
	private bool _isFiring = false;
	private double _timeSinceLastShot = 0.0f;
	
	private bool _stopMoving = false;
	
	public override void _Ready()
	{
		base._Ready();
		_healthBar.MaxValue = _maxHealth;
		_healthBar.Value = _health;
		
		AddToGroup("Enemies");
	}

	public override void _Process(double delta)
	{
		_timeSinceLastShot += delta;

		if (_timeSinceLastShot >= _firingInterval && _isFiring)
		{
			if (!IsInstanceValid(_currentTarget))
			{
				_currentTarget = GameplayManager.Instance.Workshop;
			}
			
			Fire();
			
			_timeSinceLastShot = 0.0;
		}

		base._Process(delta);
	}

	public void Fire()
	{
		if (_projectileScene == null)
		{
			return;
		}
		
		var projectileInstance = _projectileScene.Instantiate<Projectile>();
		projectileInstance.GlobalPosition = GlobalPosition;
		projectileInstance.SetTarget(_currentTarget);
		GetTree().CurrentScene.AddChild(projectileInstance);
	}

	public override void _PhysicsProcess(double delta)
	{
		if (GameplayManager.Instance == null || GameplayManager.Instance.Workshop == null)
		{
			return;
		}
		
		if (_currentTarget == null || !IsInstanceValid(_currentTarget))
		{
			_currentTarget = GameplayManager.Instance.Workshop;
			_stopMoving = false;
			_isFiring = false;
			MakePath();
		}

		if (_stopMoving)
		{
			return;
		}
		
		var nextPos = _navigationAgent.GetNextPathPosition();
		var toNext = nextPos - GlobalPosition;
		// small threshold to avoid jitter when very close
		if (toNext.Length() < 1f)
		{
			Velocity = Vector2.Zero;
		}
		else
		{
			// move toward the next path position (no negation)
			Velocity = toNext.Normalized() * _speed;
		}

		MoveAndSlide();
	}

	public void SafeVelocityCalculated(Vector2 velocity)
	{
		Velocity = velocity;
	}
	
	private void MakePath()
	{
		if (GameplayManager.Instance == null || GameplayManager.Instance.Workshop == null)
		{
			return;
		}
		
		if (_currentTarget == null || !IsInstanceValid(_currentTarget))
		{
			_currentTarget = GameplayManager.Instance.Workshop;
			_stopMoving = false;
			_isFiring = false;
		}
		
		_navigationAgent.TargetPosition = _currentTarget.GlobalPosition;
	}
	
	private void OnTimerTimeout()
	{
		MakePath();
	}
	
	public void TakeDamage(int damage)
	{
		_health -= damage;
		_healthBar.Value = _health;
		
		if (_health <= 0)
		{
			Die();
		}
	}

	protected virtual void Die()
	{
		// TODO: Add reward to player currency
		
		QueueFree();
	}
	
	public void BodyEntered(Node2D body)
	{
		if (body == _currentTarget)
		{
			// TakeDamage the workshop
			if (body is Workshop workshop)
			{
				//workshop.TakeDamage(_damage);
				_stopMoving = true;
				_isFiring = true;
			}
		}
		else if (body is Tower tower)
		{
			_currentTarget = body;
			_stopMoving = true;
			_isFiring = true;
			MakePath();
		}
	}
}
