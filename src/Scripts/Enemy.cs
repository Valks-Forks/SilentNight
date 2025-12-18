using Godot;
using System;

public partial class Enemy : Node2D
{
	[Export] private int _health = 10;
	[Export] private int _damage = 1;
	[Export] private float _speed = 8f;
	[Export] private int _maxHealth = 10;
	[Export] private int _reward = 5;
	
	[Export] private TextureProgressBar _healthBar;
	
	public override void _Ready()
	{
		base._Ready();
		
		_healthBar.MaxValue = _maxHealth;
		_healthBar.Value = _health;
		
		AddToGroup("Enemies");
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
}
