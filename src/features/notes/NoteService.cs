using System;
using fnote.data;
using fnote.data.models;
using fnote.src.features;
using Spectre.Console;

namespace fnote.features.notes;

public class NoteService
{
    public static void CreateNote(string title, string body, string tag = null)
    {
        string t = null;
        if (tag != null)
        {
            t = tag;
        }
        var note = new Note(title, body, AppCore.NotesData.Items.Count, t);
        AppCore.NotesData.Items.Add(note);
        AppCore.WorkspaceCollection.Add(note);
        // UpdateIds();
        WorkspaceService.UpdateIds(AppCore.NotesData.Items);
        SaveManager.Save<NotesCollection>(AppCore.NotesData);
    }
    public static void DeleteNote(string title)
    {
        var note = AppCore.NotesData.Items.Find(t=>t.Title==title);
        if (note is not null)
        {
            AppCore.NotesData.Items.Remove(note);
            WorkspaceService.UpdateIds(AppCore.NotesData.Items);
            SaveManager.Save<NotesCollection>(AppCore.NotesData);
        }
    }

    public static void Open(Note note)
    {
        AnsiConsole.Clear();
        AnsiConsole.MarkupLine($"[bold red]{note.Title}[/]");
        AnsiConsole.MarkupLine("Нажмите Enter чтобы сохранить заметку.");
        var body = AnsiConsole.Prompt(
            new TextPrompt<string>("> ")
            .DefaultValue(note.Body)
            .EditableDefaultValue(true)
            .ShowDefaultValue(false)
        );
        note.Body = body;
        SaveManager.Save<NotesCollection>(AppCore.NotesData);
        
    }

    // private static void UpdateIds()
    // {
    //     for(int i =0; i < AppCore.NotesData.Items.Count; i++)
    //     {
    //         AppCore.NotesData.Items[i].Id = i;
    //     }
    // }

}
