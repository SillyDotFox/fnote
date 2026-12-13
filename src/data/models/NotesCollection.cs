using System;
using fnote.features.notes;

namespace fnote.data.models;

public class NotesCollection: IData
{
    public static string FileName =>  "notes.json";
    
    public List<Note> Items {get;set;} = new();


}
