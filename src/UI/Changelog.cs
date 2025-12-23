using Godot;
using System;
using System.Reflection;
using OmegaLeo.HelperLib.Changelog.Attributes;
using OmegaLeo.HelperLib.Changelog.Tools;
using Environment = Godot.Environment;

[Changelog("0.0.2", "Added changelog panel to display game updates.")]
public partial class Changelog: InstancedControl<Changelog>
{
	[Export] private RichTextLabel _changelogTextEdit;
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
			var changelog = ChangelogTool.ExtractChangelog(Assembly.GetCallingAssembly());
			
			foreach (var entry in changelog)
			{
				_changelogTextEdit.Text = $"[b]Version {entry.Key}[/b]{System.Environment.NewLine}{System.Environment.NewLine}[ul]{System.Environment.NewLine}";
				
				foreach (var change in entry.Value)
				{
					_changelogTextEdit.Text += $"{change.Description}{System.Environment.NewLine}";
				}
				
				_changelogTextEdit.Text += "[/ul]" + System.Environment.NewLine;
			}
			
			_closeButton.Pressed += Toggle;
		}
		else
		{
			_closeButton.Pressed -= Toggle;
		}
	}
}
