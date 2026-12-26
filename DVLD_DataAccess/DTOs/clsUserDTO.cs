namespace DVLD_DataAccess.DTOs
{
    public class clsUserDTO
    {
        public int Id { set; get; }

        public int PersonID { set; get; }

        public string UserName { set; get; }

        public string HashedPassword { set; get; }

        public bool IsActive { set; get; }

        public bool IsInitiatedPass { set; get; }
    }
}
