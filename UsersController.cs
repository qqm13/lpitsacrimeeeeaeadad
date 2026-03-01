namespace AvaloniaApplication2;

public class UsersController
{
    public IRelayCommand DeactivateUserCommand { get; }
    private readonly _1135InventorySystemContext _context;
    
    
 
    [HttpPost(Name = "/api/users")]
    public async Task<ActionResult<UserDTO>> CreateUser([FromBody] CreateUserRequest request)
    {
        try
        {
            _logger.LogInformation($"Attempting to create user with username: {request.Username}, email: {request.Email}");


            if (string.IsNullOrWhiteSpace(request.Username) || 
                string.IsNullOrWhiteSpace(request.Email) || 
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { error = "Username, email and password are required" });
            }

       
            var existingUserByUsername = await _context.Users
                .FirstOrDefaultAsync(u => u.Username.ToLower() == request.Username.ToLower());
            
            if (existingUserByUsername != null)
            {
                return 0;
            }

            var existingUserByEmail = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLower());
            
            if (existingUserByEmail != null)
            {
                return 0;
            }


            string passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

    
            var newUser = new User
            {
                Username = request.Username,
                Email = request.Email,
                PasswordHash = passwordHash,
                FirstName = request.FirstName,
                LastName = request.LastName,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
            
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();


     
            var userDto = new UserDTO
            {
                Id = newUser.Id,
                Username = newUser.Username,
                Email = newUser.Email,
                FullName = newUser.FullName,
                IsActive = newUser.IsActive,
                CreatedAt = newUser.CreatedAt,
                LastLogin = newUser.LastLogin
   
            };

        
            return Ok(userDto);
        }
        catch (Exception ex)
        {
            return StatusCode(500);
        }
    }
    
    [PUT(Name = "/api/users/{id}/deactivate")]
    public  async Task<ActionResult> Task DeactivateSelectedUserAsync(string userId)
    {
        User user = await _context.Users.FirstOrDefaultAsync(u=>userId);
        
            user.IsActive  = false;
            _context.Users.Update(user);
        return new OkResult();
     
    }
    
    [HttpGet(Name = "/api/users/{id}/deactivate")]
    public  async Task<ActionResult> Task DeactivateSelectedUserAsync(string userId)
    {
        User user = await _context.Users.FirstOrDefaultAsync(u=>userId);
        
        user.IsActive  = false;
        _context.Users.Update(user);
        return new OkResult();
     
    }
    
    [HttpGet("me", Name = "/api/users/me")]
    public async Task<ActionResult<UserProfileDTO>> GetCurrentUser()
    {
        try
        {
            
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var user = await _context.Users
                .Where(u => u.Id == userId)
                .Select(u => new UserProfileDTO
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    FullName = u.FullName,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt,
                    LastLogin = u.LastLogin,
                    
                })
                .FirstOrDefaultAsync();

            if (user == null)
            {
                return 0;
            }
            
            if (!user.IsActive)
            {
                return 0;
            }

            var response = new UserProfileResponse
            {
                User = user,
                Roles = roles,
                Permissions = permissions,
                LastAccess = DateTime.UtcNow
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            return 0;
        }
    }

}