namespace AvaloniaApplication2;

[Route("api/[controller]")]
[ApiController]
public class AssignmentsController : ControllerBase
{
    private readonly _1135InventorySystemContext _context;
    
    public AssignmentsController(_1135InventorySystemContext context)
    {
        _context = context;
    }

    [HttpPost(Name = "/api/assignments")]
    public async Task<ActionResult> CreateAssignment([FromBody] CreateAssignmentRequest request)
    {
        var equipment = await _context.Equipment.FindAsync(request.EquipmentId);
        if (equipment == null)
            return NotFound("Equipment not found");

        var accountantIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        int accountantId = int.Parse(accountantIdClaim);

        var previousUserId = equipment.AssignedToUserId;

        equipment.AssignedToUserId = request.EmployeeId;
        equipment.DateAssigned = DateTime.UtcNow;
        equipment.Status = "Assigned";

        var history = new AssignmentHistory
        {
            EquipmentId = request.EquipmentId,
            PreviousUserId = previousUserId,
            NewUserId = request.EmployeeId,
            AssignedByAccountantId = accountantId,
            AssignmentDate = DateTime.UtcNow,
            Action = "Assign",
            Reason = request.Reason
        };

        _context.AssignmentHistories.Add(history);
        _context.Equipment.Update(equipment);
        await _context.SaveChangesAsync();

        return Ok(history);
    }

    [HttpPost("{id}/return", Name = "/api/assignments/{id}/return")]
    public async Task<ActionResult> ReturnAssignment(int id, [FromBody] ReturnRequest request)
    {
        var equipment = await _context.Equipment.FindAsync(id);
        if (equipment == null)
            return NotFound("Equipment not found");

        var accountantIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        int accountantId = int.Parse(accountantIdClaim);

        var previousUserId = equipment.AssignedToUserId;

        equipment.AssignedToUserId = null;
        equipment.DateAssigned = null;
        equipment.Status = "Available";

        var history = new AssignmentHistory
        {
            EquipmentId = id,
            PreviousUserId = previousUserId,
            NewUserId = previousUserId ?? 0,
            AssignedByAccountantId = accountantId,
            AssignmentDate = DateTime.UtcNow,
            Action = "Return",
            Reason = request.Reason
        };

        _context.AssignmentHistories.Add(history);
        _context.Equipment.Update(equipment);
        await _context.SaveChangesAsync();

        return Ok(history);
    }

    [HttpGet("history", Name = "/api/assignments/history")]
    public async Task<ActionResult<List<AssignmentHistoryDTO>>> GetAssignmentHistory(
        [FromQuery] int? equipmentId,
        [FromQuery] int? employeeId)
    {
        var query = _context.AssignmentHistories
            .Include(h => h.Equipment)
            .Include(h => h.PreviousUser)
            .Include(h => h.NewUser)
            .Include(h => h.AssignedByAccountant)
            .AsQueryable();

        if (equipmentId.HasValue)
            query = query.Where(h => h.EquipmentId == equipmentId);

        if (employeeId.HasValue)
            query = query.Where(h => h.PreviousUserId == employeeId || h.NewUserId == employeeId);

        var history = await query
            .OrderByDescending(h => h.AssignmentDate)
            .Select(h => new AssignmentHistoryDTO
            {
                Id = h.Id,
                EquipmentId = h.EquipmentId,
                EquipmentName = h.Equipment.Name,
                InventoryNumber = h.Equipment.InventoryNumber,
                PreviousUserId = h.PreviousUserId,
                PreviousUserName = h.PreviousUser != null ? h.PreviousUser.FullName : null,
                NewUserId = h.NewUserId,
                NewUserName = h.NewUser.FullName,
                AssignedByAccountantId = h.AssignedByAccountantId,
                AssignedByAccountantName = h.AssignedByAccountant.FullName,
                AssignmentDate = h.AssignmentDate,
                Action = h.Action,
                Reason = h.Reason
            })
            .ToListAsync();

        return Ok(history);
    }

    [HttpGet("current", Name = "/api/assignments/current")]
    public async Task<ActionResult<List<CurrentAssignmentDTO>>> GetCurrentAssignments()
    {
        var assignments = await _context.Equipment
            .Where(e => e.AssignedToUserId != null && e.IsActive == true)
            .Include(e => e.AssignedToUser)
            .Select(e => new CurrentAssignmentDTO
            {
                EquipmentId = e.Id,
                EquipmentName = e.Name,
                InventoryNumber = e.InventoryNumber,
                Category = e.Category,
                EmployeeId = e.AssignedToUserId ?? 0,
                EmployeeName = e.AssignedToUser != null ? e.AssignedToUser.FullName : null,
                DateAssigned = e.DateAssigned,
                Status = e.Status
            })
            .ToListAsync();

        return Ok(assignments);
    }
}