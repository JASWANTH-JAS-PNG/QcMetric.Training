# Classroom Module - Final Implementation Checklist

## ✅ COMPLETED:
1. All Commands updated to return raw types (`Guid`, `bool`)
2. All Queries updated to return raw types (`List<T>`, `(List<T>, int)`, `T`, `T?`)
3. All ICommand/IQuery properties standardized:
   - `public Guid CommandId/QueryId { get; } = Guid.NewGuid();`
   - `public DateTime Timestamp { get; } = DateTime.UtcNow;`
   - `public string? CorrelationId { get; set; }`
   - `public Guid? TenantId { get; set; }`

## ❌ REMAINING TASKS:

### 1. Fix Controller Imports
**File:** `QcMetric.Training.API/Controllers/V1/ClassroomsController.cs`

Remove:
```csharp
using QcMetric.Training.Application.Common.CQRS;
using QcMetric.Training.Application.Common.CQRS.Queries;
using QcMetric.Training.Application.Common.Interfaces;
```

### 2. Fix UpdateClassroomRequest
The controller tries to access `request?.Trainers` but `UpdateClassroomRequest` has `TrainerIds` instead.

### 3. Fix All 9 Handlers

Each handler needs:
- Remove invalid imports (`QcMetric.Platform.Core.TenantContext`, etc.)
- Use `QcMetric.Platform.Abstractions.Handlers` for `ICommandHandler`/`IQueryHandler`
- Use `QcMetric.Platform.Security.Context` for `ITenantContext`
- Return types must match Commands/Queries exactly

#### Handler Return Type Matrix:
| Handler | Should Return |
|---------|---------------|
| CreateClassroomCommandHandler | `Guid` |
| UpdateClassroomCommandHandler | `bool` |
| SoftDeleteClassroomCommandHandler | `bool` |
| ScheduleClassroomCommandHandler | `bool` |
| CancelClassroomCommandHandler | `bool` |
| GetAllClassroomsQueryHandler | `List<ClassroomListDto>` |
| GetPaginatedClassroomsQueryHandler | `(List<ClassroomListDto> Items, int TotalCount)` |
| GetClassroomByIdQueryHandler | `ClassroomDto?` |
| GetClassroomSummaryQueryHandler | `ClassroomSummaryDto` |

### 4. Fix Repository Imports
**File:** `QcMetric.Training.Infrastructure/Repositories/ClassroomRepository.cs`

Change:
```csharp
using QcMetric.Platform.Core.TenantContext; // ❌ WRONG
```

To:
```csharp
using QcMetric.Platform.Security.Context; // ✅ CORRECT
```

## Next Steps:
1. I'll update all handlers to match the Curriculum pattern exactly
2. Fix controller imports
3. Build and test

Would you like me to proceed with updating all the handlers now?
