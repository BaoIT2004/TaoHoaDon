using Microsoft.EntityFrameworkCore;
using BackEnd.Data;
using BackEnd.Models;

namespace BackEnd.Repositories
{
    public class UserRepository
    {
        private readonly AppDbContext _dbContext;

        public UserRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        //Lấy user theo email
        public async Task<User?> GetUSerByEmailAsync(string email)
        {
            return await _dbContext.Users.FirstOrDefaultAsync(user => user.Email.Trim().ToLower() == email.Trim().ToLower());
        }

        //Lấy user theo Id
        public Task<User?> getUserById(int userId)
        {
            return _dbContext.Users.FirstOrDefaultAsync(user => user.Id == userId);
        }

        //creat user
        public async Task AddUserAsync(User user)
        {
            await _dbContext.Users.AddAsync(user);
            await _dbContext.SaveChangesAsync();
        }
    }
}