using DVLD_DataAccess.Data;
using DVLD_DataAccess.DTOs;
using System.Data;

namespace DVLD_Business
{
    public class clsTestType
    {
        public int ID { private set; get; }
        public string Title { set; get; }
        public string Description { set; get; }
        public decimal Fees { set; get; }

        private clsTestType(clsTestTypeDTO testTypeDTO)
        {
            this.ID = testTypeDTO.ID;
            this.Title = testTypeDTO.Title;
            this.Description = testTypeDTO.Description;
            this.Fees = testTypeDTO.Fees;
        }

        public static clsTestType Find(int testTypeId)
        {
            clsTestTypeDTO testTypeDTO = clsTestTypeData.GetTestTypeInfo(testTypeId);

            return (testTypeDTO == null) ? null : new clsTestType(testTypeDTO);
        }

        private clsTestTypeDTO _ToDTO()
        {
            clsTestTypeDTO testTypeDTO = new clsTestTypeDTO();

            testTypeDTO.ID = this.ID;
            testTypeDTO.Title = this.Title;
            testTypeDTO.Description = this.Description;
            testTypeDTO.Fees = this.Fees;

            return testTypeDTO;
        }

        private bool _UpdateTestType()
        {
            clsTestTypeDTO testTypeDTO = _ToDTO();

            return (clsTestTypeData.UpdateTestType(testTypeDTO));
        }

        public bool Save()
        {
            return _UpdateTestType();
        }

        public static DataTable GetAllTestTypes()
        {
            return clsTestTypeData.GetAllTestTypes();
        }
    }
}
