using System;
using System.Linq;

namespace HomeAffairsDigitalIdentityProcessor
{
    public class CitizenProfile
    {
        public string FullName { get; set; }
        public string IDNumber { get; set; }
        public int Age { get; private set; }
        public string CitizenshipStatus { get; set; }

        public CitizenProfile(string name, string id, string citizenship)
        {
            FullName = name;
            IDNumber = id;
            CitizenshipStatus = citizenship;
            Age = CalculateAge(id);
        }

        private int CalculateAge(string id)
        {
            if (string.IsNullOrEmpty(id) || id.Length < 6) return 0;
            try
            {
                int yearPart = int.Parse(id.Substring(0, 2));
                int month = int.Parse(id.Substring(2, 2));
                int day = int.Parse(id.Substring(4, 2));
                int currentYear = DateTime.Now.Year;
                int century = (yearPart <= (currentYear % 100)) ? 2000 : 1900;
                DateTime birthDate = new DateTime(century + yearPart, month, day);
                int age = currentYear - birthDate.Year;
                if (DateTime.Now < birthDate.AddYears(age)) age--;
                return age;
            }
            catch { return 0; }
        }

        public string ValidateID()
        {
            if (string.IsNullOrEmpty(IDNumber) || IDNumber.Length != 13 || !IDNumber.All(char.IsDigit))
                return "Invalid ID. Ensure it is 13 digits and numeric.";
            return $"Valid ID. Citizen is {Age} years old.";
        }
    }
}
