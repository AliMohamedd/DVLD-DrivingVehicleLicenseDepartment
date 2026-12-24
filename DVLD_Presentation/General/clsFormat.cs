using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Presentation.General
{
    internal class clsFormat
    {
        public static string StringDate(DateTime dt)
        {
            return dt.ToString("dd/MMM/yyyy");
        }

        public static string DateFormat()
        {
            return "dd/MMM/yyyy";
        }
    }
}
