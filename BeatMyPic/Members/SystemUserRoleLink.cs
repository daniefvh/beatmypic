namespace BeatMyPic.Members
{
    public partial class SystemUserRoleLink
    {
        public virtual int ID { get; set; }
        public virtual int SystemUserID { get; set; }
        public virtual int SystemUserRoleID { get; set; }
        public virtual System.DateTime DateUpdated { get; set; }
        public virtual System.DateTime DateCreated { get; set; }
    }
}
