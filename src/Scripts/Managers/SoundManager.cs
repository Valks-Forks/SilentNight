using Godot;
using System;
using System.Linq;

public partial class SoundManager : InstancedNode<SoundManager>
{
	[Export] private AudioStreamPlayer2D _musicPlayer;
	[Export] private SFX[] _sfxArray;
	
	public float SFXVolume => SettingsManager.Instance.GetSetting("sfx_volume", -5f);
	
	public override void _Ready()
	{
		base._Ready();
		
		_sfxArray = ResourceFinder.GetAllResourcesInProject<SFX>().ToArray();
		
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
	
	public void PlaySFX(string sfxName)
	{
		if (_sfxArray == null || _sfxArray.Length == 0)
			return;
		
		var sfx = _sfxArray.ToList().FirstOrDefault(s => s.Name.Equals(sfxName, StringComparison.OrdinalIgnoreCase));
		
		if (sfx != null)
		{
			// Spawn a new AudioStreamPlayer2D to play the sound
			var sfxPlayer = new AudioStreamPlayer2D();
			sfxPlayer.Stream = sfx.Stream;
			sfxPlayer.VolumeDb = SFXVolume;
			
			// Randomize pitch slightly for variation
			sfxPlayer.PitchScale = (float)GD.RandRange(0.5f, 1.5f);
			
			AddChild(sfxPlayer);
			sfxPlayer.Play();
				
			// Queue free the player after the sound has finished playing
			sfxPlayer.Connect("finished", Callable.From(() => sfxPlayer.QueueFree()));
		}
	}
}
