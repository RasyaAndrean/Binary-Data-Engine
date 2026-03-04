using System;
using System.Reflection;
class P{static void Main(){
 var asm=Assembly.LoadFrom("D:\\Uranus\\Frontend\\BinaryDataEngine.WPF.Tests\\bin\\Debug\\net8.0-windows\\BinaryDataEngine.WPF.Tests.dll");
 foreach(var t in asm.GetTypes()) Console.WriteLine(t.FullName);
}}
