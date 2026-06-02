using EventManager.Data;
using EventManager.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Pages.Events;

public class DetailsModel(AppDbContext db, ILogger<DetailsModel> logger) : PageModel
{
    public Event? Event { get; private set; }

    public async Task OnGetAsync(Guid id)
    {
        Event = await db.Events
            .Include(e => e.Registrations)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (Event is null)
            logger.LogInformation("Event {EventId} not found.", id);
        else
            logger.LogInformation("Read event {EventId} '{EventName}'.", Event.Id, Event.Name);
    }
}
