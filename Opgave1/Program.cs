/*
Opgave 1 (nyt projekt, LINQ)

Opret en bruger-klasse med en alder og et navn. 

Lav et array med 5 forskellige brugere (2 som er under 20 år, og 3 som er over 20 år).

Brug LINQ til at finde alle brugere som er over 20 år.

Brug LINQ til at finde de 2 første af de brugere som er over 20 år.

Brug LINQ til at finde de første 2 af de brugere som er over 20 år, og omdanne disse til et array af deres navne.
 */

User[] users =
{
    new ("bobs", 31),
    new ("nunni", 28),
    new ("mathias", 31),
    new ("john hitler", 13),
    new ("sidste person", 18)
};

User[] usersOverTwenty = users
    .Where(user => user.Age > 20)
    .ToArray();

User[] firstTwoUsersOverTwenty = users
    .Where(user => user.Age > 20)
    .Take(2)
    .ToArray();

string[] firstTwoUsersOverTwentysNames = users
    .Where(user => user.Age > 20)
    .Take(2)
    .Select(user => user.Name)
    .ToArray();

foreach (var user in users)
{
    Console.WriteLine(user.Name);
}
foreach (var user in usersOverTwenty)
{
    Console.WriteLine(user.Name);
}
foreach (var user in firstTwoUsersOverTwenty)
{
    Console.WriteLine(user.Name);
}
foreach (var name in firstTwoUsersOverTwentysNames)
{
    Console.WriteLine(name);
}

class User
{
    public string Name { get; set; }
    public int Age { get; set; }

    public User(string name, int age)
    {
        Name = name;
        Age = age;
    }
}