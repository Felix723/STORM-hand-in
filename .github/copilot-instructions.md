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

## Use Cases

> These are the planned operator-facing use cases for STORM. Expand this section as use cases are implemented.

### UC-01 — View all active work orders
An operator opens the app and sees a table of all active work orders, each showing three rows: **Setup**, **Production**, and **Teardown** for that work order.

**Rule:** The operations table must always group rows in sets of 3 per work order — one row per process (Setup, Production, Teardown). A work order with missing processes is considered invalid data.

### UC-02 — Filter by work order, machine, or process
The operator uses the sidebar tree to narrow the table to a specific work order, machine group, or process type.

### UC-03 — Search across all fields
The operator types in the search box to filter the table by any text across all visible columns (work order, process, machine, status).

### UC-04 — Report Setup or Teardown progress
The operator edits the **Progress** field for a Setup or Teardown row. When progress is set, the Status updates automatically (`Pending` → `Started` → `Finished`) and the change is persisted to the database.

> ⬜ UC-05 and beyond — to be defined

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
