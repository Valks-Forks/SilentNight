using Godot;
using System;

public partial class SoundManager : Node2D
{
	[Export] private AudioStreamPlayer2D _musicPlayer;
	
	public override void _Ready()
	{
		base._Ready();
		
		SettingsManager.Instance.OnSettingsLoaded += OnSettingsLoaded;
	}

	private void OnSettingsLoaded()
	{
		_musicPlayer.VolumeDb = SettingsManager.Instance.GetSetting("music_volume", _musicPlayer.VolumeDb);
	}

	public void SetMusicVolume(float volume)
	{
		_musicPlayer.VolumeDb = volume;
		SettingsManager.Instance.SetSetting("music_volume", volume);
	}
}
