using DVLD_DataAccess.Data;
using DVLD_DataAccess.DTOs;
using System;
using System.Data;

namespace DVLD_Business
{
    public class clsApplication
    {
        private enum enMode { AddNew = 0, Update = 1 }
        public enum enApplicationType
        {
            NewDrivingLicense = 1, RenewDrivingLicense = 2, ReplaceLostDrivingLicense = 3,
            ReplaceDamagedDrivingLicense = 4, ReleaseDetainedDrivingLicsense = 5, NewInternationalLicense = 6, RetakeTest = 7
        };
        public enum enApplicationStatus { New = 1, Cancelled = 2, Completed = 3 };

        private enMode _Mode;

        public int Id { private set; get; }
        public int ApplicantPersonId { set; get; }
        public clsPerson ApplicantPersonInfo { private set; get; }
        public DateTime ApplicationDate { set; get; }
        public int ApplicationTypeId { set; get; }
        public clsApplicationType ApplicationTypeInfo { private set; get; }
        public enApplicationStatus ApplicationStatus { set; get; }
        public string StatusText
        {
            get
            {
                switch (ApplicationStatus)
                {
                    case enApplicationStatus.New:
                        return "New";
                    case enApplicationStatus.Cancelled:
                        return "Cancelled";
                    case enApplicationStatus.Completed:
                        return "Completed";
                    default:
                        return "Unknown";
                }
            }
        }
        public DateTime LastStatusDate { set; get; }
        public decimal PaidFees { set; get; }
        public int CreatedByUserId { set; get; }
        public clsUser CreatedByUserInfo { private set; get; }

        public clsApplication()
        {
            this.Id = -1;
            this.ApplicantPersonId = -1;
            this.ApplicationDate = DateTime.Now;
            this.ApplicationTypeId = -1;
            this.ApplicationStatus = enApplicationStatus.New;
            this.LastStatusDate = DateTime.Now;
            this.PaidFees = 0;
            this.CreatedByUserId = -1;

            this._Mode = enMode.AddNew;
        }

        private clsApplication(clsApplicationDTO applicationDTO)
        {
            this.Id = applicationDTO.Id;
            this.ApplicantPersonId = applicationDTO.ApplicantPersonId;
            this.ApplicantPersonInfo = clsPerson.Find(this.ApplicantPersonId);
            this.ApplicationDate = applicationDTO.ApplicationDate;
            this.ApplicationTypeId = applicationDTO.ApplicationTypeId;
            this.ApplicationTypeInfo = clsApplicationType.Find(this.ApplicationTypeId);
            this.ApplicationStatus = (enApplicationStatus)applicationDTO.ApplicationStatus;
            this.LastStatusDate = applicationDTO.LastStatusDate;
            this.PaidFees = applicationDTO.PaidFees;
            this.CreatedByUserId = applicationDTO.CreatedByUserId;
            this.CreatedByUserInfo = clsUser.FindByUserId(this.CreatedByUserId);

            this._Mode = enMode.Update;
        }

        public static clsApplication FindBaseApplication(int applicationId)
        {
            clsApplicationDTO applicationDTO = clsApplicationData.GetApplicationInfo(applicationId);

            return applicationDTO == null ? null : new clsApplication(applicationDTO);
        }

        private clsApplicationDTO _ToDTO()
        {
            clsApplicationDTO applicationDTO = new clsApplicationDTO();

            applicationDTO.Id = this.Id;
            applicationDTO.ApplicantPersonId = this.ApplicantPersonId;
            applicationDTO.ApplicationDate = this.ApplicationDate;
            applicationDTO.ApplicationTypeId = this.ApplicationTypeId;
            applicationDTO.ApplicationStatus = (byte)this.ApplicationStatus;
            applicationDTO.LastStatusDate = this.LastStatusDate;
            applicationDTO.PaidFees = this.PaidFees;
            applicationDTO.CreatedByUserId = this.CreatedByUserId;

            return applicationDTO;
        }

        private bool _AddNewApplication()
        {
            clsApplicationDTO personDTO = _ToDTO();

            this.Id = clsApplicationData.AddNewApplication(personDTO);

            return (this.Id != -1);
        }

        private bool _UpdateApplication()
        {
            clsApplicationDTO personDTO = _ToDTO();

            return (clsApplicationData.UpdateApplication(personDTO));
        }

        public bool Cancel()
        {
            return clsApplicationData.UpdateStatus(this.Id,
                (byte)enApplicationStatus.Cancelled);
        }

        public bool SetComplete()
        {
            return clsApplicationData.UpdateStatus(this.Id,
                (byte)enApplicationStatus.Completed);
        }

        public bool Save()
        {
            switch (this._Mode)
            {
                case enMode.AddNew:
                    if (_AddNewApplication())
                    {
                        this._Mode = enMode.Update;

                        this.ApplicantPersonInfo = clsPerson.Find(this.ApplicantPersonId);
                        this.ApplicationTypeInfo = clsApplicationType.Find(this.ApplicationTypeId);
                        this.CreatedByUserInfo = clsUser.FindByUserId(this.CreatedByUserId);

                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    if (_UpdateApplication())
                    {
                        this.ApplicantPersonInfo = clsPerson.Find(this.ApplicantPersonId);
                        this.ApplicationTypeInfo = clsApplicationType.Find(this.ApplicationTypeId);
                        this.CreatedByUserInfo = clsUser.FindByUserId(this.CreatedByUserId);

                        return true;
                    }
                    else
                    {
                        return false;
                    }
            }
            return false;
        }

        public bool Delete()
        {
            return clsApplicationData.DeleteApplication(this.Id);
        }

        public static bool IsApplicationExist(int applicationId)
        {
            return clsApplicationData.IsApplicationExist(applicationId);
        }

        public static bool DoesPersonHaveActiveApplication(int personId, int applicationTypeId)
        {
            return clsApplicationData.DoesPersonHaveActiveApplication(personId, applicationTypeId);
        }

        public bool DoesPersonHaveActiveApplication(int applicationTypeId)
        {
            return DoesPersonHaveActiveApplication(this.Id, applicationTypeId);
        }

        public static int GetActiveApplicationId(int personId,
            clsApplication.enApplicationType applicationTypeId)
        {
            return clsApplicationData.GetActiveApplicationId(personId, (byte)applicationTypeId);
        }

        public int GetActiveApplicationId(clsApplication.enApplicationType applicationTypeId)
        {
            return GetActiveApplicationId(this.ApplicantPersonId, applicationTypeId);
        }

        public static int GetActiveApplicationIDForLicenseClass(int personId,
            clsApplication.enApplicationType applicationTypeId, int licenseClassId)
        {
            return clsApplicationData.GetActiveApplicationIdForLicenseClass(personId,
                (int)applicationTypeId, licenseClassId);
        }

        public static DataTable GetAllApplications()
        {
            return clsApplicationData.GetAllApplications();
        }
    }
}
