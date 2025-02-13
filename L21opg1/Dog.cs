namespace L21opg1;

public class Dog
{
    public int Number { get; }
    public string Name { get; set; }
    internal Person? Person { get; set; }

    public Dog(int number, string name)
    {
        Number = number;
        Name = name;
    }

    public override string ToString()
    {
        if (Person != null)
        {
            return Name + " " + Number + " owner: " + Person.ToString();
        }

        return Name + " " + Number;
    }
}