#r "C:\Users\BicherSchmidtF\source\repos\avalonia-get-started\Csharp\bin\Debug\net8.0\win-x64\publish\Microsoft.Data.SqlClient.dll"
#r "C:\Users\BicherSchmidtF\source\repos\avalonia-get-started\Csharp\bin\Debug\net8.0\win-x64\publish\Csharp.dll"
#r "C:\Users\BicherSchmidtF\source\repos\avalonia-get-started\Csharp\bin\Debug\net8.0\win-x64\publish\Opcenter.Database.dll"
using System.Diagnostics;
using System.IO;
using Csharp.Services;
using Opcenter.Database;
using Microsoft.EntityFrameworkCore;
// dotnet repl --run start-repl.csx

// 1. Run a 'Light' Publish to get the real runtime DLLs
Console.WriteLine("🚀 Publishing project to get runtime assemblies...");
var publishProcess = Process.Start(new ProcessStartInfo {
    FileName = "dotnet",
    Arguments = "publish -c Debug -r win-x64 --self-contained false /p:CopyLocalLockFileAssemblies=true",
    CreateNoWindow = true,
    UseShellExecute = false
});
publishProcess.WaitForExit();

// 2. Define the path to the published files
string publishDir = Path.Combine(Environment.CurrentDirectory, @"bin\Debug\net8.0\win-x64\publish");


DatabaseService s = new DatabaseService();


Console.WriteLine("✅ Environment Ready! Use 'DatabaseService.LoadData()' to test.");


