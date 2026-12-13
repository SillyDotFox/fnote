using System;

namespace fnote.src.features;

public class WorkspaceService
{
    public static void UpdateIds<T>(List<T> list) where T: IWorkspaceItem
    {
        for(int i =0; i < list.Count; i++)
        {
            list[i].Id = i;
        }

        for(int i = 0; i<AppCore.WorkspaceCollection.Count; i++)
        {
            AppCore.WorkspaceCollection[i].GlobalId = i;
        }
    }

}
