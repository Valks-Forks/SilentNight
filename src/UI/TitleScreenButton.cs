using Godot;
using System;

public partial class TitleScreenButton : Button
{
	public enum ButtonType
	{
		Play,
		Options,
		Quit
	}
	
	[Export] private ButtonType _buttonType;
	
	public override void _Pressed()
	{
		switch (_buttonType)
		{
			case ButtonType.Play:
				GetTree().ChangeSceneToFile("res://Scenes/game.tscn");
				break;
			case ButtonType.Options:
				GD.Print("Options button pressed - functionality not implemented yet.");
				break;
			case ButtonType.Quit:
				GetTree().Quit();
				break;
		}
	}
}
