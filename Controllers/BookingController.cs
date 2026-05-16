using Microsoft.AspNetCore.Mvc;
using mcv_project2024.DO;
using mcv_project2024.Module.DAL;

namespace mcv_project2024.Controllers
{



    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase, ICRUD<Booking>
    {
        private readonly BookingService _bookingService;

        public BookingController(BookingService bookingService)
        {
            _bookingService = bookingService;
        }


        // Create Booking
        [HttpPost("create")]
        public async Task<IActionResult> PUT([FromBody] Booking booking_)
        {
            try
            {
                var booking = await _bookingService.CreateAsync(booking_.PassengerID, booking_.FlightId);
                var addedBooking = await _bookingService.AddAsync(booking);
                return Ok(addedBooking);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // Get Booking by ID or by Passenger ID
         [HttpGet("get/{id}")]
        public async Task<IActionResult> GET(int id) { return await GET(id, null); }


        [HttpGet("getBy/{id, searchType}")]
        public async Task<IActionResult> GET(int id, [FromQuery] int? searchType = null)
        {
            // Default to BookingId if not specified
            int typeToUse = searchType ?? (int)BookingSearchType.BookingId;

            if (typeToUse == (int)BookingSearchType.PassengerId)
            {
                var bookings = await _bookingService.GetByPassengerIdAsync(id);
                if (bookings != null && bookings.Any())
                {
                    return Ok(bookings);
                }
                return NotFound($"Bookings for passenger ID {id} not found.");
            }

            var booking = await _bookingService.GetByIdAsync(id);
            if (booking != null)
            {
                return Ok(booking);
            }
            return NotFound($"Booking with ID {id} not found.");
        }

            // Get all Booking
            [HttpGet("all")]
            public async Task<IActionResult> GET()
            {
                var bookings = await _bookingService.GetAllAsync();
                return Ok(bookings);
            }

            // Update Booking
            [HttpPut("update/{id}")]
            public async Task<IActionResult> PUT(int id, [FromBody] Booking updatedBooking)
            {
                var booking = await _bookingService.UpdateAsync(id, updatedBooking);
                if (booking != null)
                {
                    return Ok(booking);
                }
                return NotFound($"Booking with ID {id} not found.");
            }

            // Delete Booking
            [HttpDelete("delete/{id}")]
            public async Task<IActionResult> DELETE(int id)
            {
                var result = await _bookingService.DeleteAsync(id);
                if (result)
                {
                    return Ok($"Booking with ID {id} deleted successfully.");
                }
                return NotFound($"Booking with ID {id} not found.");
            }

        }

    }
