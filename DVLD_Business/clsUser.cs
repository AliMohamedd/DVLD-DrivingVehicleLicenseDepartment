using DVLD_Business.Security;
using DVLD_DataAccess.Data;
using DVLD_DataAccess.DTOs;
using System.Data;

namespace DVLD_Business
{
    public class clsUser
    {
        private enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;

        public int Id { private set; get; }
        public int PersonID { set; get; }
        public clsPerson PersonInfo { private set; get; }
        public string UserName { set; get; }
        public string Password { set; get; }
        private string _HashedPassword;
        public bool IsActive { set; get; }
        public bool IsInitiatedPass { set; get; }

        public clsUser()
        {
            this.Id = -1;
            this.PersonID = -1;
            this.UserName = string.Empty;
            this.Password = string.Empty;
            this._HashedPassword = string.Empty;
            this.IsActive = false;
            this.IsInitiatedPass = true;

            this._Mode = enMode.AddNew;
        }

        private clsUser(clsUserDTO userDTO)
        {
            this.Id = userDTO.Id;
            this.PersonID = userDTO.PersonID;
            this.PersonInfo = clsPerson.Find(PersonID);
            this.UserName = userDTO.UserName;
            this._HashedPassword = userDTO.HashedPassword;
            this.IsActive = userDTO.IsActive;
            this.IsInitiatedPass = userDTO.IsInitiatedPass;

            _Mode = enMode.Update;
        }

        public static clsUser FindByUserId(int userId)
        {
            clsUserDTO userDTO = clsUserData.GetUserInfoByUserId(userId);

            return (userDTO == null) ? null : new clsUser(userDTO);
        }

        public static clsUser FindByPersonId(int personId)
        {
            clsUserDTO userDTO = clsUserData.GetUserInfoByPersonId(personId);

            return (userDTO == null) ? null : new clsUser(userDTO);
        }

        public static clsUser FindByUsernameAndPassword(string userName, string password)
        {
            clsUserDTO userDTO = clsUserData.GetUserInfoByUsername(userName);

            return (userDTO == null ||
                    !clsPasswordEncryptionHandler.VerifyPassword(password, userDTO.HashedPassword))
                    ? null : new clsUser(userDTO);
        }

        private clsUserDTO _ToDTO()
        {
            clsUserDTO userDTO = new clsUserDTO();

            clsPasswordEncryptionHandler.HashPassword(Password, ref this._HashedPassword);

            userDTO.Id = this.Id;
            userDTO.PersonID = this.PersonID;
            userDTO.UserName = this.UserName;
            userDTO.HashedPassword = this._HashedPassword;
            userDTO.IsActive = this.IsActive;
            userDTO.IsInitiatedPass = this.IsInitiatedPass;

            return userDTO;
        }

        private bool _AddNewUser()
        {
            clsUserDTO userDTO = _ToDTO();

            this.Id = clsUserData.AddNewUser(userDTO);

            return (this.Id != -1);
        }

        private bool _UpdateUser()
        {
            clsUserDTO userDTO = _ToDTO();

            return (clsUserData.UpdateUser(userDTO));
        }

        public bool Save()
        {
            switch (this._Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {
                        this._Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    if (_UpdateUser())
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
            }
            return false;
        }

        public static bool Delete(int userId)
        {
            return clsUserData.DeleteUser(userId);
        }

        public bool Delete()
        {
            return clsUserData.DeleteUser(this.Id);
        }

        public bool ChangePassword(string oldPassword, string newPassword)
        {
            if (!clsPasswordEncryptionHandler.VerifyPassword(oldPassword, this._HashedPassword))
                return false;

            string newHashedPassword = string.Empty;
            if (!clsPasswordEncryptionHandler.HashPassword(newPassword, ref newHashedPassword))
                return false;

            if(clsUserData.ChangePassword(this.Id, this._HashedPassword, newHashedPassword))
            {
                this._HashedPassword = newHashedPassword;
                return true;
            }
            else
                return false;
        }

        public static bool IsUserExist(int userId)
        {
            return clsUserData.IsUserExist(userId);
        }
        
        public static bool IsUserExist(string userName)
        {
            return clsUserData.IsUserExist(userName);
        }

        public static bool IsUserExistForPersonID(int personId)
        {
            return clsUserData.IsUserExistForPersonId(personId);
        }

        public static bool DeActivateUser(string userName)
        {
            return clsUserData.DeActivateUser(userName);
        }

        public static DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }
    }
}
