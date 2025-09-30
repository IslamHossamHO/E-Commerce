using E_Commerce.Data;
using E_Commerce.DTOs;
using E_Commerce.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CustomerController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _context.Customers
                .Select(c => new GetCustomerDTO
                {
                    Name = c.Name,
                    Email = c.Email,
                    Phone = c.Phone
                })
                .ToListAsync();

            return Ok(customers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _context.Customers
                .Where(c => c.Id == id)
                .Select(c => new GetCustomerDTO
                {
                    Name = c.Name,
                    Email = c.Email,
                    Phone = c.Phone
                })
                .FirstOrDefaultAsync();

            if (customer == null) return NotFound();

            return Ok(customer);
        }

        [HttpGet("{id}/with-orders")]
        public async Task<IActionResult> GetWithOrders(int id)
        {
            var customer = await _context.Customers
                .Include(c => c.Orders)
                .Where(c => c.Id == id)
                .Select(c => new GetCustomerWithOrderDTO
                {
                    Name = c.Name,
                    Email = c.Email,
                    Phone = c.Phone,
                    Orders = c.Orders.Select(o => new GetOrderDTO
                    {
                        OrderID = o.Id,
                        Date = o.Date,
                        TotalPrice = o.TotalPrice
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (customer == null) return NotFound();

            return Ok(customer);
        }

        [HttpGet("{id}/with-orders-products")]
        public async Task<IActionResult> GetWithOrdersAndProducts(int id)
        {
            var customer = await _context.Customers
                .Include(c => c.Orders).ThenInclude(c => c.Products)
                .Where(c => c.Id == id)
                .Select(c => new GetCustomerWithOrderDTO
                {
                    Name = c.Name,
                    Email = c.Email,
                    Phone = c.Phone,
                    Orders = c.Orders.Select(o => new GetOrderDTO
                    {
                        OrderID = o.Id,
                        Date = o.Date,
                        TotalPrice = o.TotalPrice
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (customer == null) return NotFound();

            return Ok(customer);
        }


        [HttpPost]
        public async Task<IActionResult> CreateCustomer([FromBody] Create_UpdateCustomerDTO dto)
        {
            if (dto.Password != dto.ConfirmPassword)
                return BadRequest("Password and ConfirmPassword do not match");

            var customer = new Customer
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Password = dto.Password,
                ConfirmPassword = dto.ConfirmPassword
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = customer.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomer(int id, [FromBody] Create_UpdateCustomerDTO dto)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound();

            customer.Name = dto.Name;
            customer.Email = dto.Email;
            customer.Phone = dto.Phone;
            customer.Password = dto.Password;
            customer.ConfirmPassword = dto.ConfirmPassword;

            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();

            return Ok(dto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound();

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
