#r "C:\Users\BicherSchmidtF\source\repos\avalonia-get-started\Csharp\bin\Debug\net8.0\win-x64\publish\Microsoft.Data.SqlClient.dll"
#r "C:\Users\BicherSchmidtF\source\repos\avalonia-get-started\Csharp\bin\Debug\net8.0\win-x64\publish\Csharp.dll"
#r "C:\Users\BicherSchmidtF\source\repos\avalonia-get-started\Csharp\bin\Debug\net8.0\win-x64\publish\Opcenter.Database.dll"
using System.Diagnostics;
using System.IO;
using Csharp.Services;
using Opcenter.Database;
using Microsoft.EntityFrameworkCore;

DbHelper dbHelper = new DbHelper("Server=VW018200;Database=OpcenterMasterDb;Trusted_Connection=True;TrustServerCertificate=True;Timeout=30; ConnectRetryCount=3;ConnectRetryInterval=10;");
var context = dbHelper.CreateMasterDbContext();