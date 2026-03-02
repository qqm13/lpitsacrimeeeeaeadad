using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace YourApp.Models
{
    public class EquipmentDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        
        [JsonPropertyName("inventoryNumber")]
        public string InventoryNumber { get; set; } = null!;
        
        [JsonPropertyName("name")]
        public string Name { get; set; } = null!;
        
        [JsonPropertyName("description")]
        public string? Description { get; set; }
        
        [JsonPropertyName("category")]
        public string Category { get; set; } = null!;
        
        [JsonPropertyName("status")]
        public string? Status { get; set; }
        
        [JsonPropertyName("assignedToUserId")]
        public int? AssignedToUserId { get; set; }
        
        [JsonPropertyName("assignedToUserName")]
        public string? AssignedToUserName { get; set; }
        
        [JsonPropertyName("dateAssigned")]
        public DateTime? DateAssigned { get; set; }
        
        [JsonPropertyName("lastInventoryDate")]
        public DateTime? LastInventoryDate { get; set; }
        
        [JsonPropertyName("purchaseDate")]
        public DateOnly? PurchaseDate { get; set; }
        
        [JsonPropertyName("cost")]
        public decimal? Cost { get; set; }
    }

    public class EquipmentDetailsDTO : EquipmentDTO
    {
        [JsonPropertyName("createdAt")]
        public DateTime? CreatedAt { get; set; }
        
        [JsonPropertyName("isActive")]
        public bool? IsActive { get; set; }
        
        [JsonPropertyName("assignmentHistory")]
        public List<AssignmentHistoryDTO> AssignmentHistory { get; set; } = new();
        
        [JsonPropertyName("inventoryRecords")]
        public List<InventoryRecordDTO> InventoryRecords { get; set; } = new();
    }

    public class AssignmentHistoryDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        
        [JsonPropertyName("previousUserId")]
        public int? PreviousUserId { get; set; }
        
        [JsonPropertyName("previousUserName")]
        public string? PreviousUserName { get; set; }
        
        [JsonPropertyName("newUserId")]
        public int NewUserId { get; set; }
        
        [JsonPropertyName("newUserName")]
        public string NewUserName { get; set; } = null!;
        
        [JsonPropertyName("assignedByAccountantId")]
        public int AssignedByAccountantId { get; set; }
        
        [JsonPropertyName("assignedByAccountantName")]
        public string AssignedByAccountantName { get; set; } = null!;
        
        [JsonPropertyName("assignmentDate")]
        public DateTime? AssignmentDate { get; set; }
        
        [JsonPropertyName("action")]
        public string Action { get; set; } = null!;
        
        [JsonPropertyName("reason")]
        public string? Reason { get; set; }
    }

    public class InventoryRecordDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        
        [JsonPropertyName("inventoryDate")]
        public DateTime InventoryDate { get; set; }
        
        [JsonPropertyName("employeeId")]
        public int EmployeeId { get; set; }
        
        [JsonPropertyName("employeeName")]
        public string EmployeeName { get; set; } = null!;
        
        [JsonPropertyName("equipmentCondition")]
        public string EquipmentCondition { get; set; } = null!;
        
        [JsonPropertyName("isPresent")]
        public bool IsPresent { get; set; }
        
        [JsonPropertyName("location")]
        public string? Location { get; set; }
        
        [JsonPropertyName("comments")]
        public string? Comments { get; set; }
        
        [JsonPropertyName("photoPath")]
        public string? PhotoPath { get; set; }
    }

    public class CreateEquipmentRequest
    {
        [JsonPropertyName("inventoryNumber")]
        public string InventoryNumber { get; set; } = null!;
        
        [JsonPropertyName("name")]
        public string Name { get; set; } = null!;
        
        [JsonPropertyName("description")]
        public string? Description { get; set; }
        
        [JsonPropertyName("category")]
        public string Category { get; set; } = null!;
        
        [JsonPropertyName("status")]
        public string? Status { get; set; }
        
        [JsonPropertyName("purchaseDate")]
        public DateOnly? PurchaseDate { get; set; }
        
        [JsonPropertyName("cost")]
        public decimal? Cost { get; set; }
        
        [JsonPropertyName("lastInventoryDate")]
        public DateTime? LastInventoryDate { get; set; }
    }

    public class UpdateEquipmentRequest
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = null!;
        
        [JsonPropertyName("description")]
        public string? Description { get; set; }
        
        [JsonPropertyName("category")]
        public string Category { get; set; } = null!;
        
        [JsonPropertyName("status")]
        public string Status { get; set; } = null!;
        
        [JsonPropertyName("cost")]
        public decimal? Cost { get; set; }
        
        [JsonPropertyName("lastInventoryDate")]
        public DateTime? LastInventoryDate { get; set; }
    }

    public class AssignEquipmentRequest
    {
        [JsonPropertyName("userId")]
        public int UserId { get; set; }
        
        [JsonPropertyName("reason")]
        public string? Reason { get; set; }
    }

    public class UnassignEquipmentRequest
    {
        [JsonPropertyName("reason")]
        public string? Reason { get; set; }
    }
}
