using System;

namespace fnote.features.notes;

public class Note
{
    public string Title {get;set;}
    public string Body{get;set;}
    public int Id{get;set;}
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
