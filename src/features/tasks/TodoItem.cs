using System;

namespace fnote.src.features.tasks;

public class TodoItem
{
    public string Text {get;set;} = string.Empty;
    public bool IsCompleted{get;set;}

    public TodoItem(string text)
    {
        Text = text;
    }

}
