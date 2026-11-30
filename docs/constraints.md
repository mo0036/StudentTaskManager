
# Project Constraints

## Student Task Manager

### 1. Network
Students may have limited or unstable internet access.

Design implication:
The application will work offline and store tasks
locally using SQLite.

### 2. Memory
Mobile devices have limited memory, and Android
may terminate the application in the background.

Design implication:
Save tasks immediately to persistent storage
and avoid keeping unnecessary data in memory.

### 3. Screen Size
Students may use phones and tablets with
different screen sizes and orientations.

Design implication:
Use adaptive Grid layouts with single-column
and two-column visual states.

## Additional Considerations

- Avoid unnecessary background processing.
- Support large font sizes and accessibility.
- Use lightweight UI components.
- Preserve saved tasks after application restart.
- Target Android as the initial platform.
