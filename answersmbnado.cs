namespace AvaloniaApplication2;

public class answersmbnado
{
    using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace YourApp.Models
{
    // Assignment Models
    public class CreateAssignmentRequest
    {
        [JsonPropertyName("equipmentId")]
        public int EquipmentId { get; set; }

        [JsonPropertyName("employeeId")]
        public int EmployeeId { get; set; }

        [JsonPropertyName("reason")]
        public string? Reason { get; set; }
    }

    public class ReturnRequest
    {
        [JsonPropertyName("reason")]
        public string? Reason { get; set; }
    }

    public class AssignmentHistoryDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("equipmentId")]
        public int EquipmentId { get; set; }

        [JsonPropertyName("equipmentName")]
        public string? EquipmentName { get; set; }

        [JsonPropertyName("inventoryNumber")]
        public string? InventoryNumber { get; set; }

        [JsonPropertyName("previousUserId")]
        public int? PreviousUserId { get; set; }

        [JsonPropertyName("previousUserName")]
        public string? PreviousUserName { get; set; }

        [JsonPropertyName("newUserId")]
        public int NewUserId { get; set; }

        [JsonPropertyName("newUserName")]
        public string? NewUserName { get; set; }

        [JsonPropertyName("assignedByAccountantId")]
        public int AssignedByAccountantId { get; set; }

        [JsonPropertyName("assignedByAccountantName")]
        public string? AssignedByAccountantName { get; set; }

        [JsonPropertyName("assignmentDate")]
        public DateTime? AssignmentDate { get; set; }

        [JsonPropertyName("action")]
        public string Action { get; set; } = null!;

        [JsonPropertyName("reason")]
        public string? Reason { get; set; }
    }

    public class CurrentAssignmentDTO
    {
        [JsonPropertyName("equipmentId")]
        public int EquipmentId { get; set; }

        [JsonPropertyName("equipmentName")]
        public string EquipmentName { get; set; } = null!;

        [JsonPropertyName("inventoryNumber")]
        public string InventoryNumber { get; set; } = null!;

        [JsonPropertyName("category")]
        public string Category { get; set; } = null!;

        [JsonPropertyName("employeeId")]
        public int EmployeeId { get; set; }

        [JsonPropertyName("employeeName")]
        public string? EmployeeName { get; set; }

        [JsonPropertyName("dateAssigned")]
        public DateTime? DateAssigned { get; set; }

        [JsonPropertyName("status")]
        public string? Status { get; set; }
    }

    // Inventory Models
    public class CreateInventoryRequest
    {
        [JsonPropertyName("equipmentId")]
        public int EquipmentId { get; set; }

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

    public class CorrectInventoryRequest
    {
        [JsonPropertyName("equipmentCondition")]
        public string EquipmentCondition { get; set; } = null!;

        [JsonPropertyName("isPresent")]
        public bool IsPresent { get; set; }

        [JsonPropertyName("location")]
        public string? Location { get; set; }

        [JsonPropertyName("comments")]
        public string? Comments { get; set; }

        [JsonPropertyName("reason")]
        public string Reason { get; set; } = null!;
    }

    public class InventoryRecordDTO
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("equipmentId")]
        public int EquipmentId { get; set; }

        [JsonPropertyName("equipmentName")]
        public string? EquipmentName { get; set; }

        [JsonPropertyName("inventoryNumber")]
        public string? InventoryNumber { get; set; }

        [JsonPropertyName("employeeId")]
        public int EmployeeId { get; set; }

        [JsonPropertyName("employeeName")]
        public string? EmployeeName { get; set; }

        [JsonPropertyName("inventoryDate")]
        public DateTime InventoryDate { get; set; }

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

        [JsonPropertyName("formattedDate")]
        public string FormattedDate => InventoryDate.ToString("yyyy-MM-dd HH:mm");
    }
}
}