using DVLD_DataAccess.Data;
using DVLD_DataAccess.DTOs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Business
{
    public class clsPerson
    {
        private enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;

        public int? Id { private set; get; }

        public string NationalNumber { set; get; }

        public string FirstName { set; get; }

        public string SecondName { set; get; }

        public string ThirdName { set; get; }

        public string LastName { set; get; }

        public string FullName
        {
            get
            {
                return FirstName + ' ' + SecondName + ' ' + ThirdName + ' ' + LastName;
            }
        }

        public DateTime? DateOfBirth { set; get; }

        public byte? Gendor { set; get; }

        public string Address { set; get; }

        public string Phone { set; get; }

        public string Email { set; get; }

        public int? NationalityCountryID { set; get; }

        public clsCountry countryInfo;

        public string ImagePath { set; get; }

        public clsPerson()
        {
            Id = -1;
            NationalNumber = string.Empty;
            FirstName = string.Empty;
            SecondName = string.Empty;
            ThirdName = string.Empty;
            LastName = string.Empty;
            DateOfBirth = default;
            Gendor = default;
            Address = string.Empty;
            Phone = string.Empty;
            Email = string.Empty;
            NationalityCountryID = default;
            ImagePath = string.Empty;

            _Mode = enMode.AddNew;
        }

        private clsPerson(clsPersonDTO personDTO)
        {
            this.Id = (int)personDTO.Id;
            this.NationalNumber = personDTO.NationalNumber;
            this.FirstName = personDTO.FirstName;
            this.SecondName = personDTO.SecondName;
            this.ThirdName = personDTO.ThirdName;
            this.LastName = personDTO.LastName;
            this.DateOfBirth = (DateTime)personDTO.DateOfBirth;
            this.Gendor = (byte)personDTO.Gendor;
            this.Address = personDTO.Address;
            this.Phone = personDTO.Phone;
            this.Email = personDTO.Email;
            this.NationalityCountryID = personDTO.NationalityCountryID;
            this.ImagePath = personDTO.ImagePath;
            this.countryInfo = clsCountry.Find((int)this.NationalityCountryID);

            _Mode = enMode.Update;
        }

        public static clsPerson Find(int ID)
        {
            clsPersonDTO personDTO = clsPersonData.GetPersonInfo(ID);

            return personDTO == null ? null : new clsPerson(personDTO);
        }

        public static clsPerson Find(string NationalNumber)
        {
            clsPersonDTO personDTO = clsPersonData.GetPersonInfo(NationalNumber);

            return personDTO == null ? null : new clsPerson(personDTO);
        }

        private clsPersonDTO _ToDTO()
        {
            clsPersonDTO personDTO = new clsPersonDTO();

            personDTO.Id = Id;
            personDTO.NationalNumber = NationalNumber;
            personDTO.FirstName = FirstName;
            personDTO.SecondName = SecondName;
            personDTO.ThirdName = ThirdName;
            personDTO.LastName = LastName;
            personDTO.DateOfBirth = DateOfBirth;
            personDTO.Gendor = Gendor;
            personDTO.Address = Address;
            personDTO.Phone = Phone;
            personDTO.Email = Email;
            personDTO.NationalityCountryID = NationalityCountryID;
            personDTO.ImagePath = ImagePath;

            return personDTO;
        }

        private bool _AddNewPerson()
        {
            clsPersonDTO personDTO = _ToDTO();

            this.Id = clsPersonData.AddNewPerson(personDTO);

            return (this.Id != -1);
        }

        private bool _UpdatePerson()
        {
            clsPersonDTO personDTO = _ToDTO();

            return (clsPersonData.UpdatePerson(personDTO));
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                        _Mode = enMode.Update;
                        countryInfo = clsCountry.Find((int)this.NationalityCountryID);
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    if (_UpdatePerson())
                    {
                        countryInfo = clsCountry.Find((int)this.NationalityCountryID);
                        return true;
                    }
                    else
                    {
                        return false;
                    }
            }
            return false;
        }

        public bool Delete()
        {
            return (clsPersonData.DeletePerson((int)this.Id));
        }

        public static bool Delete(int ID)
        {
            return (clsPersonData.DeletePerson(ID));
        }

        public static DataTable GetAllPeople()
        {
            return clsPersonData.GetAllPeople();
        }

        public static bool IsPersonExist(int ID)
        {
            return clsPersonData.IsPersonExist(ID);
        }

        public static bool IsPersonExist(string NationalNumber)
        {
            return clsPersonData.IsPersonExist(NationalNumber);
        }
    }
}
