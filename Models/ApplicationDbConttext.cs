using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Application database context for Identity.
public class ApplicationDbContext : IdentityDbContext
{
    // Constructor for ApplicationDbContext. Initializes the base IdentityDbContext with the provided options.
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
}