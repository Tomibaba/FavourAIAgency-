using Microsoft.AspNetCore.Mvc; using Microsoft.EntityFrameworkCore; using FavourOdebisiAI.Api.Data; using FavourOdebisiAI.Api.DTOs; using FavourOdebisiAI.Api.Models;
namespace FavourOdebisiAI.Api.Controllers;
[ApiController][Route("api")]
public class PublicController(AppDbContext db):ControllerBase {
 [HttpGet("health")] public IActionResult Health()=>Ok(new{status="healthy"});
 [HttpGet("settings")] public async Task<IActionResult> Settings()=>Ok(await db.SiteSettings.FirstOrDefaultAsync()??new SiteSettings());
 [HttpGet("services")] public async Task<IActionResult> Services()=>Ok(await db.Services.Where(x=>x.IsActive).OrderBy(x=>x.DisplayOrder).ToListAsync());
 [HttpGet("projects")] public async Task<IActionResult> Projects([FromQuery]string? category)=>Ok(await db.Projects.Where(x=>x.IsPublished&&(string.IsNullOrEmpty(category)||category=="All"||x.Category==category)).OrderByDescending(x=>x.IsFeatured).Select(x=>new {x.Id,x.Title,x.Slug,x.Category,x.ShortDescription,x.FeaturedImageUrl,x.IsFeatured}).ToListAsync());
 [HttpGet("projects/{slug}")] public async Task<IActionResult> Project(string slug){var p=await db.Projects.Include(x=>x.Images.OrderBy(i=>i.DisplayOrder)).Include(x=>x.Videos.OrderBy(v=>v.DisplayOrder)).FirstOrDefaultAsync(x=>x.Slug==slug&&x.IsPublished);return p is null?NotFound():Ok(p);}
 [HttpGet("testimonials")] public async Task<IActionResult> Testimonials()=>Ok(await db.Testimonials.Where(x=>x.IsPublished).OrderByDescending(x=>x.CreatedAt).ToListAsync());
 [HttpPost("contact")] public async Task<IActionResult> Contact(ContactRequest r){db.ContactMessages.Add(new ContactMessage{Name=r.Name,Email=r.Email,Phone=r.Phone,Company=r.Company,Subject=r.Subject,Message=r.Message});await db.SaveChangesAsync();return Ok(new{message="Message sent successfully."});}
}
