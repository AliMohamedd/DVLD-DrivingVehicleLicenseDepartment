using DVLD_DataAccess.DTOs;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess.Data
{
    public class clsUserData
    {
        public static clsUserDTO GetUserInfoByUserID(int iD)
        {
            clsUserDTO userDTO = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT * FROM Users WHERE UserID = @userID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userID", iD);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                userDTO = new clsUserDTO();

                                userDTO.UserID = iD;
                                userDTO.PersonID = (int)reader["PersonID"];
                                userDTO.UserName = reader["UserName"].ToString();
                                userDTO.IsActive = (bool)reader["IsActive"];
                                if (reader["Password"] != DBNull.Value)
                                    userDTO.Password = reader["Password"].ToString();
                                else
                                    userDTO.Password = "";
                            }
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return userDTO;
        }

        public static clsUserDTO GetUserInfoByPersonID(int iD)
        {
            clsUserDTO userDTO = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT * FROM Users WHERE PersonID = @personId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@personId", iD);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                userDTO = new clsUserDTO();

                                userDTO.UserName = reader["UserName"].ToString();
                                userDTO.UserID = (int)reader["UserID"];
                                userDTO.PersonID = iD;
                                userDTO.IsActive = (bool)reader["IsActive"];

                                if (reader["Password"] != DBNull.Value)
                                    userDTO.Password = reader["Password"].ToString();
                                else
                                    userDTO.Password = "";
                            }
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return userDTO;
        }

        public static clsUserDTO GetUserInfoByUsernameAndPassword(string userName, string password)
        {
            clsUserDTO userDTO = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"SELECT * FROM Users 
                                     WHERE UserName = @userName AND Password = @password;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userName", userName);
                        command.Parameters.AddWithValue("@password", password);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                userDTO = new clsUserDTO();

                                userDTO.UserName = userName;
                                userDTO.UserID = (int)reader["UserID"];
                                userDTO.PersonID = (int)reader["PersonID"];
                                userDTO.IsActive = (bool)reader["IsActive"];
                                userDTO.Password = password;
                            }
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return userDTO;
        }
        
        public static int AddNewUser(clsUserDTO userDTO)
        {
            int iD = -1;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"INSERT INTO Users (PersonID, UserName, Password, IsActive)
                                     VALUES (@personID, @userName, @password, @isActive);
                                     SELECT SCOPE_IDENTITY();";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@personID", userDTO.PersonID);
                        command.Parameters.AddWithValue("@userName", userDTO.UserName);
                        command.Parameters.AddWithValue("@password", userDTO.Password);
                        command.Parameters.AddWithValue("@isActive", userDTO.IsActive);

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

        public static bool UpdateUser(clsUserDTO userDTO)
        {
            int affectedRows = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"Update Users SET UserName = @userName, 
                                              Password = @password,
                                              IsActive = @isActive,
                                              WHERE UserID = @userId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", userDTO.UserID);
                        command.Parameters.AddWithValue("@userName", userDTO.UserName);
                        command.Parameters.AddWithValue("@password", userDTO.Password);
                        command.Parameters.AddWithValue("@isActive", userDTO.IsActive);
                        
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

        public static DataTable GetAllUsers()
        {
            DataTable dtUsersTable = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query =
                                 @"SELECT Users.UserID, Users.PersonID,
                                   CONCAT_WS(' ',People.FirstName, People.SecondName,
                                   People.ThirdName, People.LastName) AS FullName,
                                   Users.UserName, Users.IsActive
                                   FROM            People INNER JOIN
                                   Users ON People.PersonID = Users.PersonID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dtUsersTable = new DataTable();
                                dtUsersTable.Load(reader);
                            }
                        }

                    }
                }
            }
            catch
            {
                throw;
            }

            return dtUsersTable;
        }

        public static bool DeleteUser(int userId)
        {
            int affectedRows = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "DELETE FROM Users WHERE UserID = @userID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userID", userId);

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

        public static bool IsUserExist(int userId)
        {
            object result = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT * FROM Users WHERE UserID = @userId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", userId);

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

        public static bool IsUserExist(string userName)
        {
            object result = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT * FROM Users WHERE UserName = @userName";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userName", userName);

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

        public static bool IsUserExistForPersonID(int personId)
        {
            object result = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT * FROM Users WHERE PersonID = @personId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@personId", personId);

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

        public static bool ChangePassword(int userId, string oldPassword, string newPassword)
        {
            int rowsAffected = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"Update  Users SET Password = @newPassword
                                     WHERE UserID = @userID AND Password = @oldPassword";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userID", userId);
                        command.Parameters.AddWithValue("@oldPassword", oldPassword);
                        command.Parameters.AddWithValue("@newPassword", newPassword);

                        connection.Open();

                        rowsAffected = command.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                throw;
            }

            return (rowsAffected != 0);
        }
    }
}
