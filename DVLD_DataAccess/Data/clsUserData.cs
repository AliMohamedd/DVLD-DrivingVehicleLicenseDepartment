using DVLD_DataAccess.DTOs;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_DataAccess.Data
{
    public class clsUserData
    {
        public static clsUserDTO GetUserInfoByUserId(int userId)
        {
            clsUserDTO userDTO = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT * FROM Users WHERE UserID = @userId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", userId);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                userDTO = new clsUserDTO();

                                userDTO.Id = userId;
                                userDTO.PersonID = (int)reader["PersonID"];
                                userDTO.UserName = reader["UserName"].ToString();                    
                                userDTO.HashedPassword = reader["Password"].ToString();
                                userDTO.IsActive = (bool)reader["IsActive"];
                                userDTO.IsInitiatedPass = (bool)reader["IsInitiatedPass"];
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

        public static clsUserDTO GetUserInfoByPersonId(int personId)
        {
            clsUserDTO userDTO = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT * FROM Users WHERE PersonID = @personId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@personId", personId);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                userDTO = new clsUserDTO();

                                userDTO.Id = (int)reader["UserID"];
                                userDTO.PersonID = personId;
                                userDTO.UserName = reader["UserName"].ToString();
                                userDTO.HashedPassword = reader["Password"].ToString();
                                userDTO.IsActive = (bool)reader["IsActive"];
                                userDTO.IsInitiatedPass = (bool)reader["IsInitiatedPass"];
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

        public static clsUserDTO GetUserInfoByUsername(string userName)
        {
            clsUserDTO userDTO = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"SELECT * FROM Users 
                                     WHERE UserName = @userName;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userName", userName);

                        connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                userDTO = new clsUserDTO();

                                userDTO.UserName = userName;
                                userDTO.Id = (int)reader["UserID"];
                                userDTO.PersonID = (int)reader["PersonID"];
                                userDTO.IsActive = (bool)reader["IsActive"];
                                userDTO.HashedPassword = reader["Password"].ToString();
                                userDTO.IsInitiatedPass = (bool)reader["IsInitiatedPass"];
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
                    string query = @"INSERT INTO Users (PersonID, UserName, Password, IsActive,
                                     IsInitiatedPass)
                                     VALUES (@personID, @userName, @password, @isActive,
                                     @isInitiatedPass);
                                     SELECT SCOPE_IDENTITY();";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        if (userDTO.PersonID != -1)
                            command.Parameters.AddWithValue("@personID", userDTO.PersonID);
                        else
                            throw new ArgumentNullException(nameof(userDTO.PersonID));

                        if (!string.IsNullOrEmpty(userDTO.UserName))
                            command.Parameters.AddWithValue("@userName", userDTO.UserName);
                        else
                            throw new ArgumentNullException(nameof(userDTO.UserName));

                        if (!string.IsNullOrEmpty(userDTO.HashedPassword))
                            command.Parameters.AddWithValue("@password", userDTO.HashedPassword);
                        else
                            throw new ArgumentNullException(nameof(userDTO.HashedPassword));
                       
                        command.Parameters.AddWithValue("@isActive", userDTO.IsActive);
                        command.Parameters.AddWithValue("@isInitiatedPass",
                            userDTO.IsInitiatedPass);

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
                    string query = @"Update Users SET
                                     UserName = @userName, 
                                     Password = @password,
                                     IsActive = @isActive,
                                     IsInitiatedPass = @isInitiatedPass
                                     WHERE UserID = @userId;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userId", userDTO.Id);
                        command.Parameters.AddWithValue("@userName", userDTO.UserName);
                        command.Parameters.AddWithValue("@password", userDTO.HashedPassword);
                        command.Parameters.AddWithValue("@isActive", userDTO.IsActive);
                        command.Parameters.AddWithValue("@isInitiatedPass",
                            userDTO.IsInitiatedPass);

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

        public static bool DeleteUser(int userId)
        {
            int affectedRows = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "DELETE Users WHERE UserID = @userID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userID", userId);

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

        public static bool IsUserExist(int userId)
        {
            object result = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT FOUND = 1 FROM Users WHERE UserID = @userId";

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
                    string query = "SELECT FOUND = 1 FROM Users WHERE UserName = @userName";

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

        public static bool IsUserExistForPersonId(int personId)
        {
            object result = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = "SELECT FOUND = 1 FROM Users WHERE PersonID = @personId";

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

        public static bool ChangePassword(int userId, string oldHashedPassword,
            string newHashedPassword)
        {
            int affectedRows = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"Update  Users SET Password = @newPassword,
                                                       IsInitiatedPass = 0
                                     WHERE UserID = @userID AND 
                                     Password = @oldPassword;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userID", userId);
                        command.Parameters.AddWithValue("@oldPassword", oldHashedPassword);
                        command.Parameters.AddWithValue("@newPassword", newHashedPassword);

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

        public static bool DeActivateUser(string userName)
        {
            int affectedRows = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsSettings.connectionString))
                {
                    string query = @"Update Users SET IsActive = 0
                                     WHERE UserName = @userName;";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@userName", userName);
                        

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

        public static DataTable GetAllUsers()
        {
            DataTable dtUsers = null;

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
                                dtUsers = new DataTable();
                                dtUsers.Load(reader);
                            }
                        }

                    }
                }
            }
            catch
            {
                throw;
            }

            return dtUsers;
        }
    }
}
