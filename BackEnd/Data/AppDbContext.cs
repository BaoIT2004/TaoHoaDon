using BackEnd.Models;
using Microsoft.EntityFrameworkCore;
namespace BackEnd.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options,
IHttpContextAccessor httpContextAccessor) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
};