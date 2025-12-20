using Godot;

[GlobalClass]
public partial class SFX : Resource
{
    [Export] public string Name { get; set; }
    [Export] public AudioStream Stream { get; set; }
}