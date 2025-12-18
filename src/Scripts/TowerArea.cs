using System.Collections.Generic;
using Godot;

public partial class TowerArea : Area2D
{
    private bool _isEnemyInRange = false;
    
    private List<Node2D> _enemiesInRange = new List<Node2D>();
    
    public bool IsEnemyInRange => _isEnemyInRange;
    public List<Node2D> EnemiesInRange => _enemiesInRange;
    
    public override void _Ready()
    {
        base._Ready();
        Connect("body_entered", new Callable(this, nameof(OnBodyEntered)));
        Connect("body_exited", new Callable(this, nameof(OnBodyExited)));
    }
    
    private void OnBodyEntered(Node2D body)
    {
        if (body.IsInGroup("Enemies"))
        {
            _enemiesInRange.Add(body);
            _isEnemyInRange = true;
        }
    }
    
    private void OnBodyExited(Node2D body)
    {
        if (body.IsInGroup("Enemies"))
        {
            _enemiesInRange.Remove(body);
            if (_enemiesInRange.Count == 0)
            {
                _isEnemyInRange = false;
            }
        }
    }
}