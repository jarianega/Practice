namespace L27opg1;

public class Foreman : Mechanic
{
    public int AppointmentForemanYear { get; set; }
    public double PaySupplement { get; set; }

    public Foreman(string name, string address, int apprenticeshipTestYear, double hourlyWage, int appointmentForemanYear, double paySupplement) : base(name, address, apprenticeshipTestYear, hourlyWage)
    {
        ApprenticeshipTestYear = appointmentForemanYear;
        PaySupplement = paySupplement;
    }

    public override double WeeklySalary => base.WeeklySalary + PaySupplement;
}