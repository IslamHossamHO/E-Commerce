using E_Commerce.Data;
using E_Commerce.DTOs;
using E_Commerce.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerProfileController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CustomerProfileController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var profile = await _context.CustomerProfiles
                .Where(p => p.Id == id)
                .Select(p => new GetCustomerProfileDTO
                {
                    Id = p.Id,
                    Adress = p.Adress,
                    CustomerID = p.CustomerID
                })
                .FirstOrDefaultAsync();

            if (profile == null) return NotFound();
            return Ok(profile);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Create_UpdateCustomerProfileDTO dto)
        {
            var profile = new CustomerProfile
            {
                Adress = dto.Adress,
                CustomerID = dto.CustomerID
            };

            _context.CustomerProfiles.Add(profile);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = profile.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Create_UpdateCustomerProfileDTO dto)
        {
            var profile = await _context.CustomerProfiles.FindAsync(id);
            if (profile == null) return NotFound();

            profile.Adress = dto.Adress;
            profile.CustomerID = dto.CustomerID;

            _context.CustomerProfiles.Update(profile);
            await _context.SaveChangesAsync();

            return Ok(dto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var profile = await _context.CustomerProfiles.FindAsync(id);
            if (profile == null) return NotFound();

            _context.CustomerProfiles.Remove(profile);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
