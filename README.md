# STORM — Setup/Teardown Operations Reporting Manager

Desktop application for manually reporting Setup and Teardown progress against active work orders.

## Run
```bash
    dotnet run --project Desktop
    dotnet run --project Windows
```
## Structure

Desktop and Windows share Logic (ViewModels) and Domain (interfaces, enums, models).
They differ only in their IDataService binding:

1. Windows uses Infrastructure.Windows — DatabaseService against the Opcenter test database
2. Desktop uses Infrastructure.Mock — MockDatabaseService with in-memory data


