using System;
using fnote.features.notes;
using fnote.src.cli.commands.ListCommands;
using fnote.src.cli.commands.NewCommands;
using fnote.src.cli.commands.RemoveCommands;
using Spectre.Console.Cli;

namespace fnote.src.cli;

public class CommandBootstrap
{
    public static int SetupCommands(string[] args)
    {
        var app = new CommandApp();

        app.Configure(config =>
        {
            config.SetApplicationName("fnote");

            config.AddBranch("new", branch =>
            {
                branch.SetDescription("Создает новые элемент (заметку или список задач)");
                branch.AddCommand<NewNoteCommand>("note")
                    .WithDescription("Создать новую заметку")
                    .WithExample("new","note","--name", "Сходить в магазин", "\"Купить молоко\"", "--tag", "покупки");


                branch.AddCommand<NewTodoListCommand>("todo")
                    .WithDescription("")
                    .WithExample("");
            });

            config.AddBranch("delete", branch =>
            {
                branch.SetDescription("Удаляет заметку или список задач");
                branch.AddCommand<DeleteNoteCommand>("note")
                    .WithDescription("Удалить заметку")
                    .WithExample("delete","note", "--title", "\"Купить молоко\"");
                    

                branch.AddCommand<DeleteTodoListCommand>("todo")
                    .WithDescription("Удалить список задач")
                    .WithExample("");
            });

            config.AddBranch("list", branсh =>
            {
                branсh.SetDescription("");
                branсh.SetDefaultCommand<ListCommand>();
                branсh.AddCommand<NoteListCommand>("note");
                

            });
            
        });
        return app.Run(args);
    }
}
