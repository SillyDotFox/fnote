using System;
using System.Data;
using fnote.data;
using fnote.src.features.tasks;

namespace fnote.src.data.models;

public class TodoListsCollection: IData 
{
    public static string FileName => "todolists.json";
    public List<TodoList> Items{get;set;} = new();

}
