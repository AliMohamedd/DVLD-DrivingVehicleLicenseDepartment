using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace DVLD_Presentation.General
{
    public class clsValidation
    {
        public static bool IsValidName(string Name)
        {
            string pattern = @"^[A-Za-z-]*$";

            Regex reg = new Regex(pattern);

            return reg.IsMatch(Name);
        }

        public static bool IsValidNationalNumber(string NationalNo)
        {
            string pattern = @"^[1-9A-Za-z][0-9A-Za-z]*$";

            Regex reg = new Regex(pattern);

            return reg.IsMatch(NationalNo);
        }

        public static bool IsValidEmail(string Email)
        {
            string pattern = @"^[a-zA-Z0-9.!#$%&'*+-/=?^_`{|}~]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$";

            Regex reg = new Regex(pattern);

            return reg.IsMatch(Email);
        }

        public static bool IsValidPhoneNumber(string number)
        {
            string pattern = @"^[1-9][0-9]*$";

            Regex reg = new Regex(pattern);

            return reg.IsMatch(number);
        }

        public static bool IsValidAddress(string address)
        {
            string pattern = @"^[a-zA-Z0-9-, ]*$";

            Regex reg = new Regex(pattern, RegexOptions.Multiline);

            return reg.IsMatch(address);
        }

    }
}
