namespace AvaloniaApplication2;

oute("api/[controller]")]
[ApiController]
public class ReportsController : ControllerBase
{
    private readonly _1135InventorySystemContext _context;
    
    public ReportsController(_1135InventorySystemContext context)
    {
        _context = context;
    }

    [HttpGet("inventory-summary", Name = "/api/reports/inventory-summary")]
    public async Task<ActionResult<InventorySummaryReport>> GetInventorySummary(
        [FromQuery] int? employeeId,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate)
    {
        var query = _context.InventoryRecords
            .Include(r => r.Employee)
            .Include(r => r.Equipment)
            .AsQueryable();

        if (employeeId.HasValue)
            query = query.Where(r => r.EmployeeId == employeeId);

        if (startDate.HasValue)
            query = query.Where(r => r.InventoryDate >= startDate);

        if (endDate.HasValue)
            query = query.Where(r => r.InventoryDate <= endDate);

        var records = await query.ToListAsync();

        var summary = new InventorySummaryReport
        {
            TotalInventories = records.Count,
            StartDate = startDate,
            EndDate = endDate,
            EmployeeId = employeeId,
            
            ByCondition = records
                .GroupBy(r => r.EquipmentCondition)
                .Select(g => new ConditionSummary
                {
                    Condition = g.Key,
                    Count = g.Count(),
                    Percentage = Math.Round((double)g.Count() / records.Count * 100, 2)
                })
                .ToList(),
            
            ByPresence = new PresenceSummary
            {
                Present = records.Count(r => r.IsPresent),
                NotPresent = records.Count(r => !r.IsPresent),
                PresentPercentage = records.Count > 0 
                    ? Math.Round((double)records.Count(r => r.IsPresent) / records.Count * 100, 2) 
                    : 0
            },
            
            RecentInventories = records
                .OrderByDescending(r => r.InventoryDate)
                .Take(10)
                .Select(r => new InventoryRecordDTO
                {
                    Id = r.Id,
                    EquipmentId = r.EquipmentId,
                    EquipmentName = r.Equipment.Name,
                    InventoryNumber = r.Equipment.InventoryNumber,
                    EmployeeId = r.EmployeeId,
                    EmployeeName = r.Employee.FullName,
                    InventoryDate = r.InventoryDate,
                    EquipmentCondition = r.EquipmentCondition,
                    IsPresent = r.IsPresent,
                    Location = r.Location,
                    Comments = r.Comments
                })
                .ToList()
        };

        if (employeeId.HasValue)
        {
            summary.EmployeeName = records.FirstOrDefault()?.Employee?.FullName;
            
            summary.ByEquipment = records
                .GroupBy(r => r.EquipmentId)
                .Select(g => new EquipmentInventorySummary
                {
                    EquipmentId = g.Key,
                    EquipmentName = g.First().Equipment.Name,
                    InventoryNumber = g.First().Equipment.InventoryNumber,
                    InventoryCount = g.Count(),
                    LastInventoryDate = g.Max(r => r.InventoryDate),
                    LastCondition = g.OrderByDescending(r => r.InventoryDate).First().EquipmentCondition,
                    LastPresent = g.OrderByDescending(r => r.InventoryDate).First().IsPresent
                })
                .ToList();
        }

        return Ok(summary);
    }

    [HttpGet("missing-equipment", Name = "/api/reports/missing-equipment")]
    public async Task<ActionResult<List<MissingEquipmentReport>>> GetMissingEquipment(
        [FromQuery] bool includeResolved = false)
    {
        var equipmentWithLastInventory = await _context.Equipment
            .Where(e => e.IsActive == true)
            .Select(e => new
            {
                Equipment = e,
                LastInventory = _context.InventoryRecords
                    .Where(r => r.EquipmentId == e.Id)
                    .OrderByDescending(r => r.InventoryDate)
                    .FirstOrDefault()
            })
            .ToListAsync();

        var missingEquipment = equipmentWithLastInventory
            .Where(x => x.LastInventory != null && !x.LastInventory.IsPresent)
            .Select(x => new MissingEquipmentReport
            {
                EquipmentId = x.Equipment.Id,
                EquipmentName = x.Equipment.Name,
                InventoryNumber = x.Equipment.InventoryNumber,
                Category = x.Equipment.Category,
                Status = x.Equipment.Status,
                AssignedToUserId = x.Equipment.AssignedToUserId,
                AssignedToUserName = x.Equipment.AssignedToUser != null ? x.Equipment.AssignedToUser.FullName : null,
                
                LastInventoryId = x.LastInventory.Id,
                LastInventoryDate = x.LastInventory.InventoryDate,
                LastInventoryCondition = x.LastInventory.EquipmentCondition,
                LastInventoryLocation = x.LastInventory.Location,
                LastInventoryComments = x.LastInventory.Comments,
                
                InventoriedBy = x.LastInventory.EmployeeId,
                InventoriedByName = x.LastInventory.Employee.FullName,
                
                DaysSinceMissing = (DateTime.UtcNow - x.LastInventory.InventoryDate).Days,
                
                IsResolved = _context.InventoryRecords
                    .Any(r => r.EquipmentId == x.Equipment.Id 
                              && r.InventoryDate > x.LastInventory.InventoryDate 
                              && r.IsPresent)
            })
            .ToList();

        if (!includeResolved)
            missingEquipment = missingEquipment.Where(x => !x.IsResolved).ToList();

        return Ok(missingEquipment.OrderByDescending(x => x.DaysSinceMissing));
    }

    [HttpGet("assignment-history", Name = "/api/reports/assignment-history")]
    public async Task<ActionResult<AssignmentHistoryReport>> GetAssignmentHistory(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate)
    {
        var query = _context.AssignmentHistories
            .Include(h => h.Equipment)
            .Include(h => h.PreviousUser)
            .Include(h => h.NewUser)
            .Include(h => h.AssignedByAccountant)
            .AsQueryable();

        if (startDate.HasValue)
            query = query.Where(h => h.AssignmentDate >= startDate);

        if (endDate.HasValue)
            query = query.Where(h => h.AssignmentDate <= endDate);

        var histories = await query
            .OrderByDescending(h => h.AssignmentDate)
            .ToListAsync();

        var report = new AssignmentHistoryReport
        {
            StartDate = startDate,
            EndDate = endDate,
            TotalAssignments = histories.Count,
            
            ByActionType = histories
                .GroupBy(h => h.Action)
                .Select(g => new ActionTypeSummary
                {
                    Action = g.Key,
                    Count = g.Count(),
                    Percentage = Math.Round((double)g.Count() / histories.Count * 100, 2)
                })
                .ToList(),
            
            ByEquipment = histories
                .GroupBy(h => h.EquipmentId)
                .Select(g => new EquipmentAssignmentSummary
                {
                    EquipmentId = g.Key,
                    EquipmentName = g.First().Equipment.Name,
                    InventoryNumber = g.First().Equipment.InventoryNumber,
                    AssignmentCount = g.Count(),
                    LastAssignmentDate = g.Max(h => h.AssignmentDate)
                })
                .OrderByDescending(x => x.AssignmentCount)
                .Take(20)
                .ToList(),
            
            ByUser = histories
                .GroupBy(h => h.NewUserId)
                .Select(g => new UserAssignmentSummary
                {
                    UserId = g.Key,
                    UserName = g.First().NewUser.FullName,
                    AssignmentsReceived = g.Count(h => h.Action == "Assign"),
                    ReturnsMade = g.Count(h => h.Action == "Return"),
                    TotalActions = g.Count()
                })
                .OrderByDescending(x => x.TotalActions)
                .Take(20)
                .ToList(),
            
            DailyStats = histories
                .GroupBy(h => h.AssignmentDate.Value.Date)
                .Select(g => new DailyAssignmentStats
                {
                    Date = g.Key,
                    Assignments = g.Count(h => h.Action == "Assign"),
                    Returns = g.Count(h => h.Action == "Return"),
                    Total = g.Count()
                })
                .OrderBy(x => x.Date)
                .ToList(),
            
            RecentHistory = histories
                .Take(50)
                .Select(h => new AssignmentHistoryDTO
                {
                    Id = h.Id,
                    EquipmentId = h.EquipmentId,
                    EquipmentName = h.Equipment.Name,
                    InventoryNumber = h.Equipment.InventoryNumber,
                    PreviousUserId = h.PreviousUserId,
                    PreviousUserName = h.PreviousUser?.FullName,
                    NewUserId = h.NewUserId,
                    NewUserName = h.NewUser.FullName,
                    AssignedByAccountantId = h.AssignedByAccountantId,
                    AssignedByAccountantName = h.AssignedByAccountant.FullName,
                    AssignmentDate = h.AssignmentDate,
                    Action = h.Action,
                    Reason = h.Reason
                })
                .ToList()
        };

        return Ok(report);
    }

    [HttpGet("export/assignment-history")]
    public async Task<IActionResult> ExportAssignmentHistory(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate)
    {
        var query = _context.AssignmentHistories
            .Include(h => h.Equipment)
            .Include(h => h.PreviousUser)
            .Include(h => h.NewUser)
            .Include(h => h.AssignedByAccountant)
            .AsQueryable();

        if (startDate.HasValue)
            query = query.Where(h => h.AssignmentDate >= startDate);

        if (endDate.HasValue)
            query = query.Where(h => h.AssignmentDate <= endDate);

        var histories = await query
            .OrderByDescending(h => h.AssignmentDate)
            .ToListAsync();

        var csv = "Date,Action,Equipment,Inventory Number,From User,To User,Assigned By,Reason\n";
        
        foreach (var h in histories)
        {
            csv += $"{h.AssignmentDate:yyyy-MM-dd HH:mm}," +
                   $"{h.Action}," +
                   $"{h.Equipment.Name}," +
                   $"{h.Equipment.InventoryNumber}," +
                   $"{(h.PreviousUser?.FullName ?? "None")}," +
                   $"{h.NewUser.FullName}," +
                   $"{h.AssignedByAccountant.FullName}," +
                   $"{(h.Reason ?? "")}\n";
        }

        var bytes = System.Text.Encoding.UTF8.GetBytes(csv);
        return File(bytes, "text/csv", $"assignment_history_{DateTime.Now:yyyyMMdd}.csv");
    }
}