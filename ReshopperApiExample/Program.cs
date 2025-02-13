/*
Opgave 4 (i Reshopper projektet, MediatR)

Bemærk at dette ikke kan testes på din computer - så prøv så godt som du kan.

Opret et nyt API endpoint (denne gang bare som Controller). Inject en MediatR ind i controlleren via IMediator interfacet.

API endpointet skal kalde en MediatR command du opretter, som bare Console.WriteLiner en streng-værdi.

Opret endnu et API endpoint (også bare som Controller). Inject en MediatR ind i controlleren via IMediator interfacet.

API endpointet skal kalde en MediatR query som returnerer en string. I API endpointet skal du så Console.WriteLine den returnerede string.

------------------------------------------------------------------------------------------------------------------------------------------

Opgave 5 (i Reshopper projektet)

Bemærk at dette ikke kan testes på din computer - så prøv så godt som du kan.

Opret et nyt API endpoint (gerne med brug af en Controller klasse, men prøv evt. at bruge et Ardalis endpoint som f.eks. ApiLoginPost klassen).

API endpointet skal tage imod et bruger ID, og returnere hvilket land den givne bruger er fra (dette er gemt i databasen i User klassen). 

Brug evt. genvejstasten “Cmd + T” for at kunne søge igennem alle eksisterende klasser og funktioner, for at se om der er en command eller query du kan bruge til at hente en bruger for et givet bruger ID.

Endpointet skal være en GET-operation. Bestem selv hvad endpointet skal hedde.

Resultatet skal returneres i en response-klasse (en ny klasse der oprettes, med en Country property).
 */

using MediatR;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMediatR(typeof(Program).Assembly);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();