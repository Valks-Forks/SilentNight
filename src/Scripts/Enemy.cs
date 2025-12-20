using Godot;
using System;

public partial class Enemy : CharacterBody2D
{
	private int _health;
	private int _damage => _damageCurve != null ? (int)_damageCurve.Sample(EnemySpawner.Instance.CurrentWaveIndex) : 1;
	private float _speed => _speedCurve != null ? (float)_speedCurve.Sample(EnemySpawner.Instance.CurrentWaveIndex) : 16f;
	private int _maxHealth => _healthCurve != null ? (int)_healthCurve.Sample(EnemySpawner.Instance.CurrentWaveIndex) : 10;
	private int _reward => _rewardCurve != null ? (int)_rewardCurve.Sample(EnemySpawner.Instance.CurrentWaveIndex) : 5;
	
	[Export] private Curve _healthCurve;
	[Export] private Curve _speedCurve;
	[Export] private Curve _damageCurve;
	[Export] private Curve _rewardCurve;
	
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
		_health = _maxHealth;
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
		GameplayManager.Instance.Currency += _reward;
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
