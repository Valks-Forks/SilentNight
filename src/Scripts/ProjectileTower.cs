using Godot;
using SilentNight.Scripts.MethodExtensions;

public partial class ProjectileTower : Tower
{
    [Export] private float _projectileSpeed = 16f;
    [Export] private PackedScene _projectile;
    [Export] private Node2D _projectileSpawnPoint;
    [Export] private Curve _damageCurve;
    
    protected override void ExecuteAttack(Node2D target)
    {
        var projectileInstance = _projectile.Instantiate<Node2D>();
        GetParent().AddChild(projectileInstance);
        
        if (projectileInstance == null)
        {
            GD.PrintErr("Failed to instance projectile.");
            return;
        }
        
        projectileInstance.GlobalPosition = _projectileSpawnPoint.GlobalPosition;

        if (projectileInstance is Projectile projectile)
        {
            projectile.SetTarget(target);
            projectile.SetDamage((int)_damageCurve.Sample(_level));
        }
    }
}