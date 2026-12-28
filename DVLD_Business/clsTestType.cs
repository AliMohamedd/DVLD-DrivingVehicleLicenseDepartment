using DVLD_DataAccess.Data;
using DVLD_DataAccess.DTOs;
using System.Data;

namespace DVLD_Business
{
    public class clsTestType
    {
        public int ID { private set; get; }
        private string Title { set; get; }
        private string Description { set; get; }
        private decimal Fees { set; get; }

        private clsTestType(clsTestTypeDTO testTypeDTO)
        {
            this.ID = testTypeDTO.ID;
            this.Title = testTypeDTO.Title;
            this.Description = testTypeDTO.Description;
            this.Fees = testTypeDTO.Fees;

            _TitleChanged = false;
            _DescriptionChanged = false;
            _FeesChanged = false;
        }

        public static clsTestType Find(int ID)
        {
            clsTestTypeDTO testTypeDTO = clsTestTypeData.Find(ID);

            return (testTypeDTO == null) ? null : new clsTestType(testTypeDTO);
        }

        private clsTestTypeDTO _ToDTO()
        {
            clsTestTypeDTO testTypeDTO = new clsTestTypeDTO();

            testTypeDTO.ID = this.ID;
            testTypeDTO.Title = this.Title;
            testTypeDTO.Description = this.Description;
            testTypeDTO.Fees = this.Fees;
            testTypeDTO.TitleChanged = this._TitleChanged;
            testTypeDTO.DescriptionChanged = this._DescriptionChanged;
            testTypeDTO.FeesChanged = this._FeesChanged;

            return testTypeDTO;
        }

        private bool _UpdateTestType()
        {
            clsTestTypeDTO testTypeDTO = _ToDTO();

            return (clsTestTypeData.Update(testTypeDTO));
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
