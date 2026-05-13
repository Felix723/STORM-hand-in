using Domain;
using Domain.Interfaces;
using Logic.ViewModels;

namespace Infrastructure.Mock.Services;

public class MockDatabaseService : IDataService
{
    // In-memory progress store: (WorkOrder, OperationCode) -> Progress
    private readonly Dictionary<(string WorkOrder, OperationCode Op), int> _progressStore = new()
    {
        // Pipe 1 — 19603-PID-404 Rev.02-IdmRev-01 (almost finshed
        // Carcass (PA) — all finished
        { ("19603-PID-404 Rev.02-IdmRev-01-PA-01", OperationCode.Setup),   100 },
        { ("19603-PID-404 Rev.02-IdmRev-01-PA-01", OperationCode.Running), 5000 },
        { ("19603-PID-404 Rev.02-IdmRev-01-PA-01", OperationCode.Teardown), 100 }, // Teardown
        // Inner liner (PB) — all finished
        { ("19603-PID-404 Rev.02-IdmRev-01-PB-01", OperationCode.Setup),   100 },
        { ("19603-PID-404 Rev.02-IdmRev-01-PB-01", OperationCode.Running), 5000 },
        { ("19603-PID-404 Rev.02-IdmRev-01-PB-01", OperationCode.Teardown),    100 },
        // Pressure Armor (PC) — all finished
        { ("19603-PID-404 Rev.02-IdmRev-01-PC-01", OperationCode.Setup),   100 },
        { ("19603-PID-404 Rev.02-IdmRev-01-PC-01", OperationCode.Running), 5000 },
        { ("19603-PID-404 Rev.02-IdmRev-01-PC-01", OperationCode.Teardown),    100 },
        // Tensile Armor (PD-PE) — all finished
        { ("19603-PID-404 Rev.02-IdmRev-01-PD-PE-01", OperationCode.Setup),   100 },
        { ("19603-PID-404 Rev.02-IdmRev-01-PD-PE-01", OperationCode.Running), 5000 },
        { ("19603-PID-404 Rev.02-IdmRev-01-PD-PE-01", OperationCode.Teardown),    100 },
        // 1st Outer Sheath (PF) — setup done, running in progress, teardown pending
        { ("19603-PID-404 Rev.02-IdmRev-01-PF-01", OperationCode.Setup),   100 },
        { ("19603-PID-404 Rev.02-IdmRev-01-PF-01", OperationCode.Running),  5000 },
        { ("19603-PID-404 Rev.02-IdmRev-01-PF-01", OperationCode.Teardown),  33 },
        // Mounting/FAT (PY) — single Running row only (acceptance test, no setup/teardown)
        { ("19603-PID-404 Rev.02-IdmRev-01-PY-01", OperationCode.Running),   0 },

        // Pipe 2 — 19604-PID-404 Rev.02-IdmRev-01 (early stage)
        // Carcass — finished
        { ("19604-PID-404 Rev.02-IdmRev-01-PA-01", OperationCode.Setup),   100 },
        { ("19604-PID-404 Rev.02-IdmRev-01-PA-01", OperationCode.Running), 5000 },
        { ("19604-PID-404 Rev.02-IdmRev-01-PA-01", OperationCode.Teardown),    100 },
        // Inner liner — setup done, running started
        { ("19604-PID-404 Rev.02-IdmRev-01-PB-01", OperationCode.Setup),   100 },
        { ("19604-PID-404 Rev.02-IdmRev-01-PB-01", OperationCode.Running),  2500 }, //50%
        { ("19604-PID-404 Rev.02-IdmRev-01-PB-01", OperationCode.Teardown),      0 },
        // Pressure Armor — pending
        { ("19604-PID-404 Rev.02-IdmRev-01-PC-01", OperationCode.Setup),   0 },
        { ("19604-PID-404 Rev.02-IdmRev-01-PC-01", OperationCode.Running), 0 },
        { ("19604-PID-404 Rev.02-IdmRev-01-PC-01", OperationCode.Teardown),    0 },
        // Tensile Armor — pending
        { ("19604-PID-404 Rev.02-IdmRev-01-PD-PE-01", OperationCode.Setup),   0 },
        { ("19604-PID-404 Rev.02-IdmRev-01-PD-PE-01", OperationCode.Running), 0 },
        { ("19604-PID-404 Rev.02-IdmRev-01-PD-PE-01", OperationCode.Teardown),    0 },
        // 1st Outer Sheath — pending
        { ("19604-PID-404 Rev.02-IdmRev-01-PF-01", OperationCode.Setup),   0 },
        { ("19604-PID-404 Rev.02-IdmRev-01-PF-01", OperationCode.Running), 0 },
        { ("19604-PID-404 Rev.02-IdmRev-01-PF-01", OperationCode.Teardown),    0 },
        // Mounting/FAT — single Running row
        { ("19604-PID-404 Rev.02-IdmRev-01-PY-01", OperationCode.Running), 0 },
    };

    private int GetProgress(string workOrder, OperationCode op) =>
        _progressStore.TryGetValue((workOrder, op), out var p) ? p : 0;

    private OperationProgressViewModel MakeMock(string workOrder, string process, string machine, OperationCode op, int progress) =>
        new(this)
        {
            Factory = "KAL",
            WorkOrder = workOrder,
            Process = process,
            Machine = machine,
            Operation = {OpCode = op},
            Value = progress,
            Measure = op == OperationCode.Running && FactoryConfiguration.MeasureByFactory.TryGetValue("KAL", out var m)
                ? m
                : Measure.Percent,
        };

    public Task<List<IOperation>> GetOperationsTableData()
    {
        var rows = new List<IOperation>();

        void AddSetupRunningTeardown(string wo, string process, string machine)
        {
            rows.Add(MakeMock(wo, process,    machine, OperationCode.Setup,   GetProgress(wo, OperationCode.Setup)));
            rows.Add(MakeMock(wo, process,  machine, OperationCode.Running, GetProgress(wo, OperationCode.Running)));
            rows.Add(MakeMock(wo, process, machine, OperationCode.Teardown,    GetProgress(wo, OperationCode.Teardown)));
        }

        void AddFat(string wo, string machine)
        {
            rows.Add(MakeMock( wo, machine, machine, OperationCode.Running, GetProgress(wo, OperationCode.Running)));
        }

        // Pipe 1 — 19603
        AddSetupRunningTeardown("19603-PID-404 Rev.02-IdmRev-01-PA-01",    "Carcass",          "Carcass-01");
        AddSetupRunningTeardown("19603-PID-404 Rev.02-IdmRev-01-PB-01",    "Inner liner",      "InnerLiner-01");
        AddSetupRunningTeardown("19603-PID-404 Rev.02-IdmRev-01-PC-01",    "Pressure Armor",   "PressureArmor-01");
        AddSetupRunningTeardown("19603-PID-404 Rev.02-IdmRev-01-PD-PE-01", "Tensile Armor",    "TensileArmor-01");
        AddSetupRunningTeardown("19603-PID-404 Rev.02-IdmRev-01-PF-01",    "1st Outer Sheath", "OuterSheath-01");
        AddFat   ("19603-PID-404 Rev.02-IdmRev-01-PY-01",    "Mounting/FAT");

        // Pipe 2 — 19604
        AddSetupRunningTeardown("19604-PID-404 Rev.02-IdmRev-01-PA-01",    "Carcass",          "[1234]Carcass-01");
        AddSetupRunningTeardown("19604-PID-404 Rev.02-IdmRev-01-PB-01",    "Inner liner",      "InnerLiner-01");
        AddSetupRunningTeardown("19604-PID-404 Rev.02-IdmRev-01-PC-01",    "Pressure Armor",   "PressureArmor-01");
        AddSetupRunningTeardown("19604-PID-404 Rev.02-IdmRev-01-PD-PE-01", "Tensile Armor",    "TensileArmor-01");
        AddSetupRunningTeardown("19604-PID-404 Rev.02-IdmRev-01-PF-01",    "1st Outer Sheath", "OuterSheath-01");
        AddFat   ("19604-PID-404 Rev.02-IdmRev-01-PY-01",    "Mounting/FAT");

        return Task.FromResult(rows);
    }

    public Task<List<IFilterOption>> GetSidebarData()
    {
        static FilterFilterOptionViewModel MakeGroup(string title, IEnumerable<string> values) =>
            new()
            {
                Title = title,
                Children = values
                    .Select(v => (IFilterOption)new FilterFilterOptionViewModel { Title = v })
                    .ToList()
            };

        List<string> rawProcesses =// database list of processes
            ["Insulation", "Carcass", "Inner liner", "Pressure Armor", "Tensile Armor", "1st Outer Sheath", "Mounting/FAT"];
        SortedSet<string> sorted = new(rawProcesses, new EnumNameComparer<ProcessCode>());
        List<int> rawOperetions =// database list of operation
            [30, 10, 20];
        var named = rawOperetions
            .Select(n => 
            Enum.IsDefined(typeof(OperationCode), n) ? ((OperationCode)n).ToString() : n.ToString()).ToList();


        List<IFilterOption> tree =
        [
            MakeGroup("Factories",  ["KAL", "ACU", "GLR"]),
            MakeGroup("Processes",  sorted),
            MakeGroup("Operations", named),
            MakeGroup("Status",     ["Pending", "Started", "Finished"]),
        ];

        return Task.FromResult(tree);
    }

    public Task UpdateShopFloorData(IOperation op)
    {
        _progressStore[(op.WorkOrder, op.Operation.OpCode)] = op.Progress.Value;
        return Task.CompletedTask;
    }

    public Task<List<IOperation>> GetOperationsMissingShopFloorData() =>
        Task.FromResult(new List<IOperation>());

    public Task CreateShopFloorData(IOperation op) => Task.CompletedTask;

    public Task<IOperation?> GetShopFloorData(IOperation op) =>
        Task.FromResult<IOperation?>(null);

    public Task DeleteShopFloorData(IOperation op) => Task.CompletedTask;

}