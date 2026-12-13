using System;
using fnote.data;
using fnote.src.data.models;

namespace fnote.src.features.tasks;

public class TodoListService
{
    public static void CreateTodoList(string title, string[] tasks, string tag = "")
    {
        var todolist = new TodoList(title, tasks, AppCore.TodoListsData.Items.Count, tag);
        AppCore.TodoListsData.Items.Add(todolist);
        AppCore.WorkspaceCollection.Add(todolist);
        WorkspaceService.UpdateIds(AppCore.TodoListsData.Items);
        SaveManager.Save<TodoListsCollection>(AppCore.TodoListsData);
        
    }

    public static void DeleteTodoList(string title)
    {
        var todoList= AppCore.TodoListsData.Items.Find(t=>t.Title==title);
        if(todoList is not null)
        {
            AppCore.TodoListsData.Items.Remove(todoList);
            WorkspaceService.UpdateIds(AppCore.TodoListsData.Items);
            SaveManager.Save<TodoListsCollection>(AppCore.TodoListsData);
        }
    }

}
