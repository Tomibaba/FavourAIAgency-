using Microsoft.EntityFrameworkCore;
using FavourOdebisiAI.Api.Models;
namespace FavourOdebisiAI.Api.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options):DbContext(options) {
 public DbSet<AdminUser> AdminUsers=>Set<AdminUser>(); public DbSet<Service> Services=>Set<Service>(); public DbSet<Project> Projects=>Set<Project>(); public DbSet<ProjectImage> ProjectImages=>Set<ProjectImage>(); public DbSet<ProjectVideo> ProjectVideos=>Set<ProjectVideo>(); public DbSet<Testimonial> Testimonials=>Set<Testimonial>(); public DbSet<ContactMessage> ContactMessages=>Set<ContactMessage>(); public DbSet<SiteSettings> SiteSettings=>Set<SiteSettings>();
 protected override void OnModelCreating(ModelBuilder b){ b.Entity<Project>().HasIndex(x=>x.Slug).IsUnique(); b.Entity<AdminUser>().HasIndex(x=>x.Email).IsUnique(); b.Entity<Project>().HasMany(x=>x.Images).WithOne(x=>x.Project).HasForeignKey(x=>x.ProjectId).OnDelete(DeleteBehavior.Cascade); b.Entity<Project>().HasMany(x=>x.Videos).WithOne(x=>x.Project).HasForeignKey(x=>x.ProjectId).OnDelete(DeleteBehavior.Cascade); }
}
