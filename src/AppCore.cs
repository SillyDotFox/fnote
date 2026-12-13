using System;
using System.Xml.Serialization;
using fnote.data;
using fnote.data.models;

namespace fnote;

public class AppCore
{
    public static NotesCollection NotesData;
    public static void Setup()
    {
        NotesData = SaveManager.Load<NotesCollection>();
    }

}
