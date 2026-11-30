
# State and Storage

## Project
Student Task Manager

## UML State Diagram

```mermaid
stateDiagram-v2
    [*] --> Launching
    Launching --> Dashboard: Load saved tasks
    Launching --> Editing: Restore draft if available

    Dashboard --> TaskList: View tasks
    TaskList --> Editing: Add or edit task
    TaskList --> TaskDetails: Select task

    Editing --> Editing: Save draft snapshot
    Editing --> TaskList: Save task to SQLite
    Editing --> TaskList: Cancel and clear draft

    TaskDetails --> TaskList: Complete or delete task
    TaskDetails --> Editing: Edit task

    Dashboard --> Background: Deactivated
    TaskList --> Background: Deactivated
    Editing --> Background: Save draft
    TaskDetails --> Background: Deactivated

    Background --> Active: Resume
    Active --> Dashboard: Restore dashboard
    Active --> TaskList: Restore list
    Active --> Editing: Restore draft
    Active --> TaskDetails: Restore selected task

    Background --> ProcessDead: OS kills process
    ProcessDead --> Launching: Relaunch
```

## State Classification

| State | Storage |
|---|---|
| Keyboard visibility | Transient UI state |
| Selected task ID | Snapshot |
| Current screen | Snapshot |
| Unsaved task draft | Snapshot |
| Filter selection | Snapshot |
| Saved tasks | SQLite |
| Task completion status | SQLite |

## Snapshot

The snapshot will contain:

- Version number.
- Current screen.
- Selected task ID.
- Draft title and description.
- Draft deadline and priority.
- Draft category.
- Selected filter.

The snapshot will be serialized as JSON and stored
using MAUI Preferences.

## SQLite Storage

SQLite will store permanent task records:

- Task ID.
- Title.
- Description.
- Category.
- Due date.
- Priority.
- Completion status.
- Creation date.

SQLite is suitable for structured data, offline
storage, filtering, and CRUD operations.

## Save Points

- Save the draft when the user changes task data.
- Save the snapshot when the app is deactivated.
- Save completed task records immediately to SQLite.
- Clear the draft after successful saving or cancellation.

## Recovery

When the application restarts, it will:

1. Load saved tasks from SQLite.
2. Read and validate the snapshot version.
3. Restore the previous screen and draft if valid.
4. Return to the dashboard if the snapshot is invalid.

The application will not depend on the Destroying
event to save important data.

## Architecture

The application will use MVVM and storage interfaces
to separate UI logic from persistent storage.

- View: XAML pages.
- ViewModel: State and commands.
- Model: Task and snapshot records.
- ITaskRepository: SQLite operations.
- IDraftStore: Snapshot save and restore.

## Planned Tests

- Restore a draft after process death.
- Preserve tasks after restarting the application.
- Handle invalid snapshot versions.
- Verify offline functionality.
- Verify task creation, editing, and deletion.
```
