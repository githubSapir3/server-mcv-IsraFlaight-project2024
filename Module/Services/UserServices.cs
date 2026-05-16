using DB;
using mcv_project2024.DO;
using mcv_project2024.Module.DAL;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;


public class UserService
{
    private readonly ApplicationDbContext _context;

    public UserService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> CreateUserAsync(User userDto)
    {
        var user = new User(userDto.UserId, userDto.FullName, userDto.Email, userDto.Password, UserRole.Passenger);
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return true;
    }


    public async Task<User?> LoginAsync(LoginInfo loginInfo)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == loginInfo.UserId && u.Password == loginInfo.Password);
        return user;
    }

    public async Task<bool> UpdateUserDetailsAsync(User updateDto)
    {
        var user = await _context.Users.FindAsync(updateDto.UserId);

        if (user == null) return false;

        user.FullName = updateDto.FullName;
        user.Email = updateDto.Email;
        user.Password = updateDto.Password;
        user.Role = updateDto.Role;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteUserAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId);

        if (user == null) return false;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<User?> GetUserByIdAsync(int userId)
    {
        return await _context.Users.FindAsync(userId);
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        return await _context.Users.ToListAsync();
    }

}
