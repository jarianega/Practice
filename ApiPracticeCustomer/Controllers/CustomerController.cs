using Microsoft.AspNetCore.Mvc;

namespace ApiPracticeCustomer.Controllers;

[ApiController]
[Route("customers")]
public class CustomerController : ControllerBase
{
    [HttpGet(Name = "GetCustomers")]
    [Route("all")]
    public IEnumerable<Customer> Get()
    {
        return Storage.Customers;
    }
    
    [HttpGet(Name = "GetCustomerByEmail")]
    [Route("by-email")]
    public ActionResult<Customer> GetByEmail([FromQuery] string email)
    {
        foreach (var customer in Storage.Customers)
        {
            if (customer.Email == email)
            {
                return customer;
            }
        }

        return NotFound();
    }
    
    [HttpPost(Name = "CreateCustomer")]
    [Route("create")]
    public void Create([FromBody] CreateRequest createRequest)
    {
        Customer customer = new(createRequest.Firstname, createRequest.LastName, createRequest.Email);
        Storage.StoreCustomer(customer);
    }
}