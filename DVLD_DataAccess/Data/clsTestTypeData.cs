using DVLD_DataAccess.DTOs;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess.Data
{
    public class clsTestTypeData
    {
        public static clsTestTypeDTO Find(int testTypeId)
        {
            clsTestTypeDTO testTypeDTO = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT * FROM TestTypes WHERE TestTypeID = @ID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID", testTypeId);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                testTypeDTO = new clsTestTypeDTO();

                                testTypeDTO.ID = testTypeId;
                                testTypeDTO.Title = reader["TestTypeTitle"].ToString();
                                testTypeDTO.Description = reader["TestTypeDescription"].ToString();
                                testTypeDTO.Fees = (decimal)reader["TestTypeFees"];
                            }
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return testTypeDTO;
        }

        public static bool UpdateTestType(clsTestTypeDTO testTypeDTO)
        {
            int affectedRows = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"Update TestTypes SET
                                     TestTypeTitle = @title, 
                                     TestTypeDescription = @description, 
                                     TestTypeFees = @fees
                                     WHERE TestTypeID = @ID;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID", testTypeDTO.ID);
                        command.Parameters.AddWithValue("@title", testTypeDTO.Title);
                        command.Parameters.AddWithValue("@description", testTypeDTO.Description);
                        command.Parameters.AddWithValue("@fees", testTypeDTO.Fees);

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

        public static DataTable GetAllTestTypes()
        {
            DataTable dtTestTypesTable = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT * FROM TestTypes;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dtTestTypesTable = new DataTable();
                                dtTestTypesTable.Load(reader);
                            }
                        }

                    }
                }
            }
            catch
            {
                throw;
            }

            return dtTestTypesTable;
        }
    }
}
