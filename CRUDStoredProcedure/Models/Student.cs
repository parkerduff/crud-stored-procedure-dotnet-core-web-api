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
                if (string.IsNullOrEmpty(DateofBirth)) return 0;
                try
                {
                    var dob = DateTime.Parse(DateofBirth);
                    return (int)((DateTime.Now - dob).TotalDays / 365.25);
                }
                catch { return 0; }
            }
        }

        public string AgeCategory => Age >= 18 ? "Adult" : "Minor";

        public int DaysSinceJoining
        {
            get
            {
                if (string.IsNullOrEmpty(DateofJoining)) return 0;
                try
                {
                    var doj = DateTime.Parse(DateofJoining);
                    return (DateTime.Now - doj).Days;
                }
                catch { return 0; }
            }
        }

        public string EnrollmentStatus =>
            DaysSinceJoining < 30 ? "New" :
            DaysSinceJoining < 365 ? "Active" : "Veteran";
    }
}
