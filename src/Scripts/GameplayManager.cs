using Godot;
using System;

public partial class GameplayManager : InstancedNode<GameplayManager>
{
	private Node2D _workshop;

	public Node2D Workshop
	{
		get => _workshop;	
		set => _workshop = value;
	}
}
