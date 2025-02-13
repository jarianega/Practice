/*
Opgave 3 (nyt projekt, dependency injection)

Lav en UserService som injecter en IEmailSender (ny interface) ind via sin constructor. IEmailSenderen har en SendMail metode, som kaldes fra UserService’s CreateUser metode (denne oprettes også).

Lav en klasse der hedder MyEmailSender som implementerer IEmailSender interfacet.

Både SendMail implementationen i MyEmailSender og CreateUser skal lave Console.WriteLines, så man er sikker på at de bliver kaldt korrekt.

Brug manuel dependency injection til at oprette en instans af en UserService, med en MyEmailSender injectet ind som afhængighed i constructoren. Test at CreateUser kaldet virker, og at det også kalder SendMail ordentligt.

Installer NuGet pakken Microsoft.Extensions.DependencyInjection ind i projektet.

Opret en ServiceCollection. I denne ServiceCollection skal det eksisterende dependency-træ tilføjes med AddTransient.

Omdan din ServiceCollection til en ServiceProvider med BuildServiceProvider metoden.

Brug din ServiceProvider til at hente en IEmailSender instans via GetRequiredService metoden.

Tjek at din IEmailSender virker ved at kalde SendMail.

Brug din ServiceProvider til at hente en UserService instans via GetRequiredService metoden.

Tjek at din UserService virker ved at kalde CreateUser, og at den også kalder sin MailSender’s SendMail metode korrekt.
 */

using Microsoft.Extensions.DependencyInjection;

var userService = new UserService(new MyEmailSender());
userService.CreateUser();

var serviceCollection = new ServiceCollection();
serviceCollection.AddTransient<IEmailSender,MyEmailSender>();
serviceCollection.AddTransient<UserService,UserService>();

var serviceProvider = serviceCollection.BuildServiceProvider();
var emailSender = serviceProvider.GetRequiredService<IEmailSender>();
emailSender.SendMail();

var userServiceRequired = serviceProvider.GetRequiredService<UserService>();
userServiceRequired.CreateUser();

class UserService
{
 private IEmailSender _emailsender;

 public UserService(IEmailSender emailsender)
 {
  _emailsender = emailsender;
 }

 public void CreateUser()
 {
  _emailsender.SendMail();
  Console.WriteLine("User created");
 }
}

interface IEmailSender
{
 public void SendMail();
}

class MyEmailSender : IEmailSender
{
 public void SendMail()
 {
  Console.WriteLine("Mail sent with MyEmailSender");
 }
}