using System;
using fnote.src.features;

namespace fnote.features.notes;

public class Note : IWorkspaceItem
{
    public string Title {get;set;}
    public string Body{get;set;}
    public int Id{get;set;}
    public int GlobalId{get;set;}
    public string Tag{get;set;}

    public Note(string title, string body, int id, string tag = null)
    {
        Title = title;
        Body = body;
        Id = id;
        if (tag != null)
        {
            Tag=tag;
        }
        else
        {
            Tag = "untagged";
        }
    }

}
