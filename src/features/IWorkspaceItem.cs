using System;

namespace fnote.src.features;

public interface IWorkspaceItem
{
    public int GlobalId{get;set;}
    public int Id{get;set;}
    public string Title{get;set;}
    public string Tag{get;set;}

}
