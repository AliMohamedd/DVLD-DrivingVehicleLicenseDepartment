using System;

namespace DVLD_DataAccess.DTOs
{
    public class clsPersonDTO
    {
        public int? Id { set; get; }

        public string NationalNumber { set; get; }

        public string FirstName { set; get; }

        public string SecondName { set; get; }

        public string ThirdName { set; get; }

        public string LastName { set; get; }

        public DateTime? DateOfBirth { set; get; }

        public byte? Gendor { set; get; }

        public string Address { set; get; }

        public string Phone { set; get; }

        public string Email { set; get; }

        public int? NationalityCountryID { set; get; }

        public string ImagePath { set; get; }
    }
}
