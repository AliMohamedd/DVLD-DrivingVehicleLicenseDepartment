using DVLD_DataAccess.Data;
using DVLD_DataAccess.DTOs;
using System;
using System.Data;

namespace DVLD_Business
{
    public class clsPerson
    {
        private enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;

        public int Id { private set; get; }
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
        public DateTime DateOfBirth { set; get; }
        public byte Gendor { set; get; }
        public string Address { set; get; }
        public string Phone { set; get; }
        public string Email { set; get; }
        public int NationalityCountryID { set; get; }
        public clsCountry CountryInfo { private set; get; }
        public string ImagePath { set; get; }

        public clsPerson()
        {
            this.Id = -1;
            this.NationalNumber = string.Empty;
            this.FirstName = string.Empty;
            this.SecondName = string.Empty;
            this.ThirdName = string.Empty;
            this.LastName = string.Empty;
            this.DateOfBirth = default;
            this.Gendor = default;
            this.Address = string.Empty;
            this.Phone = string.Empty;
            this.Email = string.Empty;
            this.NationalityCountryID = default;
            this.ImagePath = string.Empty;
            
            this._Mode = enMode.AddNew;
        }

        private clsPerson(clsPersonDTO personDTO)
        {
            this.Id = personDTO.Id;
            this.NationalNumber = personDTO.NationalNumber;
            this.FirstName = personDTO.FirstName;
            this.SecondName = personDTO.SecondName;
            this.ThirdName = personDTO.ThirdName;
            this.LastName = personDTO.LastName;
            this.DateOfBirth = (DateTime)personDTO.DateOfBirth;
            this.Gendor = personDTO.Gendor;
            this.Address = personDTO.Address;
            this.Phone = personDTO.Phone;
            this.Email = personDTO.Email;
            this.NationalityCountryID = personDTO.NationalityCountryID;
            this.ImagePath = personDTO.ImagePath;
            this.CountryInfo = clsCountry.Find(this.NationalityCountryID);

            this._Mode = enMode.Update;
        }

        public static clsPerson Find(int personId)
        {
            clsPersonDTO personDTO = clsPersonData.GetPersonInfo(personId);

            return personDTO == null ? null : new clsPerson(personDTO);
        }

        public static clsPerson Find(string nationalNumber)
        {
            clsPersonDTO personDTO = clsPersonData.GetPersonInfo(nationalNumber);

            return personDTO == null ? null : new clsPerson(personDTO);
        }

        private clsPersonDTO _ToDTO()
        {
            clsPersonDTO personDTO = new clsPersonDTO();

            personDTO.Id = this.Id;
            personDTO.NationalNumber = this.NationalNumber;
            personDTO.FirstName = this.FirstName;
            personDTO.SecondName = this.SecondName;
            personDTO.ThirdName = this.ThirdName;
            personDTO.LastName = this.LastName;
            personDTO.DateOfBirth = this.DateOfBirth;
            personDTO.Gendor = this.Gendor;
            personDTO.Address = this.Address;
            personDTO.Phone = this.Phone;
            personDTO.Email = this.Email;
            personDTO.NationalityCountryID = this.NationalityCountryID;
            personDTO.ImagePath = this.ImagePath;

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
            switch (this._Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                        this._Mode = enMode.Update;
                        this.CountryInfo = clsCountry.Find(this.NationalityCountryID);
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    if (_UpdatePerson())
                    {
                        this.CountryInfo = clsCountry.Find((int)this.NationalityCountryID);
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
            return (clsPersonData.DeletePerson(this.Id));
        }

        public static bool Delete(int personId)
        {
            return clsPersonData.DeletePerson(personId);
        }

        public static bool IsPersonExist(int personId)
        {
            return clsPersonData.IsPersonExist(personId);
        }

        public static bool IsPersonExist(string nationalNumber)
        {
            return clsPersonData.IsPersonExist(nationalNumber);
        }

        public static DataTable GetAllPeople()
        {
            return clsPersonData.GetAllPeople();
        }
    }
}
