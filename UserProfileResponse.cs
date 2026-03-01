namespace AvaloniaApplication2;

public class UserProfileResponse
{
        [JsonPropertyName("user")]
        public UserProfileDTO User { get; set; } = null!;

        [JsonPropertyName("roles")]
        public List<string> Roles { get; set; } = new List<string>();

        [JsonPropertyName("permissions")]
        public List<string> Permissions { get; set; } = new List<string>();

        [JsonPropertyName("lastAccess")]
        public DateTime LastAccess { get; set; }

        [JsonPropertyName("sessionTimeout")]
        public int SessionTimeoutMinutes { get; set; } = 60;

        // Дополнительные поля для UI
        [JsonPropertyName("welcomeMessage")]
        public string? WelcomeMessage => $"Welcome back, {User?.DisplayName}!";

        [JsonPropertyName("isAdmin")]
        public bool IsAdmin => User?.Role?.Equals("Admin", StringComparison.OrdinalIgnoreCase) == true;

        [JsonPropertyName("mainRole")]
        public string? MainRole => Roles?.FirstOrDefault() ?? User?.Role;
    
}