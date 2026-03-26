using Csharp.Implementations;
using Microsoft.IdentityModel.Tokens;
using Opcenter.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Csharp.Services
{
    public class DatabaseService
    {
        public static List<WorkOrderMachine> LoadData()
        {
            DbHelper dbHelper = new DbHelper("Server=VW018200;Database=OpcenterMasterDb;Trusted_Connection=True;TrustServerCertificate=True;Timeout=30; ConnectRetryCount=3;ConnectRetryInterval=10;");

            using (var context = dbHelper.CreateMasterDbContext())
            {
                var data = context.Operations.ToList();
                var first = data.First();

                //var altern = context.OperationAlternatives.ToList();
                //var firstAltern = altern.Where(x => x.OrderNo)
                var firstMachine = first.OperationName.Split(' ').First();

                var floor = context.ShopFloorData.ToList();
                var firstFloor = floor.Find(x => x.OrderNo == first.OrderNo);
                var res = firstFloor?.OperationProgress;
                Double FirstProgress(int? x)
                {
                    if (res != null)
                    {
                        return (double)res;
                    }
                    else
                    {
                        return 67.0;
                    }

                }



                return new List<WorkOrderMachine>
                {
                    new WorkOrderMachine{ WorkOrder = first.OrderNo, Process = first.OperationDescription, Machine = firstMachine, Status = "dontknow", Progress = FirstProgress(res)  }
                };
             
            }
        }
    }
}
