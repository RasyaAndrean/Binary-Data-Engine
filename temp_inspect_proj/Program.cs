using System;
using System.Reflection;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            var asmPath = "D:\\Uranus\\Frontend\\BinaryDataEngine.WPF.Tests\\bin\\Debug\\net8.0-windows\\BinaryDataEngine.WPF.Tests.dll";
            Console.WriteLine("Loading " + asmPath);
            var asm = Assembly.LoadFrom(asmPath);
            foreach (var t in asm.GetTypes())
                Console.WriteLine(t.FullName);
            Console.WriteLine("Loaded successfully.");
        }
        catch (ReflectionTypeLoadException ex)
        {
            Console.WriteLine("LoaderExceptions:");
            foreach (var le in ex.LoaderExceptions)
                Console.WriteLine(le.Message);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }
}
