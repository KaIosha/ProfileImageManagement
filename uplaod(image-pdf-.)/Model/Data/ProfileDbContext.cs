using Microsoft.EntityFrameworkCore;

namespace uplaod_image_pdf_._.Model.Data
{
    public class ProfileDbContext:DbContext
    {
        public ProfileDbContext(DbContextOptions<ProfileDbContext> options) : base(options)
        {
        }

       public DbSet<Profile> profiles { get; set; }
    }
}
