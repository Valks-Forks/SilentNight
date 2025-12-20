using Godot;
using System;

public partial class Hud : Control
{
	[Export] private Workshop _workshop;
	[Export] private TextureProgressBar _hpBar;

	public override void _Ready()
	{
		base._Ready();
		
		_workshop.OnHpChanged += OnWorkshopHpChanged;
	}

	private void OnWorkshopHpChanged(int arg1, int arg2)
	{
		_hpBar.Value = arg1;
		_hpBar.MaxValue = arg2;
	}
}
