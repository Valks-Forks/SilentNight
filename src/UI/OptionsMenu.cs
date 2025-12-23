using Godot;
using System;
using OmegaLeo.HelperLib.Changelog.Attributes;

[Changelog("0.0.2","Added Options Menu for volume control.")]
public partial class OptionsMenu : InstancedControl<OptionsMenu>
{
	[Export] private HSlider _musicVolumeSlider;
	[Export] private HSlider _sfxVolumeSlider;
	[Export] private Button _closeButton;
	
	public override void _Ready()
	{
		base._Ready();
		Visible = false;
	}


	public void Toggle()
	{
		Visible = !Visible;

		if (Visible)
		{
			_musicVolumeSlider.Value = SoundManager.Instance.MusicVolume;
			_sfxVolumeSlider.Value = SoundManager.Instance.SFXVolume;
			_musicVolumeSlider.ValueChanged += SetMusicVolume;
			_sfxVolumeSlider.ValueChanged += SetSfxVolume;
			_closeButton.Pressed += Toggle;
		}
		else
		{
			_musicVolumeSlider.ValueChanged -= SetMusicVolume;
			_sfxVolumeSlider.ValueChanged -= SetSfxVolume;
			_closeButton.Pressed -= Toggle;
		}
	}
	
	public void SetMusicVolume(double volume)
	{
		SoundManager.Instance.SetMusicVolume((float)volume);
	}
	
	public void SetSfxVolume(double volume)
	{
		SoundManager.Instance.SetSFXVolume((float)volume);
	}
}
