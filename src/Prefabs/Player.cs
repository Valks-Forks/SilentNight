using Godot;
using System;
using System.Collections.Generic;
using SilentNight.Scripts.MethodExtensions;

public partial class Player : CharacterBody2D
{
	[Export] private float _speed = 16f;
	private bool _isMoving = false;
	
	private List<Enemy> _enemiesInUltimateRange = new List<Enemy>();
	
	[Export] private Curve _ultimateDamageCurve;
	[Export] private Curve _ultimateCooldownCurve;
	private float _ultimateCooldown => _ultimateCooldownCurve.Sample(EnemySpawner.Instance.CurrentWaveIndex);
	private float _ultimateCooldownTimer = 0f;
	
	public float UltimateCooldownTimer => _ultimateCooldownTimer;
	public Action<float> OnUltimateCooldownTriggered;
	
	public override void _PhysicsProcess(double delta)
	{
		var direction = Input.GetVector("move_left", "move_right", "move_up", "move_down");

		if (direction != Vector2.Zero)
		{
			Velocity = direction * _speed;
			_isMoving = true;
			MoveAndSlide();
		}
		else if (_isMoving)
		{
			Velocity = Vector2.Zero;
			_isMoving = false;
			MoveAndSlide();
		}

		
		
		base._PhysicsProcess(delta);
	}

	public override void _Process(double delta)
	{
		base._Process(delta);

		if (Input.IsActionJustPressed("ultimate") && _ultimateCooldownTimer <= 0f)
		{
			UseUltimate();
			_ultimateCooldownTimer = _ultimateCooldown;
		}
		
		if (_ultimateCooldownTimer > 0f)
		{
			_ultimateCooldownTimer -= (float)delta;
		}
	}

	private void UseUltimate()
	{
		SoundManager.Instance.PlaySFX("ultimate");
		OnUltimateCooldownTriggered?.Invoke(_ultimateCooldown);
		foreach (var enemy in _enemiesInUltimateRange)
		{
			var damage = (int)_ultimateDamageCurve.Sample(EnemySpawner.Instance.CurrentWaveIndex);
			enemy.TakeDamage(damage);
		}
	}

	public void BodyEnteredUltimateRange(Node2D body)
	{
		if (body is Enemy enemy)
		{
			_enemiesInUltimateRange.Add(enemy);
		}
	}
	
	public void BodyLeftUltimateRange(Node2D body)
	{
		if (body is Enemy enemy)
		{
			_enemiesInUltimateRange.Remove(enemy);
		}
	}
}
