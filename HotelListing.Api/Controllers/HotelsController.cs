using HotelListing.Api.Data;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HotelListing.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HotelsController : ControllerBase
{

    private static List<Hotel> hotels = new List<Hotel>
    {
        new Hotel { ID = 1, Name = "Hotel A", Address = "123 Main St", Rating = 4.5 },
        new Hotel { ID = 2, Name = "Hotel B", Address = "456 Elm St", Rating = 3.8 },
        new Hotel { ID = 3, Name = "Hotel C", Address = "789 Oak St", Rating = 4.2 }
    };

    // GET: api/<HotelsController>
    [HttpGet]
    public ActionResult<IEnumerable<Hotel>> Get()
    {
        return Ok(hotels);
    }

    // GET api/<HotelsController>/5
    [HttpGet("{id}")]
    public ActionResult<Hotel> Get(int id)
    {
        var hotel = hotels.FirstOrDefault(h => h.ID == id);
        if (hotel == null)
        {
            return NotFound();
        }
        return Ok(hotel);
    }

    // POST api/<HotelsController>
    [HttpPost]
    public ActionResult<Hotel> Post([FromBody] Hotel newHotel)
    {
        if(hotels.Any(h=>h.ID == newHotel.ID))
        {
            return BadRequest("Hotel with the same ID already exists.");
        }
        hotels.Add(newHotel);
        return CreatedAtAction(nameof(Get), new { id = newHotel.ID }, newHotel);
    }

    // PUT api/<HotelsController>/5
    [HttpPut("{id}")]
    public ActionResult Put(int id, [FromBody] Hotel updatedHotel)
    {
        var existingHotel = hotels.FirstOrDefault(h => h.ID == id);
        if(existingHotel == null)
        {
            return BadRequest("Hotel not found.");
        }
        existingHotel.Name = updatedHotel.Name;
        existingHotel.Rating = updatedHotel.Rating;
        existingHotel.Rating = updatedHotel.Rating;

        return NoContent();
    }

    // DELETE api/<HotelsController>/5
    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        var existingHotel = hotels.FirstOrDefault(h => h.ID == id);
        if (existingHotel == null)
        {
            return BadRequest("Hotel not found.");
        }
        hotels.Remove(existingHotel);
        return NoContent();
    }
}
