# Classroom Module - Curriculum Pattern Migration

## Pattern Overview (From CurriculumsController & CreateCurriculumHandler)

### 1. **Command/Query Return Types**
- Handlers return **RAW types**: `Guid`, `bool`, `List<T>`, `(List<T>, int)`, `T`, `T?`
- Controllers **WRAP results** in: `ValueDataResponse<T>`, `ListDataResponse<T>`, `PaginatedListResponse<T>`

### 2. **ICommand/IQuery Properties**
```csharp
public Guid CommandId { get; } = Guid.NewGuid();          // get-only
public DateTime Timestamp { get; } = DateTime.UtcNow;     // get-only
public string? CorrelationId { get; set; }                // set-only
public Guid? TenantId { get; set; }                       // Guid? not string
```

### 3. **Error Handling**
- Handlers: Throw exceptions for validation errors
- Controllers: NO try-catch blocks (let middleware handle)
- Controllers: Check null/false and return NotFound/BadRequest with wrapped responses

### 4. **Controller Pattern**
```csharp
[HttpPost]
public async Task<ActionResult<ValueDataResponse<Guid>>> Create(
    [FromBody] CreateRequest request,
    CancellationToken cancellationToken)
{
    _logger.LogInformation("Creating...");
    
    var command = new CreateCommand
    {
        Property1 = request.Property1,
        Property2 = request.Property2
    };
    
    var id = await _commandDispatcher.DispatchAsync(command, cancellationToken);
    
    return CreatedAtAction(nameof(GetById), new { id }, 
        ValueDataResponse<Guid>.Success(id, "Created successfully"));
}
```

### 5. **Handler Pattern**
```csharp
public class CreateHandler : ICommandHandler<CreateCommand, Guid>
{
    private readonly IRepository _repo;
    
    public CreateHandler(IRepository repo) => _repo = repo;
    
    public async Task<Guid> HandleAsync(CreateCommand request, CancellationToken cancellationToken = default)
    {
        // Validation - throw exceptions
        if (condition) throw new Exception("Validation message");
        
        // Business logic
        var entity = new Entity { ... };
        
        await _repo.AddAsync(entity);
        await _repo.SaveChangesAsync();
        
        return entity.Id;
    }
}
```

## Changes Needed for Classroom Module

### Files to Update:

1. ✅ **CreateClassroomCommand.cs** - DONE
2. **UpdateClassroomCommand.cs** - Update properties
3. **SoftDeleteClassroomCommand.cs** - Update properties  
4. **ScheduleClassroomCommand.cs** - Update properties
5. **CancelClassroomCommand.cs** - Update properties
6. **GetAllClassroomsQuery.cs** - Update properties & return type
7. **GetPaginatedClassroomsQuery.cs** - Update properties & return type
8. **GetClassroomByIdQuery.cs** - Update properties & return type
9. **GetClassroomSummaryQuery.cs** - Update properties & return type
10. **All 9 Handlers** - Update to return raw types
11. **ClassroomsController.cs** - Update to match Curriculum pattern

## Implementation Status:
- [ ] Commands updated
- [ ] Queries updated
- [ ] Handlers updated
- [ ] Controller updated
