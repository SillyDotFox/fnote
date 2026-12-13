using System;
using fnote.features.notes;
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
            });

            config.AddBranch("delete", branch =>
            {
                branch.SetDescription("Удаляет заметку или список задач");
                branch.AddCommand<DeleteNoteCommand>("note")
                    .WithDescription("Удалить заметку")
                    .WithExample("delete","note", "--title", "\"Купить молоко\"")
                    .WithExample("delete", "note", "--id", "0")
                    .WithExample("delete", "note");
            });
            
        });
        return app.Run(args);
    }
}
