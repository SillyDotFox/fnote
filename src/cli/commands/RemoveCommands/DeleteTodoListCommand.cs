using System;
using fnote.src.features.tasks;
using Spectre.Console;
using Spectre.Console.Cli;

namespace fnote.src.cli.commands.RemoveCommands;

public class DeleteTodoListCommandSettings : CommandSettings
{
    [CommandOption("-t|--title")]
    public string? Title{get;init;}

    [CommandOption("-i|--id")]
    public int? Id{get;init;}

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
public class DeleteTodoListCommand : Command<DeleteTodoListCommandSettings>
{
    public override int Execute(CommandContext context, DeleteTodoListCommandSettings settings, CancellationToken cancellationToken)
    {
        if (settings.HasAnyOption)
        {
            if (!string.IsNullOrWhiteSpace(settings.Title))
            {
                var todo = AppCore.TodoListsData.Items.FirstOrDefault(t=>
                string.Equals(t.Title, settings.Title, StringComparison.OrdinalIgnoreCase));
                if(todo is not null)
                {
                    TodoListService.DeleteTodoList(todo.Title);
                    AnsiConsole.MarkupLine($"[green]Заметка «{todo.Title.EscapeMarkup()}» успешно удалена.[/]");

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
                    var todo = AppCore.TodoListsData.Items.Find(i=>i.Id==settings.Id);
                    if(todo is not null)
                    {
                        TodoListService.DeleteTodoList(todo.Title);
                        AnsiConsole.MarkupLine($"[green]Заметка «{todo.Title.EscapeMarkup()}» успешно удалена.[/]");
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
            return SelectTodoToDelete();
        }
        return 0;
    }

    private int SelectTodoToDelete()
    {
        if (AppCore.TodoListsData.Items.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]Список заметок пуст.[/]");
            return 0;
        }
        else
        {
            string[] ar = [];
            var cancelOption = new TodoList("Отмена", ar, -1);
            var promt = new SelectionPrompt<TodoList>()
                .Title("Выберите [green]список задач[/] для удаления:")
                .PageSize(10)
                .MoreChoicesText("[grey](Листайте вверх/вниз, чтобы увидеть больше списков задач)[/]")
                .UseConverter(todo => todo.Id == -1
                    ? "[red]← Отмена[/]"
                    : $"[[{todo.Id}]] {todo.Title.EscapeMarkup()}");


            promt.AddChoices(AppCore.TodoListsData.Items);
            promt.AddChoice(cancelOption);

            var selectedTodo = AnsiConsole.Prompt(promt);
            if (selectedTodo.Id == -1)
            {
                AnsiConsole.MarkupLine("[grey]Удаление отменено.[/]");
                return 0;
            }

            TodoListService.DeleteTodoList(selectedTodo.Title);
            AnsiConsole.MarkupLine($"[green]Список задач «{selectedTodo.Title.EscapeMarkup()}» успешно удалён.[/]");

        }
        return 0;
    }
}
