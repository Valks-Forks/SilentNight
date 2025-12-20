using Godot;
using System;

public partial class GameplayManager : InstancedNode<GameplayManager>
{
	private Node2D _workshop;
	
	public int Currency = 25;
	
	public bool PlacingTurret = false;

	public Node2D Workshop
	{
		get => _workshop;	
		set => _workshop = value;
	}

	public override void _Notification(int what)
	{
		base._Notification(what);

		if (what == NotificationWMCloseRequest || what == NotificationWMGoBackRequest)
		{
			SettingsManager.Instance.SaveSettings();
		}
	}
}
