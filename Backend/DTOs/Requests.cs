using System.ComponentModel.DataAnnotations;
namespace FavourOdebisiAI.Api.DTOs;
public record LoginRequest([Required,EmailAddress] string Email,[Required] string Password);
public record ContactRequest([Required,MaxLength(120)] string Name,[Required,EmailAddress] string Email,[MaxLength(40)] string? Phone,[MaxLength(120)] string? Company,[MaxLength(180)] string? Subject,[Required,MaxLength(4000)] string Message);
public record ProjectRequest([Required] string Title,[Required] string Slug,[Required] string Category,[Required] string ShortDescription,[Required] string Description,string? ClientName,string? Challenge,string? Solution,string? Results,string? Technologies,string? FeaturedImageUrl,string? ProjectUrl,string? GithubUrl,bool IsFeatured,bool IsPublished);
public record ServiceRequest([Required] string Title,[Required] string Description,string Icon,int DisplayOrder,bool IsActive);
public record TestimonialRequest([Required] string ClientName,string? Company,string? Position,[Required] string Message,string? PhotoUrl,[Range(1,5)] int Rating,bool IsPublished);
