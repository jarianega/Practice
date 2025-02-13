namespace L27opg1;

public class Mechanic : Person
{
    public int ApprenticeshipTestYear { get; set; }
    public double HourlyWage { get; set; }

    public Mechanic(string name, string address, int apprenticeshipTestYear, double hourlyWage) : base(name, address)
    {
        ApprenticeshipTestYear = apprenticeshipTestYear;
        HourlyWage = hourlyWage;
    }

    public virtual double WeeklySalary => HourlyWage * 37;
}