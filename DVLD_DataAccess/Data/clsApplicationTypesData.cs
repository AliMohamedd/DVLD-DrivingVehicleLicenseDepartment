using DVLD_DataAccess.DTOs;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess.Data
{
    public class clsApplicationTypeData
    {
        public static clsApplicationTypeDTO Find(int applicationTypeId)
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

        public static bool Update(clsApplicationTypeDTO applicationTypeDTO)
        {
            int affectedRows = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"Update ApplicationTypes SET 
                             ApplicationTypeTitle = @title,
                             ApplicationFees = @fees,
                             WHERE ApplicationTypeID = @ID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID", applicationTypeDTO.ID);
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

            return (affectedRows != 0);
        }

        public static DataTable GetAllApplicationTypes()
        {
            DataTable ApplicationTypesTable = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT * FROM ApplicationTypes;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                ApplicationTypesTable = new DataTable();
                                ApplicationTypesTable.Load(reader);
                            }
                        }

                    }
                }
            }
            catch
            {
                throw;
            }

            return ApplicationTypesTable;
        }
    }
}

