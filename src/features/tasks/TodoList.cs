using System;
using System.Text.Json.Serialization;

namespace fnote.src.features.tasks;

public class TodoList:IWorkspaceItem
{
    public int GlobalId {get;set;}
    public int Id {get;set;}
    public string Title{get;set;}=string.Empty;
    public string Tag{get;set;}=string.Empty;
    public List<TodoItem> Tasks {get;set;} = [];
    
    [JsonConstructor]
    public TodoList() { }

    public TodoList(string title, string[] tasks, int id, string tag = "")
    {
        if (!string.IsNullOrWhiteSpace(tag))
        {
            Tag = tag;
        }
        Title = title;
        foreach(string t in tasks)
        {
            var i = new TodoItem(t);
            Tasks.Add(i);
        }
        Id = id;
    }

    

}
