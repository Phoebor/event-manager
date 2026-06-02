using EventManager.Data;
using EventManager.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EventManager.Pages.Events;

public class IndexModel(AppDbContext db, ILogger<IndexModel> logger) : PageModel
{
    public IList<Event> Events { get; private set; } = [];

    public async Task OnGetAsync()
    {
        Events = await db.Events
            .OrderBy(e => e.StartTime)
            .ToListAsync();

        logger.LogInformation("Listed {Count} event(s).", Events.Count);
    }
}
