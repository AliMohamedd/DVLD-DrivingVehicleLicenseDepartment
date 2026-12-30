using DVLD_DataAccess.Data;
using DVLD_DataAccess.DTOs;
using System.Data;

namespace DVLD_Business
{
    public class clsCountry
    {
        public int Id { private set; get; }
        public string CountryName { set; get; }

        public clsCountry()
        {
            this.Id = -1;
            this.CountryName = "";
        }

        private clsCountry(clsCountryDTO countryDTO)
        {
            this.Id = countryDTO.Id;
            this.CountryName = countryDTO.CountryName;
        }

        public static clsCountry Find(int countryId)
        {
            clsCountryDTO countryDTO = clsCountryData.GetCountryInfo(countryId);

            return (countryDTO == null) ? null : new clsCountry(countryDTO);
        }

        public static clsCountry Find(string countryName)
        {
            clsCountryDTO countryDTO = clsCountryData.GetCountryInfo(countryName);

            return (countryDTO == null) ? null : new clsCountry(countryDTO);
        }

        public static DataTable GetAllCountries()
        {
            return clsCountryData.GetAllCountries();
        }
    }
}
