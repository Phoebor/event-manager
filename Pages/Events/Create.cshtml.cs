using EventManager.Data;
using EventManager.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace EventManager.Pages.Events;

[Authorize]
public class CreateModel(AppDbContext db, ILogger<CreateModel> logger) : PageModel
{
    [BindProperty]
    [Required]
    [MaxLength(100)]
    [Display(Name = "Name")]
    public string Name { get; set; } = string.Empty;

    [BindProperty]
    [Required]
    [MaxLength(500)]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [BindProperty]
    [Required]
    [MaxLength(100)]
    [Display(Name = "Location")]
    public string Location { get; set; } = string.Empty;

    [BindProperty]
    [Required]
    [Display(Name = "Start time")]
    public DateTime? StartTime { get; set; }

    [BindProperty]
    [Required]
    [Display(Name = "End time")]
    public DateTime? EndTime { get; set; }

    // UTC offset in minutes sent by the browser (positive = west of UTC, negative = east)
    [BindProperty]
    public int TimezoneOffsetMinutes { get; set; }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var startUtc = StartTime!.Value.AddMinutes(TimezoneOffsetMinutes);
        var endUtc = EndTime!.Value.AddMinutes(TimezoneOffsetMinutes);

        if (endUtc <= startUtc)
        {
            ModelState.AddModelError(nameof(EndTime), "End time must be after start time.");
            return Page();
        }

        var evt = new Event
        {
            Name = Name,
            Description = Description,
            Location = Location,
            StartTime = startUtc,
            EndTime = endUtc,
        };

        db.Events.Add(evt);
        await db.SaveChangesAsync();

        logger.LogInformation("Created event {EventId} '{EventName}'.", evt.Id, evt.Name);

        return RedirectToPage("Details", new { id = evt.Id });
    }
}
