using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess.DTOs
{
    public class clsPersonDTO
    {
        public int ID { set; get; }

        public string nationalNumber { set; get; }

        public string firstName { set; get; }

        public string secondName { set; get; }

        public string thirdName { set; get; }

        public string lastName { set; get; }

        public DateTime dateOfBirth { set; get; }

        public byte gendor { set; get; }

        public string address { set; get; }

        public string phone { set; get; }

        public string email { set; get; }

        public int nationalityCountryID { set; get; }

        public string imagePath { set; get; }
    }
}
