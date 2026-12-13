namespace fnote;

using System.Text;
using System.Text.Json;
using fnote.features.notes;
using fnote.src.cli;
using System.Text.Encodings.Web;

class Program
{
    public static JsonSerializerOptions JsonOption = new JsonSerializerOptions{Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,WriteIndented = true};
    static void Main(string[] args)
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        AppCore.Setup();
        CommandBootstrap.SetupCommands(args);
        
    }
}
