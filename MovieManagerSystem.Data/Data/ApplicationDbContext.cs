using Microsoft.EntityFrameworkCore;
using MovieManagerSystem.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieManagerSystem.Data.Data
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Movie> Movies { get; set; }

        public DbSet<Review> Reviews { get; set; }

    }
}
