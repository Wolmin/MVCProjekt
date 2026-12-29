using Microsoft.AspNetCore.Mvc;
using Rezerwacje.Data;

namespace Rezerwacje.Controllers.Api;

[ApiController, Route("api/timeslots")]
public class TimeSlotsApiController(ApplicationDbContext db) : ControllerBase
{
    [HttpGet]
    public Task<List<AvailableSlot>> Get(int serviceId, int? reservationId) => db.AvailableAsync(serviceId, reservationId);
}
