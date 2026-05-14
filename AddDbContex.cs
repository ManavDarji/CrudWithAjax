using CrudWithAjax2.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudWithAjax2
{
    public class AddDbContex : DbContext
    {
        public AddDbContex(DbContextOptions<AddDbContex> options) : base(options)
        {
            
        }
        public DbSet<UserViewModel>User { get; set; }
        public DbSet<CountryViewModel>Country { get; set; }
        public DbSet<CityViewModel>City { get; set; }
        public DbSet<StateViewModel>State { get; set; }
    }
    
}
