using System.Collections;

namespace ApiPracticeCustomer;

public class Customer
{
    public string Firstname { get; set; }
    public string Lastname { get; set; }
    public string Email { get; set; }

    public Customer(string firstname, string lastname, string email)
    {
        Firstname = firstname;
        Lastname = lastname;
        Email = email;
    }
}