# Copilot Instructions

## Project Overview

**STORM** — *Setup Teardown Operations Reporting Manager*

A shopfloor application for machine operators and supervisors. Machines already report Production progress automatically. STORM fills the gap by letting operators manually report **Setup** and **Teardown** progress for each work order. The goal is a simple, focused UI that operators can use without training.

The current state of the project is that all infrastructure is in place and the application is ready to have use cases built on top of it.

## Build & Run

```bash
# Build entire solution
dotnet build STORM.sln
`
# Run the cross-platform Avalonia desktop app (works on macOS/Linux/Windows)
dotnet run --project Desktop

# Run the WPF app (Windows only — the production target)
dotnet run --project Windows
```

## Architecture

The solution (`STORM.sln`) is split into two groups:

**Core** — platform-independent:
- `Domain` — interfaces (`IDataService`, `IOperation`, `ITreeItem`) and their concrete implementations (`FilterTreeItem`, `OperationProgress`). No dependencies on other local projects.
- `Logic` — contains `MainViewModel` and `ViewModelBase`. Depends on `Domain` and `Infrastructure.Mock`.
- `Infrastructure.Mock` — in-memory `MockDatabaseService` implementing `IDataService`. Used by `Desktop` and for development on non-Windows machines.
- `Infrastructure.Windows` — `DatabaseService` implementing `IDataService` against the factory database. References `Opcenter.Database`, a vendor-supplied DLL for the factory's SQL Server. **Not yet implemented** — the real database queries are the next integration step.

**Client** — two UI frontends sharing the same `Logic` layer:
- `Desktop` — Avalonia 11 cross-platform app. Always wired to `MockDatabaseService`. Used as a development prototype.
- `Windows` — WPF app (`net8.0-windows`). **The production target.** Will be wired to `DatabaseService` once implemented.

Dependency flow: `Desktop`/`Windows` → `Logic` → `Domain` ← `Infrastructure.*`

### Database Schema

> 📷 [db_diagram](/Users/felix/RiderProjects/GetStartedApp/.github/db_diagram.png)
>
> The factory database schema is central to implementing `DatabaseService` in `Infrastructure.Windows`. Refer to this diagram when writing any SQL queries or mapping domain models to database tables.

## Development Workflow

### WPF is the production target; Avalonia is the prototype

Every `.axaml` file in `Desktop` must have a corresponding `.xaml` file in `Windows` with identical functionality. The current parity map:

| Desktop (`.axaml`) | Windows (`.xaml`) | Status |
|---|---|---|
| `Desktop/Views/MainWindow.axaml` | `Windows/MainWindow.xaml` | ✅ In sync |
| `Desktop/Controls/Header.axaml` | `Windows/Controls/Header.xaml` | ✅ In sync |
| `Desktop/Controls/PageTitle.axaml` | `Windows/Controls/PageTitle.xaml` | ✅ In sync |
| `Desktop/Controls/OperationsTable.axaml` | `Windows/Controls/OperationsTable.xaml` | ✅ In sync |
| `Desktop/Controls/Sidebar.axaml` | `Windows/Controls/Sidebar.xaml` | ⚠️ Desktop ahead — SearchBox missing in WPF |

**When Copilot adds or changes a feature in `Desktop`, the same change must be made in `Windows` in the same response.** WPF is the delivery vehicle; Desktop is the sandbox.

### No logic in views

All filtering, searching, and state lives in `MainViewModel`. Views bind to it and display what they are given. The SearchBox in `Desktop/Controls/Sidebar.axaml` is the reference example — it binds `Text="{Binding SearchText}"` and the ViewModel does the rest. Views must not contain any logic, code-behind state, or event handlers that manipulate data.

### Styling

Styling is intentionally minimal because Avalonia and WPF style syntax does not transfer cleanly between the two. **All styling work should be done in the WPF project first.** Avalonia styles may be added afterward to match. Do not use Avalonia-specific styling features (e.g., `Classes`, `:is()` selectors, `ControlTheme`) if an equivalent WPF pattern does not exist.

### Avalonia-specific features to avoid

When writing code for the `Desktop` project, avoid features that have no direct WPF equivalent:
- `TreeDataTemplate` → use patterns compatible with WPF's `HierarchicalDataTemplate`
- Compiled binding syntax (`x:DataType`) — keep bindings standard where possible
- Avalonia `Styles` with pseudo-class selectors — use `DataTrigger`/`Trigger` patterns instead

## Supervisor Persona

**Marco de Vries — Senior Machine Supervisor, Flexible Pipe Plant**

Marco is 51, has 22 years on the shopfloor, and oversees 10–14 machines across three sections: Inner Liner, Carcass, and Tensil. He works the 06:00–14:00 shift. He carries a ruggedized tablet and moves between machines constantly. He does not sit at a desk. He wears gloves. He has about 10 seconds of attention per screen interaction before a machine alarm or a colleague pulls him away.

His core frustration: the factory MES system auto-logs Production progress (the machine does it), but **Setup and Teardown are invisible to the system** unless he or his team manually enters them. This means planning, maintenance scheduling, and shift handovers are based on incomplete data. STORM is his tool for closing that gap.

**What Marco cares about:**
- Is the Setup on time? (It often runs long and delays Production start)
- Which work order is this machine actually running? (Machines sometimes start without a confirmed order)
- Did the outgoing shift finish Teardown or just leave it? (Affects machine availability for next order)
- Are all three phases of a work order accounted for at end-of-shift?

---

## Use Cases

> Grounded in the DB schema. Key tables: `Operations` (planned), `ShopFloorData` (actual execution), `Notifications` (timing), `OrdersResourceData` (planned machine), `OperationAlternatives` (fallback machines), `OrdersSecondaryConstraintData` / `SecondaryConstraints` (material constraints).

### UC-01 — View all active work orders ✅
An operator opens the app and sees a table of all active work orders, each showing three rows: **Setup**, **Running**, and **Teardown** for that work order.

**Rule:** The operations table must always group rows in sets of 3 per work order — one row per process (Setup, Running, Teardown). A work order with missing processes is considered invalid data.

---

### UC-02 — Filter by work order, machine, or process ✅
The operator uses the sidebar tree to narrow the table to a specific work order, machine group, or process type.

---

### UC-03 — Search across all fields ✅
The operator types in the search box to filter the table by any text across all visible columns (work order, process, machine, status).

---

### UC-04 — Report Setup or Teardown progress ✅
The operator edits the **Progress** field for a Setup or Teardown row. When progress is set, the Status updates automatically (`Pending` → `Started` → `Finished`) and the change is persisted to `ShopFloorData.OperationProgress`.

---

### UC-05 — Machine running without a linked work order
Marco walks past Tensil-07. The machine is clearly running — `ShopFloorData.ActualOperationStartDate` is set and `ActualResource` identifies the machine — but the `OrderNo` either does not match any active `Operations` record or is missing entirely. This happens when a operator starts a machine before the planner has confirmed the order in the MES.

STORM surfaces this as a flagged row: *"Machine running — no confirmed work order."* Marco taps the row, searches for the correct work order from the active `Operations` list, and links it. STORM writes the correct `OrderNo` and `OperationNo` back to `ShopFloorData`.

**DB fields:** `ShopFloorData.ActualResource`, `ShopFloorData.OrderNo`, `Operations.OrderNo`, `Notifications.ResourceScheduled`

---

### UC-06 — Update Setup progress mid-way
Setup is not a single event — it can take 2–4 hours. Marco checks on Inner Liner-03 at 08:00 and estimates the setup is 60% done. He enters 60 in the progress field, which writes to `ShopFloorData.OperationProgress` for the Setup operation and stamps `LastDeclarationDate`. At end-of-shift this gives the incoming supervisor a concrete handover number rather than "started, no idea how far along."

**DB fields:** `ShopFloorData.OperationProgress`, `ShopFloorData.LastDeclarationDate`, `Notifications.SetupStart`

---

### UC-07 — Setup complete — confirm Production can start
Setup reaches 100%. If `Operations.QualityWaitingTime > 0`, Production cannot start immediately — the operation goes into a **Waiting for QC** state. STORM shows the Running row with status *"QC Hold"* until Marco (or a QC officer) clears it. Once cleared, the Running row becomes *"Ready to start"* and the machine operator can begin.

If `QualityWaitingTime == 0`, the Running process status automatically moves to *"Ready to start"* as soon as Setup is confirmed.

**DB fields:** `Operations.QualityWaitingTime`, `ShopFloorData.OperationProgress` (Setup row), `Notifications.StartTime`

---

### UC-08 — Machine substitution mid-operation
The planned machine for a work order (from `OrdersResourceData.PrimaryResourceName`) breaks down mid-Setup. An alternative machine is available in `OperationAlternatives` with a different `AlternativeTime`. Marco selects the replacement from a dropdown of available alternatives. STORM updates `ShopFloorData.ActualResource` to the new machine and adjusts the displayed estimated completion time based on `AlternativeTime`.

**DB fields:** `OrdersResourceData.PrimaryResourceName`, `OperationAlternatives.AlternativeName` / `AlternativeTime`, `ShopFloorData.ActualResource`

---

### UC-09 — Co-production: two machines running the same work order
`Operations.CoProduction` is true. Two machines are simultaneously producing the same work order on different sections. Both have separate `ShopFloorData` rows. STORM shows them as two Running rows under the same work order group. Marco can report progress on each independently. The work order's Running status is only `Finished` when **both** machines reach 100%.

**DB fields:** `Operations.CoProduction`, `ShopFloorData` (two rows, same `OrderNo`/`OperationNo`, different `ActualResource`)

---

### UC-10 — Override incorrect machine-reported Production progress
The machine auto-reported 85% complete (`ShopFloorData.OperationProgress = 85`). But a quality check failed and 20% of the batch must be redone. Marco corrects the progress to 65. STORM writes the corrected value and stamps `LastDeclarationDate`. A correction flag distinguishes manual overrides from machine-reported values.

**DB fields:** `ShopFloorData.OperationProgress`, `ShopFloorData.LastDeclarationDate`, `ShopFloorData.TotalQuantityProduced`

---

### UC-11 — Setup on hold — material constraint not met
Setup has started but a required secondary material (e.g., a specific reel type from `OrdersSecondaryConstraintData`) is not available — `SecondaryConstraints.MaximumQuantityAvailable` is 0. Marco marks Setup as *"On Hold — awaiting material"*. The status is visible to planners. When the material arrives and the constraint is resolved, Marco resumes and updates progress.

**DB fields:** `SecondaryConstraints.MaximumQuantityAvailable`, `OrdersSecondaryConstraintData.ConstraintType` / `QuantityToUse`, `ShopFloorData.OperationProgress`

---

### UC-12 — Teardown start confirmation after Production completes
Production hits 100% (machine auto-reports). STORM prompts Marco: *"Production complete on [WO]. Mark Teardown as started?"* He confirms with one tap. STORM sets the Teardown row to *"Started"* (progress = 1%), records `ActualOperationStartDate` for Teardown, and moves the work order to the Teardown phase visually.

Without this, Teardown silently stays *"Pending"* and nobody knows if the machine has been cleared.

**DB fields:** `ShopFloorData.OperationProgress` (Running = 100), `ShopFloorData.ActualOperationStartDate` (Teardown row), `Notifications.StartTime`

---

### UC-13 — Retroactive Setup completion entry
At 13:45 Marco realises he forgot to log that the Carcass-02 Setup completed at 11:00. He enters progress = 100 and manually sets the completion time to 11:00. STORM writes `OperationProgress = 100` and `LastDeclarationDate = 11:00` rather than the current timestamp. This matters for calculating accurate Setup duration metrics.

**DB fields:** `ShopFloorData.OperationProgress`, `ShopFloorData.LastDeclarationDate`, `ShopFloorData.ActualOperationStartDate`

---

### UC-14 — Partial Teardown at shift end — handover entry
Shift ends at 14:00 but Teardown on Inner Liner-05 is only 40% done. The outgoing Marco enters 40 before leaving. The incoming supervisor sees the row immediately as *"Teardown in progress — 40%"* rather than *"Pending"*, and knows to continue rather than restart.

**DB fields:** `ShopFloorData.OperationProgress` (Teardown), `ShopFloorData.LastDeclarationDate`

---

### UC-15 — Work order fully complete — remove from active view
All three phases of a work order reach 100% (Setup ✅, Running ✅, Teardown ✅). STORM removes the work order group from the active table and archives it. Marco gets a brief confirmation toast. This keeps the table focused — only genuinely active work orders are shown.

**DB fields:** `ShopFloorData.OperationProgress` (all three rows = 100), `Operations.OperationCompletionDate`

---

### UC-16 — Multiple operations per work order — select specific operation step
A work order has multiple `OperationNo` entries (e.g., ops 10, 20, 30 representing sequential steps on different machine sections). STORM shows each `OperationNo` as a separate group of three rows. Marco must confirm he is reporting on the correct operation step — the operation name (`Operations.OperationName`) and section are shown clearly to avoid mis-entry.

**DB fields:** `Operations.OperationNo`, `Operations.OperationName`, `Operations.OperationDescription`, `ShopFloorData.OperationNo`

---

### UC-17 — Batch quantity discrepancy flag
`ShopFloorData.TotalQuantityProduced` after Production completes does not match the expected batch quantity derived from `OrdersResourceData.BatchTime` and `ResourceOpTime`. STORM highlights the row in amber. Marco acknowledges and adds a short note. The discrepancy is flagged for the quality team without blocking the Teardown step.

**DB fields:** `ShopFloorData.TotalQuantityProduced`, `OrdersResourceData.BatchTime`, `OrdersResourceData.ResourceOpTime`

---

### UC-18 — Reel assignment for a running operation
Before or during Setup, the operator must confirm which physical reel (`ActualReel`, `ActualFamilyReel`) is loaded on the machine. Marco selects from available reels (cross-referenced against `OperationAlternatives.SelectedReel`). This links the physical material to the work order and is required before Setup can be marked as started.

**DB fields:** `ShopFloorData.ActualReel`, `ShopFloorData.ActualFamilyReel`, `OperationAlternatives.SelectedReel`


## Testing (TDD)

There are currently no test projects. New use cases must be developed test-first. Add a test project referencing `Logic` and `Infrastructure.Mock`.

**Core invariants to test:**

- `MockDatabaseService.GetOperationsTableData()` must always return operations in groups of 3 per work order (Setup, Production, Teardown).
- When `OperationProgress.Progress` is set to a value between 0–100 (exclusive), `Status` must become `"Started"`.
- When `Progress >= 100`, `Status` must become `"Finished"`.
- When `Progress <= 0`, `Status` must become `"Pending"`.
- `MainViewModel.ApplyFilter()` must return only operations whose string representation contains the search text (case-insensitive).
- `MainViewModel.ApplyItemFilter()` must return all operations when the "Home" filter is selected.

## Key Conventions

### Swapping implementations via DI
The only place where `MockDatabaseService` vs `DatabaseService` is chosen is each app's `App` class (`Desktop/App.axaml.cs`, `Windows/App.xaml.cs`). To add a new data backend, implement `IDataService` in a new `Infrastructure.*` project and register it there.

```csharp
services.AddSingleton<IDataService, MockDatabaseService>(); // Desktop
services.AddSingleton<IDataService, DatabaseService>();      // Windows
```

### MVVM with CommunityToolkit.Mvvm source generators
- All ViewModels inherit `ViewModelBase` (which extends `ObservableObject`).
- Use `[ObservableProperty]` on **private** backing fields (named with a leading underscore). The generator creates the public property.
- Use `[NotifyPropertyChangedFor(nameof(...))]` to chain notifications to computed properties.
- Use `[RelayCommand]` on methods to expose them as `IRelayCommand` properties.
- Implement `partial void OnXxxChanged(...)` to react to property changes without manual event wiring.

```csharp
[ObservableProperty]
[NotifyPropertyChangedFor(nameof(FilteredTitle))]
private ITreeItem? _selectedMenuItem;

partial void OnSelectedMenuItemChanged(ITreeItem? value) { ... }
```

### Domain implementations are observable
`FilterTreeItem` and `OperationProgress` live in `Domain/Implementations` and use `[ObservableProperty]`/`[RelayCommand]` directly. They are not plain POCOs — they are designed to bind directly to the UI.

### Nullable reference types
Nullable is enabled across all projects. Treat `?` annotations seriously — don't suppress warnings with `!` unless genuinely safe.

### Filtering pattern in MainViewModel
`FilteredOperations` (`ObservableCollection`) is the UI-bound list. It is rebuilt from `_allOperations` by `ApplyFilter()` (text search) and `ApplyItemFilter()` (sidebar tree selection). Both methods clear and repopulate the collection rather than using `CollectionViewSource`.
