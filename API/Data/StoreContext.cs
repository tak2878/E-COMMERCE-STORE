using System;
using API.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace API.Data;

public class StoreContext(DbContextOptions options) : IdentityDbContext<User>(options)
{
    public required DbSet<Product> Products { get; set; }
    public required DbSet<Basket> Baskets { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<IdentityRole>().HasData(
            new IdentityRole { Id = "853e65b8-6f98-47bc-b1d9-275fa602f8f6", ConcurrencyStamp = "Member", Name = "Member", NormalizedName = "MEMBER" },
            new IdentityRole { Id = "85b61a67-d304-4bc6-90f5-9d1e86646bad", ConcurrencyStamp = "Admin", Name = "Admin", NormalizedName = "ADMIN" }
        );

    }
}