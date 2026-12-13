using System;
using System.ComponentModel;
using fnote.features.notes;
using Microsoft.Extensions.Primitives;
using Spectre.Console.Cli;

namespace fnote.src.cli.commands.NewCommands;

public sealed class NewNoteCommandSettings : CommandSettings
{
    [CommandArgument(0, "<TEXT>")]
    [Description("Текст заметки")]
    public string Text {get;init;} = string.Empty;


    [CommandOption("-n|--name")]
    [Description("Название заметки")]
    public string? Name {get;init;}

    [CommandOption("-t|--tag")]
    [Description("Тег заметки")]
    public string? Tag {get;init;}
}
public sealed class NewNoteCommand:Command<NewNoteCommandSettings>
{
    public override int Execute(CommandContext context, NewNoteCommandSettings settings, CancellationToken cancellationToken)
    {
        string n;
        if (string.IsNullOrEmpty(settings.Name))
        {
            n = $"Note{AppCore.NotesData.Items.Count+1}";
        }
        else
        {
            n = settings.Name;
        }
        NoteService.CreateNote(n, settings.Text, settings.Tag);
        return 0;
    }

}
