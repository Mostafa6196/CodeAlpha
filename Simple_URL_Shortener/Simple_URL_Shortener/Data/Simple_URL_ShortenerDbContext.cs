using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Simple_URL_Shortener.Models;

namespace Simple_URL_Shortener.Data
{
    public class Simple_URL_ShortenerDbContext:DbContext
    {
        public Simple_URL_ShortenerDbContext(DbContextOptions<Simple_URL_ShortenerDbContext> options)
        : base(options)
    {
    }

    public DbSet<Url> urls { get; set; }
        
    }
}