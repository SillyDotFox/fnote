using System;
using System.Xml.Serialization;
using fnote.data;
using fnote.data.models;
using fnote.src.data.models;
using fnote.src.features;

namespace fnote;

public class AppCore
{
    public static NotesCollection NotesData;
    public static TodoListsCollection TodoListsData;

    public static List<IWorkspaceItem> WorkspaceCollection = new List<IWorkspaceItem>();
    public static void Setup()
    {
        NotesData = SaveManager.Load<NotesCollection>();
        TodoListsData = SaveManager.Load<TodoListsCollection>();
    }

    

}
