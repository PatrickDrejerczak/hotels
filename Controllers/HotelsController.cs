using Microsoft.AspNetCore.Mvc;
using HotelListing.Data;

namespace HotelListing.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelsController : ControllerBase
    {

        private static readonly List<Hotel> Hotels =
        [
            new Hotel { Id = 1, Name = "Grand Plaza", Address = "123 Main St", Rating = 4.5 },
            new Hotel { Id = 2, Name = "Ocean View", Address = "456 Beach Rd", Rating = 4.8 }
        ];
        
        // GET: api/hotels
        [HttpGet]
        public ActionResult<IEnumerable<Hotel>> Get()
        {
            return Ok(Hotels);
        }

        // GET api/hotels/5
        [HttpGet("{id}")]
        public ActionResult<Hotel> Get(int id)
        {
            var hotel = Hotels.FirstOrDefault(h => h.Id == id);

            if (hotel == null)
            {
                return NotFound();
            }
            return Ok(hotel);
        }

        // POST api/hotels
        [HttpPost]
        public ActionResult<Hotel> Post([FromBody] Hotel newHotel)
        {
            if (Hotels.Any(h => h.Id == newHotel.Id))
            {
                return BadRequest("Hotel with this Id already exists");
            }
            Hotels.Add(newHotel);
            return CreatedAtAction(nameof(Get), new { id = newHotel.Id }, newHotel);
            
        }

        // PUT api/hotels/5
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] Hotel updatedHotel)
        {
            var existingHotel = Hotels.FirstOrDefault(h => h.Id == id);
            if (existingHotel == null)
            {
                return NotFound();
            }
            
            existingHotel.Rating = updatedHotel.Rating;
            existingHotel.Address = updatedHotel.Address;
            existingHotel.Name = updatedHotel.Name;

            return NoContent();
        }

        // DELETE api/hotels/5
        [HttpDelete("{id:int}")]
        public ActionResult Delete(int id)
        {
            var hotel = Hotels.FirstOrDefault(h => h.Id == id);

            if (hotel == null)
            {
                return NotFound(new { message = "Hotel not found" });
            }
            
            Hotels.Remove(hotel);
            return NoContent();
        }
    }
}
