using System;
using fnote.features.notes;
using Spectre.Console;
using Spectre.Console.Cli;

namespace fnote.src.cli.commands.RemoveCommands;


public sealed class DeleteNoteCommandSettings : CommandSettings
{
    [CommandOption("-t|--title")]
    public string? Title{get;init;}


    [CommandOption("-i|--id")]
    public int? Id {get;init;}

    public bool HasAnyOption => !string.IsNullOrEmpty(Title)||Id.HasValue;

    public override ValidationResult Validate()
    {
        int count = 0;
        if(Id.HasValue) count++;
        if(!string.IsNullOrEmpty(Title)) count++;

        if (count > 1)
        {
            return ValidationResult.Error("Нельзя указывать больше одной опции в команду delete note");
        }
        return ValidationResult.Success();
    }
}
public class DeleteNoteCommand : Command<DeleteNoteCommandSettings>
{
    public override int Execute(CommandContext context, DeleteNoteCommandSettings settings, CancellationToken cancellationToken)
    {
        if (settings.HasAnyOption)
        {
            if (!string.IsNullOrWhiteSpace(settings.Title))
            {
                var note = AppCore.NotesData.Items.FirstOrDefault(t=>
                string.Equals(t.Title, settings.Title, StringComparison.OrdinalIgnoreCase));
                if(note is not null)
                {
                    NoteService.DeleteNote(note.Title);
                    AnsiConsole.MarkupLine($"[green]Заметка «{note.Title.EscapeMarkup()}» успешно удалена.[/]");

                }
                else
                {
                    AnsiConsole.MarkupLine($"[red]Заметка с заголовком «{settings.Title.EscapeMarkup()}» не найдена.[/]");
                }


            }
            else
            {
                if (settings.Id.HasValue)
                {
                    var note = AppCore.NotesData.Items.Find(i=>i.Id==settings.Id);
                    if(note is not null)
                    {
                        NoteService.DeleteNote(note.Title);
                        AnsiConsole.MarkupLine($"[green]Заметка «{note.Title.EscapeMarkup()}» успешно удалена.[/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine($"[red]Заметка не найдена.[/]");
                    }
                    

                }
            }
        }
        else
        {
            return SelectNoteToDelete();
        }
        return 0;
    }

    private int SelectNoteToDelete()
    {
        if (AppCore.NotesData.Items.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]Список заметок пуст.[/]");
            return 0;
        }
        else
        {
            var cancelOption = new Note("Отмена", string.Empty, -1);
            var promt = new SelectionPrompt<Note>()
                .Title("Выберите [green]заметку[/] для удаления:")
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
                AnsiConsole.MarkupLine("[grey]Удаление отменено.[/]");
                return 0;
            }

            NoteService.DeleteNote(selectedNote.Title);
            AnsiConsole.MarkupLine($"[green]Заметка «{selectedNote.Title.EscapeMarkup()}» успешно удалена.[/]");

        }
        return 0;
    }

}
