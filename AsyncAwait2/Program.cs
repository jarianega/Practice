using System.Data;
using System.Security.Cryptography;

async Task<string> SendEmail(string email)
{
    await Task.Delay(3000);
    Console.WriteLine("Email sent to " + email);

    return email + "has received a mail";
}

var emails = new[]
{
    "mathias.lorenzen@live.com",
    "jaga@live.dk"
};

/*
List<Task<string>> tasks = new List<Task<string>>();

foreach (var email in emails)
{
    Task<string> task = SendEmail(email);
    tasks.Add(task);
}
*/

//var tasks = emails.Select(email => SendEmail(email));
var tasks = emails.Select(SendEmail);

var taskstrings = await Task.WhenAll(tasks);

foreach (var taskstring in taskstrings)
{
    Console.WriteLine(taskstring);
}

Console.WriteLine("Emails were sent!");
