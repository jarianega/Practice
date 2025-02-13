

var users = new[]
{
    new User()
    {
        FirstName = "John",
        LastName = "Hitler",
        Email = "john@hitler.dk",
        Age = 13,
        IsPremiumMember = false
    },
    new User()
    {
        FirstName = "Nunni",
        LastName = "Pus",
        Email = "jaga@live.dk",
        Age = 28,
        IsPremiumMember = true
    },
    new User()
    {
        FirstName = "Bobs",
        LastName = "Bobsen",
        Email = "mathias.lorenzen@live.com",
        Age = 28,
        IsPremiumMember = true
    }
};

void SendMail(string emailAddress, string text)
{
    Console.WriteLine(text + " sent to " + emailAddress);
}

void SendMails(string[] emailAddresses, string text)
{
    foreach (var emailAddress in emailAddresses)
    {
        SendMail(emailAddress, text);
    }
}

int CalculateSum(int[] numbers)
{
    var result = 0;
    foreach (var number in numbers)
    {
        result += number;
    }

    return result;
}

void SendMailsToPremiumUsersOfAge(User[] users, int? ageThreshold, string oldText, string youngText) 
{
    foreach (var user in users)
    {
        if (user.IsPremiumMember)
        {
            if (user.Age > ageThreshold)
            {
                SendMail(user.Email, oldText);
            }
            else
            {
                SendMail(user.Email, youngText);
            }
        }
    }
}

void SendMailsToPremiumUsers(User[] users, Func<User, bool> userFilterFunction, Func<User, string?> textSelectorFunction) 
{
    foreach (var user in users)
    {
        if (userFilterFunction(user))
        {
            string? emailText = textSelectorFunction(user);
            if (emailText != null)
            {
                SendMail(user.Email, emailText);
            }
        }
    }
}

/*
SendMailsToPremiumUsers(
    users, 
    user => user.IsPremiumMember,
    user => user.Age > 30 ? "Hej gamle!" : "Hej!");
*/

T[] GetValuesFromUsers<K, T>(K[] users, Func<K, T> userValueFunction)
{
    var values = new List<T>();
    foreach (var user in users)
    {
        values.Add(userValueFunction(user));
    }

    return values.ToArray();
}

string[] GetStringsFromUsers(User[] users, Func<User, string> userStringFunction)
{
    var strings = new List<string>();
    foreach (var user in users)
    {
        strings.Add(userStringFunction(user));
    }

    return strings.ToArray();
}

SendMails(users.Select(user => user.Email).ToArray(), "Hej!");

SendMails(GetValuesFromUsers(users, user => user.Email), "Hej!");

CalculateSum(GetValuesFromUsers(users, user => user.Age));

/*
var averageAge = users
    .Select(user => user.Age)
    .Where(age => age > 30)
    .Average();
*/

class User
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    
    public int Age { get; set; }
    
    public string Email { get; set; }
    
    public bool IsPremiumMember { get; set; }
}