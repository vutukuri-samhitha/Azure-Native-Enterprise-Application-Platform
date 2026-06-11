using CloudScale.Models;
using CloudScale.Data;

namespace CloudScale.Services;

public interface IUserRepository
{
    IEnumerable<User> GetAll();
}

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public IEnumerable<User> GetAll()
    {
        return _context.Users.ToList();
    }
}