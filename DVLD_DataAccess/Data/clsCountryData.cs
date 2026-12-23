using DVLD_DataAccess.DTOs;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess.Data
{
    public class clsCountryData
    {
        public static clsCountryDTO Find(int iD)
        {
            clsCountryDTO countryDTO = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT * FROM Countries WHERE CountryID = @countryID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@countryID", iD);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                countryDTO = new clsCountryDTO();

                                countryDTO.Id = (int)reader["CountryID"];
                                countryDTO.CountryName = reader["CountryName"].ToString();
                            }
                        }
                    }
                }

                return countryDTO;
            }
            catch
            {
                throw;
            }
        }

        public static clsCountryDTO Find(string countryName)
        {
            clsCountryDTO countryDTO = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT * FROM Countries WHERE CountryName = @countryName";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@countryName", countryName);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                countryDTO = new clsCountryDTO();

                                countryDTO.Id = (int)reader["CountryID"];
                                countryDTO.CountryName = reader["CountryName"].ToString();
                            }
                        }
                    }
                }

                return countryDTO;
            }
            catch
            {
                throw;
            }
        }

        public static DataTable GetAllCountries()
        {
            DataTable dtCountries = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT * FROM Countries;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            dtCountries = new DataTable();
                            dtCountries.Load(reader);
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return dtCountries;
        }
    }
}
