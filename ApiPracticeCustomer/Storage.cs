namespace ApiPracticeCustomer;

public class Storage
{
    private static List<Customer> _customers = new ();

    public static List<Customer> Customers
    {
        get => _customers;

        set => _customers = value;
    }

    public static void StoreCustomer(Customer customer)
    {
        _customers.Add(customer);
    }
}