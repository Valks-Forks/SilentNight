using Godot;
using System;

public partial class Workshop : Node2D
{
	[Export] private int _curhp = 100;
	[Export] private int _maxhp = 100;
	
	public Action<int,int> OnHpChanged;
	
	public int GetHp() => _curhp;
	public int GetMaxHp() => _maxhp;
	
	public void TakeDamage(int amount)
	{
		_curhp -= amount;
		if (_curhp <= 0)
		{
			_curhp = 0;
			
			GameplayManager.Instance.GameOver();
		}
		OnHpChanged?.Invoke(_curhp, _maxhp);
	}
	
	public override void _Ready()
	{
		base._Ready();

		GameplayManager.Instance.Workshop = this;
		
		OnHpChanged?.Invoke(_curhp, _maxhp);
	}
}
