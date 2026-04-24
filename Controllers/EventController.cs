using Event_Management.Models;
using Event_Management.Data;
using Microsoft.AspNetCore.Mvc;
public class EventController : Controller
{
    private readonly AppDbContext _context;

    public EventController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult SaveEvent(Event model, List<Ticket> tickets)
    {
        try
        {
            model.Tickets = tickets;
            _context.Events.Add(model);
            _context.SaveChanges();

            return Json(new { success = true, message = "Event saved successfully!" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error: " + ex.Message });
        }
    }
}