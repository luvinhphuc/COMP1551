namespace Festify.Models
{
    //a crew record adds a department
    //and a work schedule to the shared contact details
    public sealed class Crew : Person
    {
        //the editor reads this list
        //so its choices match the employment rules below
        public static IReadOnlyList<string> EmploymentTypes { get; } = Array.AsReadOnly(new[] { "FullTime", "PartTime" });
        private string department;
        private decimal hourlyRate; //pay for one hour of work
        private string employmentType = string.Empty;
        private byte weeklyHours; //whole hours per person per week

        public Crew(string fullName, string phoneNumber, string email, string department,
            decimal hourlyRate, string employmentType, int weeklyHours, int personID = 0)
            : base(fullName, phoneNumber, email, personID)
        {
            //the model enforces the department column width
            //the service separately checks
            //that the department is still available when saving
            this.department = ModelValidation.Text(department, 30, nameof(Department));
            HourlyRate = hourlyRate;
            SetEmployment(employmentType, weeklyHours);
        }

        public override string Role => "Crew";

        public string Department
        {
            get => department;
            set => department = ModelValidation.Text(value, 30, nameof(Department));
        }

        public decimal HourlyRate
        {
            get => hourlyRate;
            set => hourlyRate = ModelValidation.Money(value, nameof(HourlyRate));
        }

        //changing either part of a schedule
        //requires checking the other part
        public string EmploymentType => employmentType;
        public byte WeeklyHours => weeklyHours;

        //calculate weekly cost from the current rate
        //and hours so changes appear in both reports
        //for example, a crew member working 30 hours at a rate
        //of 20 contributes 600 to their department for the week
        public decimal WeeklyCost => HourlyRate * WeeklyHours;

        //validate the type and hours together
        //so a failed edit preserves both values
        public void SetEmployment(string employmentType, int weeklyHours)
        {
            if (employmentType == null)
                throw new ArgumentNullException(nameof(employmentType));

            //full-time work starts at 25 hours
            //where the part-time range ends at 24
            //an unknown employment type has no valid hours range
            bool validHours;
            //the schedule describes a week even though the festival
            //runs for three days, so the weekly payroll figure uses
            //the full contracted hours
            if (employmentType == "FullTime")
            {
                validHours = weeklyHours >= 25 && weeklyHours <= 40;
            }
            else if (employmentType == "PartTime")
            {
                validHours = weeklyHours >= 1 && weeklyHours <= 24;
            }
            else
            {
                throw new ArgumentException("Employment type must be FullTime or PartTime.");
            }

            //the range is checked
            //while the hours are still a signed integer
            //so a negative input cannot wrap to a valid byte
            if (!validHours)
            {
                throw new ArgumentException(
                    "FullTime requires 25–40 weekly hours; PartTime requires 1–24.");
            }

            //only a validated range reaches the byte conversion
            this.employmentType = employmentType;
            this.weeklyHours = (byte)weeklyHours;
        }
    }
}
