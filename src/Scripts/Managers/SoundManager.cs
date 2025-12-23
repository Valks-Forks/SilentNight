using Godot;
using System;
using System.Globalization;
using System.Linq;

public partial class SoundManager : InstancedNode<SoundManager>
{
	[Export] private AudioStreamPlayer2D _musicPlayer;
	[Export] private SFX[] _sfxArray;
	
	public double SFXVolume => SettingsManager.Instance.GetSetting("sfx_volume", 0.25);
	public double MusicVolume => SettingsManager.Instance.GetSetting("music_volume", 0.5);
	
	public override void _Ready()
	{
		base._Ready();
		
		_sfxArray = ResourceFinder.GetAllResourcesInProject<SFX>().ToArray();
		
		_musicPlayer.VolumeDb = Mathf.LinearToDb(float.Parse(MusicVolume.ToString(CultureInfo.InvariantCulture)));
	}

	public void SetMusicVolume(float volume)
	{
		_musicPlayer.VolumeDb = Mathf.LinearToDb(volume);
		SettingsManager.Instance.SetSetting("music_volume", volume);
	}
	
	public void SetSFXVolume(float volume)
	{
		SettingsManager.Instance.SetSetting("sfx_volume", volume);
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
			sfxPlayer.VolumeDb = Mathf.LinearToDb(float.Parse(SFXVolume.ToString(CultureInfo.InvariantCulture)));
			
			// Randomize pitch slightly for variation
			sfxPlayer.PitchScale = (float)GD.RandRange(0.5f, 1.5f);
			
			AddChild(sfxPlayer);
			sfxPlayer.Play();
				
			// Queue free the player after the sound has finished playing
			sfxPlayer.Connect("finished", Callable.From(() => sfxPlayer.QueueFree()));
		}
	}
}
