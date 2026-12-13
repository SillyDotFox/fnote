using System;
using System.ComponentModel;
using fnote.src.features.tasks;
using Spectre.Console.Cli;

namespace fnote.src.cli.commands.NewCommands;

public class NewTodoListCommandSettings : CommandSettings
{
    [CommandArgument(0, "<TASKS>")]
    [Description("")]
    public string[] Tasks {get;init;}=[];

    [CommandOption("-n|--name")]
    [Description("Название заметки")]
    public string? Name {get;init;}

    [CommandOption("-t|--tag")]
    [Description("Тег заметки")]
    public string? Tag {get;init;}


}
public class NewTodoListCommand:Command<NewTodoListCommandSettings>
{
    public override int Execute(CommandContext context, NewTodoListCommandSettings settings, CancellationToken cancellationToken)
    {
        string n;
        if (string.IsNullOrEmpty(settings.Name))
        {
            n = $"TodoList{AppCore.TodoListsData.Items.Count}";
        }
        else
        {
            n = settings.Name;
        }
        TodoListService.CreateTodoList(n, settings.Tasks, settings.Tag);
        return 0;
    }

}
