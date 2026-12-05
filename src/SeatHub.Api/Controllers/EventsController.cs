using Microsoft.AspNetCore.Mvc;
using SeatHub.Api.Models;

namespace SeatHub.Api.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController : ControllerBase
{

    //static  `List<T>` is **not thread-safe**: two concurrent POSTs can corrupt it.
    //data is lost on restart server
    //With multiple servers every server gets its own copy , not the same 
    private static readonly List<Event> Events = new List<Event>{

        new Event{ Id =  new Guid("515e8c15-3108-4d4d-8158-ce98d77773b5") , Name = "E1" , Venue = "V1" , City = "C1" , StartsAt = DateTimeOffset.Now , Capacity=15 },
        new Event{ Id =  new Guid("0c71fb6f-bd00-4535-90a2-301843360755") , Name = "E2" , Venue = "V2" , City = "C2" , StartsAt = DateTimeOffset.Now.AddDays(1) , Capacity=60,Status=EventStatus.Draft },
        new Event{ Id =  new Guid("6441637d-9dcc-4c20-a74e-ade0a13a531a") , Name = "E3" , Venue = "V3" , City = "C3" , StartsAt = DateTimeOffset.Now.AddDays(2) , Capacity=43,Status=EventStatus.Completed },
        new Event{ Id =  new Guid("3e20316a-6026-4b90-bbac-787a851fa05a") , Name = "E4" , Venue = "V4" , City = "C4" , StartsAt = DateTimeOffset.Now.AddDays(3) , Capacity=59,Status=EventStatus.Cancelled },
        new Event{ Id =  new Guid("3f87b315-1135-41be-90a0-5ad4750dc05a") , Name = "E5" , Venue = "V5" , City = "C5" , StartsAt = DateTimeOffset.Now.AddDays(4) , Capacity=83,Status=EventStatus.PendingApproval },
        new Event{ Id =  new Guid("938f212c-684f-45f4-b2fe-d9ffd36ddfae") , Name = "E6" , Venue = "V6" , City = "C6" , StartsAt = DateTimeOffset.Now.AddDays(5) , Capacity=197,Status=EventStatus.OnSale },


    };
    [HttpGet]
    public ActionResult<IEnumerable<Event>> GetEvents()
        {

        return Ok(Events);
        }

    [HttpGet("{id:guid}")]
    public ActionResult<Event> GetById(Guid id)
        {
        var requiredEvent = Events.FirstOrDefault(x => x.Id == id);
        if (requiredEvent != null) { return Ok(requiredEvent); }
        else return NotFound("Cant find event which u searching for ");

        }
  
}
