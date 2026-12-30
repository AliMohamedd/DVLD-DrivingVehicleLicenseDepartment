using DVLD_DataAccess.DTOs;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess.Data
{
    public class clsApplicationTypeData
    {
        public static clsApplicationTypeDTO GetApplicationTypeInfo(int applicationTypeId)
        {
            clsApplicationTypeDTO applicationTypeDTO = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT * FROM ApplicationTypes WHERE ApplicationTypeID = @ID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID", applicationTypeId);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                applicationTypeDTO = new clsApplicationTypeDTO();

                                applicationTypeDTO.ID = applicationTypeId;
                                applicationTypeDTO.Title = reader["ApplicationTypeTitle"].ToString();
                                applicationTypeDTO.Fees = (decimal)reader["ApplicationFees"];
                            }
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return applicationTypeDTO;
        }

        public static bool UpdateApplicationType(clsApplicationTypeDTO applicationTypeDTO)
        {
            int affectedRows = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"Update ApplicationTypes SET 
                                     ApplicationTypeTitle = @title,
                                     ApplicationFees = @fees
                                     WHERE ApplicationTypeID = @applicationTypeId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@applicationTypeId",
                            applicationTypeDTO.ID);
                        command.Parameters.AddWithValue("@title", applicationTypeDTO.Title);
                        command.Parameters.AddWithValue("@fees", applicationTypeDTO.Fees);

                        connection.Open();

                        affectedRows = command.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                throw;
            }

            return (affectedRows > 0);
        }

        public static DataTable GetAllApplicationTypes()
        {
            DataTable dtApplicationTypes = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT * FROM ApplicationTypes ORDER BY ApplicationTypeTitle;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dtApplicationTypes = new DataTable();
                                dtApplicationTypes.Load(reader);
                            }
                        }

                    }
                }
            }
            catch
            {
                throw;
            }

            return dtApplicationTypes;
        }
    }
}

