using DVLD_DataAccess.DTOs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess.Data
{
    public class clsPersonData
    {
        public static clsPersonDTO GetPersonInfo(int iD)
        {
            clsPersonDTO personDTO = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT * FROM People WHERE PersonID = @PersonID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PersonID", iD);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                personDTO = new clsPersonDTO();

                                personDTO.ID = iD;
                                personDTO.nationalNumber = reader["NationalNo"].ToString();
                                personDTO.firstName = reader["FirstName"].ToString();
                                personDTO.secondName = reader["SecondName"].ToString();
                                personDTO.lastName = reader["LastName"].ToString();
                                personDTO.dateOfBirth = (DateTime)reader["DateOfBirth"];
                                personDTO.gendor = (byte)reader["Gendor"];
                                personDTO.address = reader["Address"].ToString();
                                personDTO.phone = reader["Phone"].ToString();
                                personDTO.nationalityCountryID = (int)reader["NationalityCountryID"];


                                if (reader["ThirdName"] != DBNull.Value)
                                    personDTO.thirdName = reader["ThirdName"].ToString();
                                else
                                    personDTO.thirdName = "";

                                if (reader["Email"] != DBNull.Value)
                                    personDTO.email = reader["Email"].ToString();
                                else
                                    personDTO.email = "";

                                if (reader["ImagePath"] != DBNull.Value)
                                    personDTO.imagePath = reader["ImagePath"].ToString();
                                else
                                    personDTO.imagePath = "";
                            }
                        }
                    }
                }
            }
            catch
            {
                throw;
            }


            return personDTO;
        }

        public static clsPersonDTO GetPersonInfo(string nationalNumber)
        {
            clsPersonDTO personDTO = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT * FROM People WHERE NationalNo = @NationalNumber";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@NationalNumber", nationalNumber);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                personDTO = new clsPersonDTO();

                                personDTO.nationalNumber = nationalNumber;
                                personDTO.ID = (int)reader["PersonID"];
                                personDTO.firstName = reader["FirstName"].ToString();
                                personDTO.secondName = reader["SecondName"].ToString();
                                personDTO.lastName = reader["LastName"].ToString();
                                personDTO.dateOfBirth = (DateTime)reader["DateOfBirth"];
                                personDTO.gendor = (byte)reader["Gendor"];
                                personDTO.address = reader["Address"].ToString();
                                personDTO.phone = reader["Phone"].ToString();
                                personDTO.nationalityCountryID = (int)reader["NationalityCountryID"];

                                if (reader["ThirdName"] != DBNull.Value)
                                    personDTO.thirdName = reader["ThirdName"].ToString();
                                else
                                    personDTO.thirdName = "";

                                if (reader["Email"] != DBNull.Value)
                                    personDTO.email = reader["Email"].ToString();
                                else
                                    personDTO.email = "";

                                if (reader["ImagePath"] != DBNull.Value)
                                    personDTO.imagePath = reader["ImagePath"].ToString();
                                else
                                    personDTO.imagePath = "";
                            }
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return personDTO;
        }

        public static int AddNewPerson(clsPersonDTO personDTO)
        {
            int iD = -1;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"INSERT INTO People (NationalNo, FirstName, SecondName,
                                     ThirdName, LastName, DateOfBirth, Gendor, Address, Phone, Email,
                                     NationalityCountryID, ImagePath)
                                     VALUES (@nationalNumber, @firstName, @secondName, @thirdName,
                                     @lastName, @dateOfBirth, @gendor, @address, @phone, @email,
                                     @nationalityCountryID, @imagePath);
                                     SELECT SCOPE_IDENTITY();";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@nationalNumber", personDTO.nationalNumber);
                        command.Parameters.AddWithValue("@firstName", personDTO.firstName);
                        command.Parameters.AddWithValue("@secondName", personDTO.secondName);
                        command.Parameters.AddWithValue("@lastName", personDTO.lastName);
                        command.Parameters.AddWithValue("@dateOfBirth", personDTO.dateOfBirth);
                        command.Parameters.AddWithValue("@gendor", personDTO.gendor);
                        command.Parameters.AddWithValue("@address", personDTO.address);
                        command.Parameters.AddWithValue("@phone", personDTO.phone);
                        command.Parameters.AddWithValue("@nationalityCountryID", personDTO.nationalityCountryID);

                        if (string.IsNullOrEmpty(personDTO.thirdName))
                            command.Parameters.AddWithValue("@thirdName", System.DBNull.Value);
                        else
                            command.Parameters.AddWithValue("@thirdName", personDTO.thirdName);

                        if (string.IsNullOrEmpty(personDTO.email))
                            command.Parameters.AddWithValue("@email", DBNull.Value);
                        else
                            command.Parameters.AddWithValue("@email", personDTO.email);

                        if (string.IsNullOrEmpty(personDTO.imagePath))
                            command.Parameters.AddWithValue("@imagePath", DBNull.Value);
                        else
                            command.Parameters.AddWithValue("@imagePath", personDTO.imagePath);

                        connection.Open();

                        object result = command.ExecuteScalar();

                        if (result != null && int.TryParse(result.ToString(), out int id))
                        {
                            iD = id;
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return iD;
        }

        public static bool UpdatePerson(clsPersonDTO personDTO)
        {
            int affectedRows = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"Update People 
                                 SET NationalNo = @nationalNumber,
                                     FirstName = @firstName,
                                     SecondName = @secondName,
                                     ThirdName = @thirdName,
                                     LastName = @lastName,
                                     DateOfBirth = @dateOfBirth,
                                     Gendor = @gendor,
                                     Address = @address,
                                     Phone = @phone,
                                     Email = @email,
                                     NationalityCountryID = @nationalityCountryID,
                                     ImagePath = @imagePath
                                     WHERE PersonID = @PersonID;";


                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PersonID", personDTO.ID);
                        command.Parameters.AddWithValue("@nationalNumber", personDTO.nationalNumber);
                        command.Parameters.AddWithValue("@firstName", personDTO.firstName);
                        command.Parameters.AddWithValue("@secondName", personDTO.secondName);
                        command.Parameters.AddWithValue("@lastName", personDTO.lastName);
                        command.Parameters.AddWithValue("@dateOfBirth", personDTO.dateOfBirth);
                        command.Parameters.AddWithValue("@gendor", personDTO.gendor);
                        command.Parameters.AddWithValue("@address", personDTO.address);
                        command.Parameters.AddWithValue("@phone", personDTO.phone);
                        command.Parameters.AddWithValue("@nationalityCountryID", personDTO.nationalityCountryID);

                        if (string.IsNullOrEmpty(personDTO.thirdName))
                            command.Parameters.AddWithValue("@thirdName", System.DBNull.Value);
                        else
                            command.Parameters.AddWithValue("@thirdName", personDTO.thirdName);

                        if (string.IsNullOrEmpty(personDTO.email))
                            command.Parameters.AddWithValue("@email", DBNull.Value);
                        else
                            command.Parameters.AddWithValue("@email", personDTO.email);

                        if (string.IsNullOrEmpty(personDTO.imagePath))
                            command.Parameters.AddWithValue("@imagePath", DBNull.Value);
                        else
                            command.Parameters.AddWithValue("@imagePath", personDTO.imagePath);

                        connection.Open();

                        affectedRows = command.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                throw;
            }

            return (affectedRows != 0);
        }

        public static bool DeletePerson(int iD)
        {
            int affectedRows = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "DELETE FROM People WHERE PersonID = @ID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID", iD);

                        connection.Open();

                        affectedRows = command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) return false;
            }

            return (affectedRows != 0);
        }

        public static DataTable GetAllPeople()
        {
            DataTable dtPeople = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query =
                                 @"SELECT People.PersonID, People.NationalNo,
                                 People.FirstName, People.SecondName, People.ThirdName, People.LastName,
			                     People.DateOfBirth, People.Gendor,  
			           	         CASE
                                     WHEN People.Gendor = 0 THEN 'Male'
                                 
                                     ELSE 'Female'
                                 
                                 END as GendorCaption ,
			                     People.Address, People.Phone, People.Email, 
                                 People.NationalityCountryID, Countries.CountryName, People.ImagePath
                                 FROM            People INNER JOIN
                                             Countries ON People.NationalityCountryID = Countries.CountryID
                                 ORDER BY People.FirstName ";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dtPeople = new DataTable();
                                dtPeople.Load(reader);
                            }
                        }

                    }
                }
            }
            catch
            {
                throw;
            }

            return dtPeople;
        }

        public static bool IsPersonExist(int iD)
        {
            object result = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT * FROM People WHERE PersonID = @PersonID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PersonID", iD);

                        connection.Open();

                        result = command.ExecuteScalar();
                    }
                }
            }
            catch
            {
                throw;
            }

            return !(result == null);
        }

        public static bool IsPersonExist(string nationalNo)
        {
            object result = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT * FROM People WHERE NationalNo = @nationalNo";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@nationalNo", nationalNo);

                        connection.Open();

                        result = command.ExecuteScalar();
                    }
                }
            }
            catch
            {
                throw;
            }

            return !(result == null);
        }
    }
}
