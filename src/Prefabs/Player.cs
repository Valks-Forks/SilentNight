using Godot;
using System;
using SilentNight.Scripts.MethodExtensions;

public partial class Player : CharacterBody2D
{
	[Export] private float _speed = 16f;
	private bool _isMoving = false;
	
	public override void _PhysicsProcess(double delta)
	{
		var direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");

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
}
