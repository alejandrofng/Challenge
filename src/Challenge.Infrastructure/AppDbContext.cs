using Microsoft.EntityFrameworkCore;

namespace Challenge.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{

}