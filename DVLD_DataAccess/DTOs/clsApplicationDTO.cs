using System;

namespace DVLD_DataAccess.DTOs
{
    public class clsApplicationDTO
    {
        public int Id { set; get; }
        public int ApplicantPersonId { set; get; }
        public DateTime ApplicationDate { set; get; }
        public int ApplicationTypeId { set; get; }
        public byte ApplicationStatus { set; get; }
        public DateTime LastStatusDate { set; get; }
        public decimal PaidFees { set; get; }
        public int CreatedByUserId { set; get; }
    }
}
