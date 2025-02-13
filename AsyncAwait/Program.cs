using Flurl.Http;

void GetGoogleSync(int i)
{
    var googleHtml = new FlurlClient()
        .Request("https://google.com")
        .GetStringAsync()
        .Result;
    Console.WriteLine(DateTime.Now + ": Downloaded Google #" + i + " (" + googleHtml.Length + " bytes)");
}

async Task<string> GetStuff(string actionType)
{
    string? stuff = await new FlurlClient()
        .Request("https://google.com")
        .GetStringAsync();
    Console.WriteLine(actionType + " was performed");

    return stuff;
}

Task<string> mongoDbTask = GetStuff("mongoDB");
Task<string> elasticsearchTask = GetStuff("elasticsearch");

string mongoDbResult = await mongoDbTask;
string elasticsearchResult = await elasticsearchTask;

GetStuff("email: " + "mongoDbResult" + ", " + "elasticsearchResult");

Console.ReadLine();