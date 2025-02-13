// See https://aka.ms/new-console-template for more information

using L27opg1;

static double TotalWeeklySalary(List<Mechanic> list)
{
    return list.Sum(mechanic => mechanic.WeeklySalary);
}

var jens = new Mechanic("Jens", "Pøllevej", 2012, 200);
var bobs = new Foreman("Bobs", "Grønnegade", 2014, 700000, 2023, 13000);

List<Mechanic> mechanics = new() { jens, bobs };

Console.WriteLine(TotalWeeklySalary(mechanics));