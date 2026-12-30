using DVLD_DataAccess.DTOs;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess.Data
{
    public class clsApplicationData
    {
        public static clsApplicationDTO GetApplicationInfo(int applicationId)
        {
            clsApplicationDTO applicationDTO = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT * FROM Applications WHERE ApplicationID = @applicationId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@applicationId", applicationId);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                applicationDTO = new clsApplicationDTO();

                                applicationDTO.Id = applicationId;
                                applicationDTO.ApplicantPersonId = (int)reader["ApplicantPersonID"];
                                applicationDTO.ApplicationDate = (DateTime)reader["ApplicationDate"];
                                applicationDTO.ApplicationTypeId = (int)reader["ApplicationTypeID"];
                                applicationDTO.ApplicationStatus = (byte)reader["ApplicationStatus"];
                                applicationDTO.LastStatusDate = (DateTime)reader["LastStatusDate"];
                                applicationDTO.PaidFees = (decimal)reader["PaidFees"];
                                applicationDTO.CreatedByUserId = (int)reader["CreatedByUserID"];
                            }
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return applicationDTO;
        }

        public static int AddNewApplication(clsApplicationDTO applicationDTO)
        {
            int iD = -1;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"INSERT INTO Applications (ApplicantPersonID, ApplicationDate,
                                     ApplicationTypeID, ApplicationStatus, LastStatusDate,
                                     PaidFees, CreatedByUserID)
                                     VALUES (@applicantPersonId, @applicationDate,
                                     @applicationTypeId, @applicationStatus, @lastStatusDate,
                                     @paidFees, @createdByUserId);
                                     SELECT SCOPE_IDENTITY();";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@applicantPersonId", applicationDTO.ApplicantPersonId);
                        command.Parameters.AddWithValue("@applicationDate", applicationDTO.ApplicationDate);
                        command.Parameters.AddWithValue("@applicationTypeId", applicationDTO.ApplicationTypeId);
                        command.Parameters.AddWithValue("@applicationStatus", applicationDTO.ApplicationStatus);
                        command.Parameters.AddWithValue("@lastStatusDate", applicationDTO.LastStatusDate);
                        command.Parameters.AddWithValue("@paidFees", applicationDTO.PaidFees);
                        command.Parameters.AddWithValue("@createdByUserId", applicationDTO.CreatedByUserId);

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

        public static bool UpdateApplication(clsApplicationDTO applicationDTO)
        {
            int affectedRows = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"Update Applications SET
                                     ApplicantPersonID = @applicantPersonId,
                                     ApplicationDate = @applicationDate,
                                     ApplicationTypeID = @applicationTypeId,
                                     ApplicationStatus = @applicationStatus,
                                     LastStatusDate = @lastStatusDate,
                                     PaidFees = @paidFees,
                                     CreatedByUserID = @createdByUserId,
                                     WHERE ApplicationID = @applicationId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@applicationId", applicationDTO.Id);
                        command.Parameters.AddWithValue("@applicantPersonId", applicationDTO.ApplicantPersonId);
                        command.Parameters.AddWithValue("@applicationDate", applicationDTO.ApplicationDate);
                        command.Parameters.AddWithValue("@applicationTypeId", applicationDTO.ApplicationTypeId);
                        command.Parameters.AddWithValue("@applicationStatus", applicationDTO.ApplicationStatus);
                        command.Parameters.AddWithValue("@lastStatusDate", applicationDTO.LastStatusDate);
                        command.Parameters.AddWithValue("@paidFees", applicationDTO.PaidFees);
                        command.Parameters.AddWithValue("@createdByUserId", applicationDTO.CreatedByUserId);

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

        public static bool DeleteApplication(int applicationId)
        {
            int affectedRows = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "DELETE Applications WHERE ApplicationID = @applicationId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@applicationId", applicationId);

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

        public static bool IsApplicationExist(int applicationId)
        {
            object result = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"SELECT FOUND = 1 FROM Applications 
                                     WHERE ApplicationID = @applicationId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@applicationId", applicationId);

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

        public static bool DoesPersonHaveActiveApplication(int personId, int applicationTypeId)
        {
            //incase the ActiveApplication ID !=-1 return true.
            return (GetActiveApplicationId(personId, applicationTypeId) != -1);
        }

        public static int GetActiveApplicationId(int personId, int applicationTypeId)
        {
            int activeApplicationId = -1;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"SELECT ActiveApplicationID = ApplicationID FROM Applications
                                     WHERE ApplicantPersonID = @applicantPersonId AND
                                     ApplicationTypeID = @applicationTypeId AND
                                     ApplicationStatus = 1";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@applicantPersonId", personId);
                        command.Parameters.AddWithValue("@applicationTypeId", applicationTypeId);
                        connection.Open();

                        object result = command.ExecuteScalar();

                        if (result != null && int.TryParse(result.ToString(), out int appId))
                        {
                            activeApplicationId = appId;
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return activeApplicationId;
        }

        public static int GetActiveApplicationIdForLicenseClass(int personId, int ApplicationTypeID, int LicenseClassID)
        {
            int activeApplicationId = -1;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"SELECT ActiveApplicationID = A.ApplicationID  
                                     FROM Applications A 
                                     INNER JOIN LocalDrivingLicenseApplications LA 
                                     ON A.ApplicationID = LA.ApplicationID
                                     WHERE ApplicantPersonID = @applicantPersonId 
                                     AND ApplicationTypeID = @applicationTypeId
							         AND LocalDrivingLicenseApplications.LicenseClassID = @licenseClassId
                                     AND ApplicationStatus = 1";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@applicantPersonId", personId);
                        command.Parameters.AddWithValue("@applicationTypeId", ApplicationTypeID);
                        command.Parameters.AddWithValue("@licenseClassId", LicenseClassID);
                        connection.Open();

                        object result = command.ExecuteScalar();

                        if (result != null && int.TryParse(result.ToString(), out int appId))
                        {
                            activeApplicationId = appId;
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return activeApplicationId;
        }

        public static bool UpdateStatus(int applicationId, byte newStatus)
        {
            int affectedRows = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"Update Applications SET
                                     ApplicationStatus = @applicationStatus, 
                                     LastStatusDate = @lastStatusDate
                                     WHERE ApplicationID = @applicationId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@applicationId", applicationId);
                        command.Parameters.AddWithValue("@applicationStatus", newStatus);
                        command.Parameters.AddWithValue("@lastStatusDate", DateTime.Now);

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

        public static DataTable GetAllApplications()
        {
            DataTable dtAllApplications = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT * FROM ApplicationTypes ORDER BY DESC;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dtAllApplications = new DataTable();
                                dtAllApplications.Load(reader);
                            }
                        }

                    }
                }
            }
            catch
            {
                throw;
            }

            return dtAllApplications;
        }
    }
}
