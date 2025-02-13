//var service = new SuperAwesomeUserService(new HotmailEmailSender());
//var user = service.CreateUser("mathias", "mathias.lorenzen@live.com");

using Microsoft.Extensions.DependencyInjection;

var serviceCollection = new ServiceCollection();
serviceCollection.AddSingleton<IEmailSender, HotmailEmailSender>();
serviceCollection.AddTransient<SuperAwesomeUserService, SuperAwesomeUserService>();

var serviceProvider = serviceCollection.BuildServiceProvider();

var userService = serviceProvider.GetRequiredService<SuperAwesomeUserService>();
var user = userService.CreateUser("mathias", "mathias.lorenzen@live.com");

class HotmailEmailSender : IEmailSender
{
    public HotmailEmailSender()
    {
        
    }
    
    public void SendMail(string emailAddress, string text)
    {
        //TODO: send hotmail
    }
}

class User
{
    public string Name { get; set; }
    public string EmailAddress { get; set; }
}

class SuperAwesomeUserService
{
    private readonly IEmailSender _emailSender;

    public SuperAwesomeUserService(IEmailSender emailSender)
    {
        _emailSender = emailSender;
    }
    
    public User CreateUser(string name, string emailAddress)
    {
        var createdUser = new User()
        {
            Name = "awesome-" + name,
            EmailAddress = emailAddress
        };

        _emailSender.SendMail(emailAddress, "Welcome!");

        return createdUser;
    }
}

class EmailSender : IEmailSender
{
    public void SendMail(string emailAddress, string text)
    {
    }
}

internal interface IEmailSender
{
    void SendMail(string emailAddress, string text);
}