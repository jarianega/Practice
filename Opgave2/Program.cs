/*
Opgave 2 (nyt projekt, async/await)

Opret en async metode til at hente en bruger givet et bruger-ID (metoden skal rent faktisk ikke gøre noget, men bare udføre et Task.Delay). I metoden returneres en ny bruger (definer selv bruger-klassen og opret instansen som metodens retur-værdi og fyld den ud med arbitrære værdier).

Kald denne metode, og Console.WriteLine brugeren (altså returværdien fra metodekaldet) i konsollen.

Udvid dit program til at hente to brugere på samme tid, og printe resultatet af de to brugere når de begge er hentet.

Udvid dit program til at kunne tage en arbitrær mængde bruger ID’er (lav et array med bruger ID’er at teste med), starter hentningen af alle brugere på samme tid, og derefter printer resultatet af alle brugerne når de er hentet.

Udvid dit program til at bruge Task.WhenAll til at vente på alle dine bruger-hentninger i stedet for at vente på dem individuelt i et foreach-loop.

Udvid dit program til at bruge Linq til at omdanne dit bruger-ID-array til et Task<User> array i stedet for at starte alle tasks individuelt i et foreach-loop.
 */

async Task<User> GetUserById(string id)
{
 await Task.Delay(1000);

 return new User("navn", 20, id);
}

var user = await GetUserById("1234");

Console.WriteLine(user.Name + " " + user.Age + " " + user.Id);

var task1 = GetUserById("1");
var task2 = GetUserById("2");

var user1 = await task1;
var user2 = await task2;

Console.WriteLine(user1.Name + " og " + user2.Name);

// async Task<User[]> GetUsersById(string[] userIds)
// {
//  User[] users = new User[] { };
//  for (int i = 0; i < userIds.Length; i++)
//  {
//   await Task.Delay(1000);
//
//   users[i] = new User("navn", 20, userIds[i]);
//  }
//
//  return users;
// }

User[] users =
{
 new User("1", 2, "3"),
 new User("4", 5, "6"),
 new User("7", 8, "9"),
 new User("10", 11, "12"),
 new User("13", 14, "15")
};

List<Task<User>> userTaskList = new List<Task<User>>();

foreach (var u in users)
{
 userTaskList.Add(GetUserById(u.Id));
}

foreach (var task in userTaskList)
{
 var temp = await task;
 Console.WriteLine(temp.Name);
}

Console.WriteLine(await Task.WhenAll(userTaskList));

var userTasks = users.Select(user => GetUserById(user.Id));

class User
{
 public string Name { get; set; }
 public int Age { get; set; }
 public string Id { get; set; }

 public User(string name, int age, string id)
 {
  Name = name;
  Age = age;
  Id = id;
 }
}