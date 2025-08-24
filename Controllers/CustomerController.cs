using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace CustomerApi.Controllers
{
    /// <summary>
    /// Controller for customer-related operations.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        // In-memory customer store for demo purposes
        private static readonly Dictionary<int, Customer> Customers = new()
        {
            { 1, new Customer { Id = 1, Name = "Alice" } },
            { 2, new Customer { Id = 2, Name = "Bob" } }
        };

        /// <summary>
        /// Get a customer by their unique Id.
        /// </summary>
        /// <param name="id">Customer Id</param>
        /// <returns>Customer details if found, otherwise NotFound</returns>
        [HttpGet("{id}")]
        public ActionResult<Customer> GetCustomerById(int id)
        {
            if (Customers.TryGetValue(id, out var customer))
            {
                return Ok(customer);
            }
            return NotFound();
        }
    }

    /// <summary>
    /// Customer model
    /// </summary>
    public class Customer
    {
        /// <summary>
        /// Unique identifier for the customer
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Name of the customer
        /// </summary>
        public string Name { get; set; }
    }
}
