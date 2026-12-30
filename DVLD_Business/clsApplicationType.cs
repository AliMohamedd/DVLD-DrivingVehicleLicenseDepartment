using System.Data;
using DVLD_DataAccess.Data;
using DVLD_DataAccess.DTOs;

namespace DVLD_Business
{
    public class clsApplicationType
    {
        public int ID { private set; get; }
        public string Title { set; get; }
        public decimal Fees { set; get; }

        private clsApplicationType(clsApplicationTypeDTO applicationTypeDTO)
        {
            this.ID = applicationTypeDTO.ID;
            this.Title = applicationTypeDTO.Title;
            this.Fees = applicationTypeDTO.Fees;
        }

        public static clsApplicationType Find(int applicationTypeId)
        {
            clsApplicationTypeDTO applicationTypeDTO = clsApplicationTypeData.GetApplicationTypeInfo(applicationTypeId);

            return (applicationTypeDTO == null) ? null : new clsApplicationType(applicationTypeDTO);
        }

        private clsApplicationTypeDTO _ToDTO()
        {
            clsApplicationTypeDTO applicationTypeDTO = new clsApplicationTypeDTO();

            applicationTypeDTO.ID = this.ID;
            applicationTypeDTO.Title = this.Title;
            applicationTypeDTO.Fees = this.Fees;

            return applicationTypeDTO;
        }

        private bool _UpdateApplicationType()
        {
            clsApplicationTypeDTO applicationTypeDTO = _ToDTO();

            return (clsApplicationTypeData.UpdateApplicationType(applicationTypeDTO));
        }

        public bool Save()
        {
            return _UpdateApplicationType();
        }

        public static DataTable GetAllApplicationTypes()
        {
            return clsApplicationTypeData.GetAllApplicationTypes();
        }
    }
}