using System.Text;
using System.Reflection;
using WC3ProjectManager;
internal class Program
{
    static void Main(string[] args)
    {
        //Заголовок
        AssemblyName asmName = Assembly.GetExecutingAssembly().GetName();
        Console.Title = $"{asmName.Name} v{asmName.Version}";
        
        //Кодировка
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        //Программа
#if DEBUG
        ConsoleEx.ProjectAutoload();
        ConsoleEx.ProgramLoop();
#else
        try
        {
            ConsoleEx.ProjectAutoload();
            ConsoleEx.ProgramLoop();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
#endif
    }
}