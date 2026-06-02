using EventManager.Data;
using EventManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace EventManager.Pages.Events;

public class RegisterModel(AppDbContext db, ILogger<RegisterModel> logger) : PageModel
{
    public Event? Event { get; private set; }

    [BindProperty]
    [Required]
    [MaxLength(100)]
    [Display(Name = "Name")]
    public string Name { get; set; } = string.Empty;

    [BindProperty]
    [MaxLength(16)]
    [RegularExpression(@"^\+[1-9]\d{1,14}$", ErrorMessage = "Phone number must be in E.164 format (e.g. +12345678901).")]
    [Display(Name = "Phone number")]
    public string? PhoneNumber { get; set; }

    [BindProperty]
    [MaxLength(254)]
    [EmailAddress]
    [Display(Name = "Email address")]
    public string? Email { get; set; }

    public async Task OnGetAsync(Guid id)
    {
        Event = await db.Events.FindAsync(id);
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        Event = await db.Events.FindAsync(id);

        if (Event is null)
            return Page();

        if (!ModelState.IsValid)
            return Page();

        var registration = new Registration
        {
            EventId = id,
            Name = Name,
            PhoneNumber = string.IsNullOrWhiteSpace(PhoneNumber) ? null : PhoneNumber,
            Email = string.IsNullOrWhiteSpace(Email) ? null : Email,
        };

        db.Registrations.Add(registration);
        await db.SaveChangesAsync();

        logger.LogInformation("Created registration {RegistrationId} for event {EventId}.", registration.Id, id);

        return RedirectToPage("Details", new { id });
    }
}
