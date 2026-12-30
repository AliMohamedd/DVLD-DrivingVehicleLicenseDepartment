using DVLD_DataAccess.DTOs;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess.Data
{
    public class clsLocalDrivingLicenseApplicationData
    {
        public static clsLocalDrivingLicenseApplicationDTO
            GetLocalDrivingLicenseApplicationInfoById(int localDrivingLicenseApplicationId)
        {
            clsLocalDrivingLicenseApplicationDTO localDrivingLicenseApplicationDTO = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"SELECT * FROM LocalDrivingLicenseApplications
                                     WHERE LocalDrivingLicenseApplicationID 
                                     = @localDrivingLicenseApplicationId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@localDrivingLicenseApplicationId",
                            localDrivingLicenseApplicationId);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                localDrivingLicenseApplicationDTO = 
                                    new clsLocalDrivingLicenseApplicationDTO();

                                localDrivingLicenseApplicationDTO.Id =
                                    localDrivingLicenseApplicationId;
                                localDrivingLicenseApplicationDTO.ApplicationId =
                                    (int)reader["ApplicationID"];
                                localDrivingLicenseApplicationDTO.LicenseClassId =
                                    (int)reader["LicenseClassID"];
                            }
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return localDrivingLicenseApplicationDTO;
        }

        public static clsLocalDrivingLicenseApplicationDTO
            GetLocalDrivingLicenseApplicationInfoByApplicationId(int applicationId)
        {
            clsLocalDrivingLicenseApplicationDTO localDrivingLicenseApplicationDTO = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"SELECT * FROM LocalDrivingLicenseApplications
                                     WHERE ApplicationID = @applicationId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@applicationId",
                            applicationId);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                localDrivingLicenseApplicationDTO =
                                    new clsLocalDrivingLicenseApplicationDTO();

                                localDrivingLicenseApplicationDTO.ApplicationId =
                                    applicationId;
                                localDrivingLicenseApplicationDTO.Id =
                                    (int)reader["LocalDrivingLicenseApplicationID"];
                                localDrivingLicenseApplicationDTO.LicenseClassId =
                                    (int)reader["LicenseClassID"];
                            }
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return localDrivingLicenseApplicationDTO;
        }

        public static int AddNewLocalDrivingLicenseApplication(
            clsLocalDrivingLicenseApplicationDTO localDrivingLicenseApplicationDTO)
        {
            int iD = -1;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"INSERT INTO Applications (ApplicationID, LicenseClassID)
                                     VALUES (@applicationId, @licenseClassId);
                                     SELECT SCOPE_IDENTITY();";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@applicationId",
                            localDrivingLicenseApplicationDTO.ApplicationId);
                        command.Parameters.AddWithValue("@licenseClassId",
                            localDrivingLicenseApplicationDTO.LicenseClassId);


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

        public static bool UpdateLocalDrivingLicenseApplication(
            clsLocalDrivingLicenseApplicationDTO localDrivingLicenseApplicationDTO)
        {
            int affectedRows = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"Update Applications SET
                                     ApplicationID = @applicationId,
                                     LicenseClassID = @licenseClassId,
                                     WHERE LocalDrivingLicenseApplicationID
                                     = @localDrivingLicenseApplicationId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@localDrivingLicenseApplicationId",
                            localDrivingLicenseApplicationDTO.Id);
                        command.Parameters.AddWithValue("@applicationId",
                            localDrivingLicenseApplicationDTO.ApplicationId);
                        command.Parameters.AddWithValue("@licenseClassId",
                            localDrivingLicenseApplicationDTO.LicenseClassId);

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

        public static bool DeleteLocalDrivingLicenseApplication(
            int localDrivingLicenseApplicationId)
        {
            int affectedRows = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"DELETE LocalDrivingLicenseApplications
                                     WHERE LocalDrivingLicenseApplicationID
                                     = @localDrivingLicenseApplicationId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@localDrivingLicenseApplicationId",
                            localDrivingLicenseApplicationId);

                        connection.Open();

                        affectedRows = command.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) return false;
            }

            return (affectedRows > 0);
        }

        public static bool DoesPassTestType(int localDrivingLicenseApplicationId, int testTypeId)
        {
            bool testResult = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"SELECT TOP 1 TestResult
                                     FROM LocalDrivingLicenseApplications LS
                                     INNER JOIN TestAppointments TA 
                                     ON LS.LocalDrivingLicenseApplicationID
                                     = TA.LocalDrivingLicenseApplicationID
                                     INNER JOIN Tests T
                                     ON TA.TestAppointmentID = T.TestAppointmentID
                                     WHERE LS.LocalDrivingLicenseApplicationID
                                     = @localDrivingLicenseApplicationId
                                     AND TA.TestTypeID = @testTypeId
                                     ORDER BY TA.TestAppointmentID DESC;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@localDrivingLicenseApplicationId",
                            localDrivingLicenseApplicationId);
                        command.Parameters.AddWithValue("@testTypeId", testTypeId);

                        connection.Open();

                        object objResult = command.ExecuteScalar();

                        if (objResult != null && bool.TryParse(objResult.ToString(), out bool returnedResult))
                        {
                            testResult = returnedResult;
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return testResult;
        }

        public static bool DoesAttendTestType(int localDrivingLicenseApplicationId, int testTypeId)
        {
            bool isFound = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"SELECT TOP 1 FOUND = 1
                                     FROM LocalDrivingLicenseApplications LS
                                     INNER JOIN TestAppointments TA 
                                     ON LS.LocalDrivingLicenseApplicationID
                                     = TA.LocalDrivingLicenseApplicationID
                                     INNER JOIN Tests T
                                     ON TA.TestAppointmentID = T.TestAppointmentID
                                     WHERE LS.LocalDrivingLicenseApplicationID
                                     = @localDrivingLicenseApplicationId
                                     AND TA.TestTypeID = @testTypeId
                                     ORDER BY TA.TestAppointmentID DESC;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@localDrivingLicenseApplicationId",
                            localDrivingLicenseApplicationId);
                        command.Parameters.AddWithValue("@testTypeId", testTypeId);

                        connection.Open();

                        object objResult = command.ExecuteScalar();

                        if (objResult != null)
                        {
                            isFound = true;
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return isFound;
        }

        public static byte TotalTrialsPerTest(int localDrivingLicenseApplicationID, int testTypeId)
        {
            byte totalTrialsPerTest = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"SELECT TotalTrialsPerTest = COUNT(TestID)
                                     FROM LocalDrivingLicenseApplications LS
                                     INNER JOIN TestAppointments TA 
                                     ON LS.LocalDrivingLicenseApplicationID
                                     = TA.LocalDrivingLicenseApplicationID
                                     INNER JOIN Tests T
                                     ON TA.TestAppointmentID = T.TestAppointmentID
                                     WHERE LS.LocalDrivingLicenseApplicationID
                                     = @localDrivingLicenseApplicationId
                                     AND TA.TestTypeID = @testTypeId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@localDrivingLicenseApplicationId",
                            localDrivingLicenseApplicationID);
                        command.Parameters.AddWithValue("@testTypeId", testTypeId);

                        connection.Open();

                        object objResult = command.ExecuteScalar();

                        if (objResult != null && byte.TryParse(objResult.ToString(), out byte returnedResult))
                        {
                            totalTrialsPerTest = returnedResult;
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return totalTrialsPerTest;
        }

        public static bool IsThereAnActiveScheduledTest(int localDrivingLicenseApplicationId,
            int testTypeId)
        {
            bool isFound = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"SELECT TOP 1 FOUND = 1
                                     FROM LocalDrivingLicenseApplications LS
                                     INNER JOIN TestAppointments TA 
                                     ON LS.LocalDrivingLicenseApplicationID
                                     = TA.LocalDrivingLicenseApplicationID
                                     WHERE LS.LocalDrivingLicenseApplicationID
                                     = @localDrivingLicenseApplicationId
                                     AND TA.TestTypeID = @testTypeId
                                     ORDER BY TA.TestAppointmentID DESC;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@localDrivingLicenseApplicationId",
                            localDrivingLicenseApplicationId);
                        command.Parameters.AddWithValue("@testTypeId", testTypeId);

                        connection.Open();

                        object objResult = command.ExecuteScalar();

                        if (objResult != null)
                        {
                            isFound = true;
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return isFound;
        }

        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            DataTable dtAllLocalDrivingLicenseApplications = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"SELECT * FROM ALocalDrivingLicenseApplications_View
                                     ORDER BY ApplicationDate DESC;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dtAllLocalDrivingLicenseApplications = new DataTable();
                                dtAllLocalDrivingLicenseApplications.Load(reader);
                            }
                        }

                    }
                }
            }
            catch
            {
                throw;
            }

            return dtAllLocalDrivingLicenseApplications;
        }
    }
}
