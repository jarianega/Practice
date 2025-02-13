namespace L21opg1;

public class Person
{
    private readonly List<Dog> _dogs = new();
    
    public string Name { get; set; }
    public string Cpr { get; }
    public string Phone { get; set; }

    public List<Dog> Dogs => new(_dogs);

    public Person(string name, string cpr, string phone)
    {
        Name = name;
        Cpr = cpr;
        Phone = phone;
    }

    public void AddDog(Dog dog)
    {
        _dogs.Add(dog);
        dog.Person = this;
    }
    
    public void RemoveDog(Dog dog)
    {
        _dogs.Remove(dog);
        dog.Person = null;
    }

    public override string ToString()
    {
        return Name + " " + " " + Cpr + " " + Phone;
    }
}