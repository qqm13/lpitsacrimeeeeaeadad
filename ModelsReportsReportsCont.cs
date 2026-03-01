namespace AvaloniaApplication2;

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace YourApp.Models
{
    // Inventory Summary Models
    public class InventorySummaryReport
    {
        [JsonPropertyName("totalInventories")]
        public int TotalInventories { get; set; }

        [JsonPropertyName("startDate")]
        public DateTime? StartDate { get; set; }

        [JsonPropertyName("endDate")]
        public DateTime? EndDate { get; set; }

        [JsonPropertyName("employeeId")]
        public int? EmployeeId { get; set; }

        [JsonPropertyName("employeeName")]
        public string? EmployeeName { get; set; }

        [JsonPropertyName("byCondition")]
        public List<ConditionSummary> ByCondition { get; set; } = new();

        [JsonPropertyName("byPresence")]
        public PresenceSummary ByPresence { get; set; } = new();

        [JsonPropertyName("byEquipment")]
        public List<EquipmentInventorySummary> ByEquipment { get; set; } = new();

        [JsonPropertyName("recentInventories")]
        public List<InventoryRecordDTO> RecentInventories { get; set; } = new();
    }

    public class ConditionSummary
    {
        [JsonPropertyName("condition")]
        public string Condition { get; set; } = null!;

        [JsonPropertyName("count")]
        public int Count { get; set; }

        [JsonPropertyName("percentage")]
        public double Percentage { get; set; }
    }

    public class PresenceSummary
    {
        [JsonPropertyName("present")]
        public int Present { get; set; }

        [JsonPropertyName("notPresent")]
        public int NotPresent { get; set; }

        [JsonPropertyName("presentPercentage")]
        public double PresentPercentage { get; set; }

        [JsonPropertyName("notPresentPercentage")]
        public double NotPresentPercentage => 100 - PresentPercentage;
    }

    public class EquipmentInventorySummary
    {
        [JsonPropertyName("equipmentId")]
        public int EquipmentId { get; set; }

        [JsonPropertyName("equipmentName")]
        public string EquipmentName { get; set; } = null!;

        [JsonPropertyName("inventoryNumber")]
        public string InventoryNumber { get; set; } = null!;

        [JsonPropertyName("inventoryCount")]
        public int InventoryCount { get; set; }

        [JsonPropertyName("lastInventoryDate")]
        public DateTime LastInventoryDate { get; set; }

        [JsonPropertyName("lastCondition")]
        public string LastCondition { get; set; } = null!;

        [JsonPropertyName("lastPresent")]
        public bool LastPresent { get; set; }
    }

    // Missing Equipment Models
    public class MissingEquipmentReport
    {
        [JsonPropertyName("equipmentId")]
        public int EquipmentId { get; set; }

        [JsonPropertyName("equipmentName")]
        public string EquipmentName { get; set; } = null!;

        [JsonPropertyName("inventoryNumber")]
        public string InventoryNumber { get; set; } = null!;

        [JsonPropertyName("category")]
        public string Category { get; set; } = null!;

        [JsonPropertyName("status")]
        public string? Status { get; set; }

        [JsonPropertyName("assignedToUserId")]
        public int? AssignedToUserId { get; set; }

        [JsonPropertyName("assignedToUserName")]
        public string? AssignedToUserName { get; set; }

        [JsonPropertyName("lastInventoryId")]
        public int LastInventoryId { get; set; }

        [JsonPropertyName("lastInventoryDate")]
        public DateTime LastInventoryDate { get; set; }

        [JsonPropertyName("lastInventoryCondition")]
        public string LastInventoryCondition { get; set; } = null!;

        [JsonPropertyName("lastInventoryLocation")]
        public string? LastInventoryLocation { get; set; }

        [JsonPropertyName("lastInventoryComments")]
        public string? LastInventoryComments { get; set; }

        [JsonPropertyName("inventoriedBy")]
        public int InventoriedBy { get; set; }

        [JsonPropertyName("inventoriedByName")]
        public string InventoriedByName { get; set; } = null!;

        [JsonPropertyName("daysSinceMissing")]
        public int DaysSinceMissing { get; set; }

        [JsonPropertyName("isResolved")]
        public bool IsResolved { get; set; }

        [JsonPropertyName("statusColor")]
        public string StatusColor => DaysSinceMissing switch
        {
            <= 7 => "Yellow",
            <= 30 => "Orange",
            _ => "Red"
        };
    }

    // Assignment History Report Models
    public class AssignmentHistoryReport
    {
        [JsonPropertyName("startDate")]
        public DateTime? StartDate { get; set; }

        [JsonPropertyName("endDate")]
        public DateTime? EndDate { get; set; }

        [JsonPropertyName("totalAssignments")]
        public int TotalAssignments { get; set; }

        [JsonPropertyName("byActionType")]
        public List<ActionTypeSummary> ByActionType { get; set; } = new();

        [JsonPropertyName("byEquipment")]
        public List<EquipmentAssignmentSummary> ByEquipment { get; set; } = new();

        [JsonPropertyName("byUser")]
        public List<UserAssignmentSummary> ByUser { get; set; } = new();

        [JsonPropertyName("dailyStats")]
        public List<DailyAssignmentStats> DailyStats { get; set; } = new();

        [JsonPropertyName("recentHistory")]
        public List<AssignmentHistoryDTO> RecentHistory { get; set; } = new();
    }

    public class ActionTypeSummary
    {
        [JsonPropertyName("action")]
        public string Action { get; set; } = null!;

        [JsonPropertyName("count")]
        public int Count { get; set; }

        [JsonPropertyName("percentage")]
        public double Percentage { get; set; }
    }

    public class EquipmentAssignmentSummary
    {
        [JsonPropertyName("equipmentId")]
        public int EquipmentId { get; set; }

        [JsonPropertyName("equipmentName")]
        public string EquipmentName { get; set; } = null!;

        [JsonPropertyName("inventoryNumber")]
        public string InventoryNumber { get; set; } = null!;

        [JsonPropertyName("assignmentCount")]
        public int AssignmentCount { get; set; }

        [JsonPropertyName("lastAssignmentDate")]
        public DateTime? LastAssignmentDate { get; set; }
    }

    public class UserAssignmentSummary
    {
        [JsonPropertyName("userId")]
        public int UserId { get; set; }

        [JsonPropertyName("userName")]
        public string UserName { get; set; } = null!;

        [JsonPropertyName("assignmentsReceived")]
        public int AssignmentsReceived { get; set; }

        [JsonPropertyName("returnsMade")]
        public int ReturnsMade { get; set; }

        [JsonPropertyName("totalActions")]
        public int TotalActions { get; set; }
    }

    public class DailyAssignmentStats
    {
        [JsonPropertyName("date")]
        public DateTime Date { get; set; }

        [JsonPropertyName("assignments")]
        public int Assignments { get; set; }

        [JsonPropertyName("returns")]
        public int Returns { get; set; }

        [JsonPropertyName("total")]
        public int Total { get; set; }

        [JsonPropertyName("formattedDate")]
        public string FormattedDate => Date.ToString("yyyy-MM-dd");
    }
}