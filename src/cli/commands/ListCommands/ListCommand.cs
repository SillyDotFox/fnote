using System;
using fnote.features.notes;
using Spectre.Console;
using Spectre.Console.Cli;

namespace fnote.src.cli.commands.ListCommands;

public class NoteListCommandSettings : CommandSettings
{
    
}
public class NoteListCommand : Command
{
    public override int Execute(CommandContext context, CancellationToken cancellationToken)
    {
        if (AppCore.NotesData.Items.Count > 0)
        {
            var cancelOption = new Note("Отмена", string.Empty, -1);
            var promt = new SelectionPrompt<Note>()
                .Title("")
                .PageSize(10)
                .MoreChoicesText("[grey](Листайте вверх/вниз, чтобы увидеть больше заметок)[/]")
                .UseConverter(note => note.Id == -1
                    ? "[red]← Отмена[/]"
                    : $"[[{note.Id}]] {note.Title.EscapeMarkup()}");

            promt.AddChoices(AppCore.NotesData.Items);
            promt.AddChoice(cancelOption);

            var selectedNote = AnsiConsole.Prompt(promt);
            if (selectedNote.Id == -1)
            {
                
                return 0;
            }
            NoteService.Open(selectedNote);
        }
        else
        {
            
        }
        return 0;
    }
}


public class ListCommand:Command
{
    public override int Execute(CommandContext context, CancellationToken cancellationToken)
    {
        return 0;
    }

}
