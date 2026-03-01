namespace AvaloniaApplication2;

[Route("api/[controller]")]
[ApiController]
public class InventoryController : ControllerBase
{
    private readonly _1135InventorySystemContext _context;
    
    public InventoryController(_1135InventorySystemContext context)
    {
        _context = context;
    }

    [HttpGet("my", Name = "/api/inventory/my")]
    public async Task<ActionResult<List<InventoryRecordDTO>>> GetMyInventoryHistory()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        int userId = int.Parse(userIdClaim);

        var records = await _context.InventoryRecords
            .Where(r => r.EmployeeId == userId)
            .Include(r => r.Equipment)
            .OrderByDescending(r => r.InventoryDate)
            .Select(r => new InventoryRecordDTO
            {
                Id = r.Id,
                EquipmentId = r.EquipmentId,
                EquipmentName = r.Equipment.Name,
                InventoryNumber = r.Equipment.InventoryNumber,
                InventoryDate = r.InventoryDate,
                EquipmentCondition = r.EquipmentCondition,
                IsPresent = r.IsPresent,
                Location = r.Location,
                Comments = r.Comments,
                PhotoPath = r.PhotoPath
            })
            .ToListAsync();

        return Ok(records);
    }

    [HttpGet("equipment/{id}", Name = "/api/inventory/equipment/{id}")]
    public async Task<ActionResult<List<InventoryRecordDTO>>> GetEquipmentInventoryHistory(int id)
    {
        var records = await _context.InventoryRecords
            .Where(r => r.EquipmentId == id)
            .Include(r => r.Employee)
            .OrderByDescending(r => r.InventoryDate)
            .Select(r => new InventoryRecordDTO
            {
                Id = r.Id,
                EmployeeId = r.EmployeeId,
                EmployeeName = r.Employee.FullName,
                InventoryDate = r.InventoryDate,
                EquipmentCondition = r.EquipmentCondition,
                IsPresent = r.IsPresent,
                Location = r.Location,
                Comments = r.Comments,
                PhotoPath = r.PhotoPath
            })
            .ToListAsync();

        return Ok(records);
    }

    [HttpPost(Name = "/api/inventory")]
    public async Task<ActionResult> CreateInventoryRecord([FromBody] CreateInventoryRequest request)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        int userId = int.Parse(userIdClaim);

        var record = new InventoryRecord
        {
            EquipmentId = request.EquipmentId,
            EmployeeId = userId,
            InventoryDate = DateTime.UtcNow,
            EquipmentCondition = request.EquipmentCondition,
            IsPresent = request.IsPresent,
            Location = request.Location,
            Comments = request.Comments,
            PhotoPath = request.PhotoPath
        };

        var equipment = await _context.Equipment.FindAsync(request.EquipmentId);
        if (equipment != null)
        {
            equipment.LastInventoryDate = DateTime.UtcNow;
            _context.Equipment.Update(equipment);
        }

        _context.InventoryRecords.Add(record);
        await _context.SaveChangesAsync();

        return Ok(record);
    }

    [HttpPut("{id}/correct", Name = "/api/inventory/{id}/correct")]
    public async Task<ActionResult> CorrectInventoryRecord(int id, [FromBody] CorrectInventoryRequest request)
    {
        var record = await _context.InventoryRecords.FindAsync(id);
        
        if (record == null)
            return NotFound();

        record.EquipmentCondition = request.EquipmentCondition;
        record.IsPresent = request.IsPresent;
        record.Location = request.Location;
        record.Comments = request.Comments + $" (Corrected: {request.Reason})";

        _context.InventoryRecords.Update(record);
        await _context.SaveChangesAsync();

        return Ok(record);
    }
}