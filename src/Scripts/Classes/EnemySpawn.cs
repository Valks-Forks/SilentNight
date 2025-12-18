using System;
using Godot;

[GlobalClass]
public partial class EnemySpawn : Resource
{
    [Export] public PackedScene EnemyScene;
    [Export] public int WaveCount;
}