using Godot;

public abstract partial class InstancedNode<T> : Node2D where T : Node2D
{
	public static T Instance { get; private set; }

	public override void _Ready()
	{
		base._Ready();

		if (Instance != null && Instance != this)
		{
			QueueFree();
			return;
		}

		Instance = this as T;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		if (Instance == this)
			Instance = null;
	}
}


public abstract partial class InstancedControl<T> : Control where T : Control
{
	public static T Instance { get; private set; }

	public override void _Ready()
	{
		base._Ready();

		if (Instance != null && Instance != this)
		{
			QueueFree();
			return;
		}

		Instance = this as T;
	}

	public override void _ExitTree()
	{
		base._ExitTree();
		if (Instance == this)
			Instance = null;
	}
}
