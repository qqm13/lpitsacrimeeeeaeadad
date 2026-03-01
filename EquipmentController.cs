using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
Inventory.API.Models;

namespace AvaloniaApplication2;

[Route("api/[controller]")]
[ApiController]
public class EquipmentController : ControllerBase
{
    private readonly ILogger<EquipmentController> _logger;
    private readonly _1135InventorySystemContext _context;
    
    public EquipmentController(ILogger<EquipmentController> logger, _1135InventorySystemContext context)
    {
        _logger = logger;
        _context = context;
    }

    [HttpGet(Name = "/api/equipment")]
    public async Task<ActionResult<List<EquipmentDTO>>> GetAllEquipment(
        [FromQuery] int page = 1, 
        [FromQuery] int pageSize = 20,
        [FromQuery] string? status = null,
        [FromQuery] string? category = null)
    {
        var query = _context.Equipment.Where(e => e.IsActive == true).AsQueryable();
        
        if (!string.IsNullOrEmpty(status))
            query = query.Where(e => e.Status == status);
            
        if (!string.IsNullOrEmpty(category))
            query = query.Where(e => e.Category == category);
        
        var equipment = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new EquipmentDTO
            {
                Id = e.Id,
                InventoryNumber = e.InventoryNumber,
                Name = e.Name,
                Description = e.Description,
                Category = e.Category,
                Status = e.Status,
                AssignedToUserId = e.AssignedToUserId,
                AssignedToUserName = e.AssignedToUser != null ? e.AssignedToUser.FullName : null,
                DateAssigned = e.DateAssigned,
                LastInventoryDate = e.LastInventoryDate,
                PurchaseDate = e.PurchaseDate,
                Cost = e.Cost
            })
            .ToListAsync();
        
        var totalCount = await query.CountAsync();
        
        Response.Headers.Add("X-Total-Count", totalCount.ToString());
        Response.Headers.Add("X-Total-Pages", Math.Ceiling((double)totalCount / pageSize).ToString());
        
        return Ok(equipment);
    }

    [HttpGet("available", Name = "/api/equipment/available")]
    public async Task<ActionResult<List<EquipmentDTO>>> GetAvailableEquipment()
    {
        var equipment = await _context.Equipment
            .Where(e => e.Status == "Available" && e.IsActive == true)
            .Select(e => new EquipmentDTO
            {
                Id = e.Id,
                InventoryNumber = e.InventoryNumber,
                Name = e.Name,
                Category = e.Category,
                Status = e.Status,
                PurchaseDate = e.PurchaseDate
            })
            .ToListAsync();
        
        return Ok(equipment);
    }

    [HttpGet("my", Name = "/api/equipment/my")]
    public async Task<ActionResult<List<EquipmentDTO>>> GetMyEquipment()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        int userId = int.Parse(userIdClaim);
        
        var equipment = await _context.Equipment
            .Where(e => e.AssignedToUserId == userId && e.IsActive == true)
            .Select(e => new EquipmentDTO
            {
                Id = e.Id,
                InventoryNumber = e.InventoryNumber,
                Name = e.Name,
                Description = e.Description,
                Category = e.Category,
                Status = e.Status,
                DateAssigned = e.DateAssigned,
                LastInventoryDate = e.LastInventoryDate
            })
            .ToListAsync();
        
        return Ok(equipment);
    }

    [HttpGet("{id}", Name = "/api/equipment/{id}")]
    public async Task<ActionResult<EquipmentDetailsDTO>> GetEquipmentById(int id)
    {
        var equipment = await _context.Equipment
            .Include(e => e.AssignedToUser)
            .FirstOrDefaultAsync(e => e.Id == id);
        
        if (equipment == null)
            return NotFound();
        
        var history = await _context.AssignmentHistories
            .Where(h => h.EquipmentId == id)
            .Include(h => h.PreviousUser)
            .Include(h => h.NewUser)
            .Include(h => h.AssignedByAccountant)
            .OrderByDescending(h => h.AssignmentDate)
            .Select(h => new AssignmentHistoryDTO
            {
                Id = h.Id,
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
        
        var inventoryRecords = await _context.InventoryRecords
            .Where(r => r.EquipmentId == id)
            .Include(r => r.Employee)
            .OrderByDescending(r => r.InventoryDate)
            .Select(r => new InventoryRecordDTO
            {
                Id = r.Id,
                InventoryDate = r.InventoryDate,
                EmployeeId = r.EmployeeId,
                EmployeeName = r.Employee.FullName,
                EquipmentCondition = r.EquipmentCondition,
                IsPresent = r.IsPresent,
                Location = r.Location,
                Comments = r.Comments,
                PhotoPath = r.PhotoPath
            })
            .ToListAsync();
        
        var details = new EquipmentDetailsDTO
        {
            Id = equipment.Id,
            InventoryNumber = equipment.InventoryNumber,
            Name = equipment.Name,
            Description = equipment.Description,
            Category = equipment.Category,
            Status = equipment.Status,
            AssignedToUserId = equipment.AssignedToUserId,
            AssignedToUserName = equipment.AssignedToUser?.FullName,
            DateAssigned = equipment.DateAssigned,
            LastInventoryDate = equipment.LastInventoryDate,
            PurchaseDate = equipment.PurchaseDate,
            Cost = equipment.Cost,
            CreatedAt = equipment.CreatedAt,
            IsActive = equipment.IsActive,
            AssignmentHistory = history,
            InventoryRecords = inventoryRecords
        };
        
        return Ok(details);
    }

    [HttpPost(Name = "/api/equipment")]
    public async Task<ActionResult> CreateEquipment([FromBody] CreateEquipmentRequest request)
    {
        var equipment = new Equipment
        {
            InventoryNumber = request.InventoryNumber,
            Name = request.Name,
            Description = request.Description,
            Category = request.Category,
            Status = request.Status ?? "Available",
            PurchaseDate = request.PurchaseDate,
            Cost = request.Cost,
            LastInventoryDate = request.LastInventoryDate,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };
        
        _context.Equipment.Add(equipment);
        await _context.SaveChangesAsync();
        
        return CreatedAtAction(nameof(GetEquipmentById), new { id = equipment.Id }, equipment);
    }

    [HttpPut("{id}", Name = "/api/equipment/{id}")]
    public async Task<ActionResult> UpdateEquipment(int id, [FromBody] UpdateEquipmentRequest request)
    {
        var equipment = await _context.Equipment.FindAsync(id);
        
        if (equipment == null)
            return NotFound();
        
        equipment.Name = request.Name;
        equipment.Description = request.Description;
        equipment.Category = request.Category;
        equipment.Status = request.Status;
        equipment.Cost = request.Cost;
        equipment.LastInventoryDate = request.LastInventoryDate;
        
        _context.Equipment.Update(equipment);
        await _context.SaveChangesAsync();
        
        return Ok(equipment);
    }
    
    [HttpPatch("{id}/status", Name = "/api/equipment/{id}/status")]
    public async Task<ActionResult> ChangeStatus(int id, [FromBody] string newStatus)
    {
        var equipment = await _context.Equipment.FindAsync(id);
        
        if (equipment == null)
            return NotFound();
        
        equipment.Status = newStatus;
        _context.Equipment.Update(equipment);
        await _context.SaveChangesAsync();
        
        return Ok();
    }

    [HttpDelete("{id}", Name = "/api/equipment/{id}")]
    public async Task<ActionResult> DeleteEquipment(int id)
    {
        var equipment = await _context.Equipment.FindAsync(id);
        
        if (equipment == null)
            return NotFound();
        
        equipment.IsActive = false;
        _context.Equipment.Update(equipment);
        await _context.SaveChangesAsync();
        
        return Ok();
    }

    [HttpPost("{id}/assign")]
    public async Task<ActionResult> AssignEquipment(int id, [FromBody] AssignEquipmentRequest request)
    {
        var equipment = await _context.Equipment.FindAsync(id);
        
        if (equipment == null)
            return NotFound();
        
        var accountantIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        int accountantId = int.Parse(accountantIdClaim);
        
        var previousUserId = equipment.AssignedToUserId;
        
        equipment.AssignedToUserId = request.UserId;
        equipment.DateAssigned = DateTime.UtcNow;
        equipment.Status = "Assigned";
        
        var history = new AssignmentHistory
        {
            EquipmentId = id,
            PreviousUserId = previousUserId,
            NewUserId = request.UserId,
            AssignedByAccountantId = accountantId,
            AssignmentDate = DateTime.UtcNow,
            Action = "Assign",
            Reason = request.Reason
        };
        
        _context.AssignmentHistories.Add(history);
        _context.Equipment.Update(equipment);
        await _context.SaveChangesAsync();
        
        return Ok();
    }

    [HttpPost("{id}/unassign")]
    public async Task<ActionResult> UnassignEquipment(int id, [FromBody] UnassignEquipmentRequest request)
    {
        var equipment = await _context.Equipment.FindAsync(id);
        
        if (equipment == null)
            return NotFound();
        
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
            Action = "Unassign",
            Reason = request.Reason
        };
        
        _context.AssignmentHistories.Add(history);
        _context.Equipment.Update(equipment);
        await _context.SaveChangesAsync();
        
        return Ok();
    }
}