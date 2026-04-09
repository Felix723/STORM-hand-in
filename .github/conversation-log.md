# STORM — Copilot Conversation Log

> **Purpose:** Academic integrity record of all AI-assisted development decisions, prompts, and outputs during the STORM project.
> **Model:** GitHub Copilot CLI powered by Claude Sonnet 4.6
> **Branch at time of logging:** `feature/uc-01-view-active-work-orders`

---

## Session 1 — Repository Setup & Instructions

### User Prompt
```
/init
```

### What Copilot Did
- Explored the full solution structure (7 projects: Domain, Logic, Infrastructure.Mock, Infrastructure.Windows, Desktop (Avalonia), Windows (WPF), STORM.Tests)
- Identified the MVVM pattern (CommunityToolkit.Mvvm), DI setup in `App.xaml.cs`, and the Avalonia/WPF split
- Created `.github/copilot-instructions.md` covering: build commands, architecture overview, DI swap pattern, MVVM conventions, compiled bindings, and the filtering pattern

---

## Session 2 — Enriching the Instructions

### User Prompt
> I want you to add more context to the instructions.md. The Opcenter.Database is a dll from used on the windows side. It is for the actual databaseservice to implement and is currently not being used. I will be adding a screenshot of the database diagram, leave space in the instructions for a reference to this screenshot of the database diagram, it will be important for the next sprint. The STORM project is an acronym for Setup Teardown Operations Reporting Manager and is meant as a simple to use application for machine operators on the shopfloor of the factory. The machine currently logs/reports the Production progress but not the Setup and Teardown which only the supervisors/operators know about. The current progress of the project is that all the infrastructure is setup and ready to expand on the use cases. Add a section where the use cases can be explicitly laid out in the instructions md. There is also going to be a need for testing. I want the instructions to use a TDD. Example: the table data should always be grouped in pairs of 3, 1 work order having 3 processes. The ultimate goal of adding copilot instructions is for this: the development workflow currently split between windows and desktop. The target platform is windows. That means every axaml file should have a corresponding xaml file in the windows project. They should work identically, as per the choice to keep the logic in the viewmodel and the view strictly visual. See the box search example to FilterOperations that is displayed by the view. No logic in the view. With the target platform being windows the choices made when developing on the desktop side should be very strict to follow as closely to the WPF standard and not use too many Avalonia features that can not be translated to WPF. The styling currently is sparse as that is one of the aspects that does not easily transfer from Avalonia to WPF. Preferably the styling will only be made on WPF. Your job will be to keep the WPF up to date with and even ahead of the Avalonia. Currently the avalonia is ahead with features like the SearchBox and FilterItems sidebar.

### What Copilot Did
Added to `copilot-instructions.md`:
- STORM acronym + shopfloor purpose
- Opcenter.Database clarification (vendor DLL, Windows-only, not yet implemented)
- DB diagram placeholder (see `db_diagram.png` in `.github/`)
- Development workflow section: WPF = target platform, Desktop (Avalonia) = prototype
- axaml/xaml parity table
- "No logic in views" rule
- Styling guidance (WPF first, Avalonia features to avoid)
- Use cases section (UC-01 to UC-04 initially)
- TDD section with the groups-of-3 rule

---

## Session 3 — UC-01 Implementation Plan

### User Prompt
> Create a plan for implementing the UC-01 with the rule.

### What Copilot Did
- Analysed codebase for current state of mock data, test project, and WPF Sidebar
- Read `Csharp/Services/DatabaseService.cs` from the `main` branch to understand the real DB schema
- Confirmed process name in real DB is `"Running"` (not `"Production"`)
- Created a 6-phase plan saved to session `plan.md`:
  - Phase 0: Create feature branch
  - Phase 1: Add `ProcessType` constants to Domain
  - Phase 2: Create `STORM.Tests` xUnit project
  - Phase 3: Enrich `MockDatabaseService` with 3 WOs × 3 processes
  - Phase 4: Write failing tests (TDD red)
  - Phase 5: Make tests pass (TDD green)
  - Phase 6: Add SearchBox parity to WPF Sidebar

---

## Session 4 — Real DB Schema Discovery

### User Prompt
> Confirm that the file you checkout on main branch was this: /Users/felix/RiderProjects/GetStartedApp/Csharp/Services/DatabaseService.cs

### User Follow-up (provided file contents)
```csharp
namespace Csharp.Services {
  public class DatabaseService {
    public static List<WorkOrderMachine> LoadData() {
      DbHelper dbHelper = new DbHelper("Server=VW018200;Database=OpcenterMasterDb;...");
      using (var context = dbHelper.CreateMasterDbContext()) {
        var data = context.Operations.ToList();
        var first = data.First();
        var firstMachine = first.OperationName.Split(' ').First();
        var floor = context.ShopFloorData.ToList();
        var firstFloor = floor.Find(x => x.OrderNo == first.OrderNo);
        var res = firstFloor?.OperationProgress;
        // ...
      }
    }
  }
}
```

### What Copilot Learned
- Real DB tables: `Operations`, `ShopFloorData`, `Notifications`, `OrdersResourceData`, `OperationAlternatives`, `OrdersSecondaryConstraintData`, `SecondaryConstraints`, `PrimaryResources`
- Machine name = first word of `Operations.OperationName`
- Process type = `Operations.OperationDescription` (value: `"Running"`)
- Progress = `ShopFloorData.OperationProgress`

---

## Session 5 — UC-01 Full Implementation (TDD)

### User Prompt
*(User approved plan and said "get to work")*

### What Copilot Did

**Phase 0:** Created branch `feature/uc-01-view-active-work-orders` from `STORM`.

**Phase 1:** Created `Domain/ProcessType.cs`:
```csharp
public static class ProcessType {
    public const string Setup = "Setup";
    public const string Running = "Running";
    public const string Teardown = "Teardown";
    public static readonly IReadOnlyList<string> Ordered = new[] { Setup, Running, Teardown };
}
```

**Phase 2:** Created `STORM.Tests/STORM.Tests.csproj` — xUnit + Moq + coverlet. Added to `STORM.sln` under a `Tests` solution folder. Referenced Domain, Logic, Infrastructure.Mock.

**Phase 3:** Enriched `MockDatabaseService` — 3 work orders × 3 processes = 9 rows. Used `ProcessType` constants. `Progress = 0` for Setup/Teardown.

**Phase 4 + 5:** Wrote 6 xUnit tests (TDD):
- `MockDatabaseService_Returns_MultipleWorkOrders`
- `MockDatabaseService_EachWorkOrder_HasExactlyThreeProcesses`
- `MockDatabaseService_Processes_AreInCorrectOrder`
- `MockDatabaseService_RunningProcess_HasProgress`
- `MainViewModel_FilteredOperations_ContainsAllRows_Initially`
- `MainViewModel_ApplyFilter_FiltersCorrectly`

All 6 tests passed.

**Phase 6:** Added SearchBox to `Windows/Controls/Sidebar.xaml` (it was missing entirely from WPF). Fixed broken `DataTrigger`/`IsParent` binding. Aligned `ClickCommand` naming. Added design-time `DataContext`.

**Commit:** `feat(uc-01): TDD implementation — 3 WOs × 3 processes, WPF Sidebar SearchBox parity`

---

## Session 6 — WPF DataContext Isolation Bug Fix

### User Prompt
> There is no way for you to test this, but when I run the windows version with the new sidebar - the SearchBox does execute the ApplyFilter function and FilteredOperations shrink and grow accordingly but the OperationsTable view does not change. Investigate why this could be and apply a fix.

### Root Cause Diagnosed by Copilot
Every WPF `UserControl` constructor was calling `DataContext = new MainViewModel()` — creating 4 **isolated** ViewModel instances:
- `MainWindow.xaml.cs`
- `Sidebar.xaml.cs`
- `OperationsTable.xaml.cs`
- `PageTitle.xaml.cs`

The Sidebar mutated its own VM instance. OperationsTable was bound to a completely different instance. So filtering worked in one VM but the DataGrid watched another.

### Fix Applied
Removed `DataContext = new MainViewModel()` from all 4 code-behind constructors. Controls now inherit DataContext from `MainWindow`, which receives the single DI-resolved `MainViewModel` singleton from `App.xaml.cs`.

```csharp
// App.xaml.cs — the ONLY place DataContext is set
var mainWindow = serviceProvider.GetRequiredService<MainWindow>();
mainWindow.DataContext = serviceProvider.GetService<MainViewModel>();
```

**Commit:** `fix(wpf): remove duplicate DataContext instantiation in UserControl constructors`

All 6 tests remained green after fix.

---

## Session 7 — Supervisor Use Cases (UC-05 to UC-18)

### User Prompt
> Create as many use cases you can for what a supervisor might want to in order to update the Progress on a process with a corresponding work order. You are allowed to get creative like a machine has started but without a work order and then the supervisor has to input a corresponding work order for that machine process progress. Think long and hard. Create a persona of a machine supervisor at the shopfloor. Incorporate the database schema [db_diagram.png]

### What Copilot Did
Added to `copilot-instructions.md`:

**Supervisor Persona — Marco de Vries**
- 51 years old, 22 years shopfloor experience
- Oversees 10–14 machines across three sections: Inner Liner, Carcass, Tensil
- Works 06:00–14:00 shift, carries a ruggedized tablet, wears gloves
- ~10 seconds of attention per interaction before an alarm pulls him away
- Core frustration: Setup/Teardown are invisible to MES without manual entry

**New Use Cases (all grounded in DB schema):**

| UC | Title | Key DB Fields |
|---|---|---|
| UC-05 | Machine running without a linked work order | `ShopFloorData.ActualResource`, `OrderNo` |
| UC-06 | Update Setup progress mid-way | `OperationProgress`, `LastDeclarationDate` |
| UC-07 | Setup complete → QC hold or Production ready | `Operations.QualityWaitingTime` |
| UC-08 | Machine substitution via alternatives | `OperationAlternatives`, `ActualResource` |
| UC-09 | Co-production (2 machines, 1 work order) | `Operations.CoProduction` |
| UC-10 | Override machine-reported Production progress | `OperationProgress`, `TotalQuantityProduced` |
| UC-11 | Setup on hold — material constraint | `SecondaryConstraints.MaximumQuantityAvailable` |
| UC-12 | Teardown start confirmation after Production | `ActualOperationStartDate` (Teardown) |
| UC-13 | Retroactive Setup completion with backdate | `LastDeclarationDate` |
| UC-14 | Partial Teardown at shift end (handover) | `OperationProgress` (Teardown) |
| UC-15 | Work order fully complete — archive it | `OperationCompletionDate` |
| UC-16 | Multiple OperationNo per work order | `Operations.OperationNo` |
| UC-17 | Batch quantity discrepancy flag | `TotalQuantityProduced`, `BatchTime` |
| UC-18 | Reel assignment before Setup starts | `ActualReel`, `ActualFamilyReel` |

**Commit:** `docs: expand use cases UC-05 through UC-18 with supervisor persona`

---

## Session 8 — Conversation Log (this file)

### User Prompt
> log this entire conversation for academic integrity in a markdown file in the .github folder.

### What Copilot Did
- Switched to `feature/uc-01-view-active-work-orders` branch
- Created this file: `.github/conversation-log.md`

---

## Key Architectural Decisions Made With AI Assistance

| Decision | Rationale | Session |
|---|---|---|
| `ProcessType` constants in Domain | Avoid string drift across services, tests, and VMs | 3 |
| `Progress = 0` (not `-1`) for unstarted processes | Semantic clarity; `-1` is not a valid percentage | 5 |
| Dictionary preserves insertion order (.NET 5+) | Ordering tests pass without explicit sort; a known .NET behaviour | 5 |
| Remove `DataContext` from UserControl constructors | WPF DI pattern: only the Window sets DataContext via DI root | 6 |
| Groups-of-3 enforced as a test rule | Ensures data integrity contract between service and ViewModel | 5 |
| WPF Sidebar SearchBox binds to `SearchText` with `UpdateSourceTrigger=PropertyChanged` | Matches Avalonia behaviour; real-time filtering without button | 5–6 |

---

## Files Created or Modified by AI

| File | Action | Session |
|---|---|---|
| `.github/copilot-instructions.md` | Created + enriched | 1–2, 7 |
| `Domain/ProcessType.cs` | Created | 5 |
| `STORM.Tests/STORM.Tests.csproj` | Created | 5 |
| `STORM.Tests/MockDatabaseServiceTests.cs` | Created | 5 |
| `STORM.Tests/MainViewModelTests.cs` | Created | 5 |
| `Infrastructure.Mock/Services/MockDatabaseService.cs` | Modified | 5 |
| `Infrastructure.Windows/Services/DatabaseService.cs` | Modified | 5 |
| `Desktop/Controls/Sidebar.axaml` | Modified (ClickCommand fix) | 5 |
| `Windows/Controls/Sidebar.xaml` | Modified (SearchBox added) | 5 |
| `Windows/MainWindow.xaml.cs` | Modified (DataContext removed) | 6 |
| `Windows/Controls/Sidebar.xaml.cs` | Modified (DataContext removed) | 6 |
| `Windows/Controls/OperationsTable.xaml.cs` | Modified (DataContext removed) | 6 |
| `Windows/Controls/PageTitle.xaml.cs` | Modified (DataContext removed) | 6 |
| `STORM.sln` | Modified (Tests project added) | 5 |
| `.github/conversation-log.md` | Created | 8 |
