namespace CRUDStoredProcedure.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? DateofBirth { get; set; }
        public string? DateofJoining { get; set; }

        public int Age
        {
            get
            {
                if (!DateTime.TryParse(DateofBirth, out DateTime dob))
                    return 0;

                var age = DateTime.Now.Year - dob.Year;
                if (DateTime.Now < dob.AddYears(age))
                    age--;

                return age;
            }
        }

        public string AgeCategory => Age >= 18 ? "Adult" : "Minor";

        public int DaysSinceJoining
        {
            get
            {
                if (!DateTime.TryParse(DateofJoining, out DateTime doj))
                    return 0;

                return (DateTime.Now - doj).Days;
            }
        }

        public string EnrollmentStatus
        {
            get
            {
                if (DaysSinceJoining < 30) return "New";
                if (DaysSinceJoining < 365) return "Active";
                return "Veteran";
            }
        }
    }
}
