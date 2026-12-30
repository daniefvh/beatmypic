namespace BeatMyPic.Members
{
    public partial class SystemUserRole
    {
        public virtual int ID { get; set; }
        public virtual string RoleName { get; set; }
        public virtual string RoleDescription { get; set; }
        public virtual System.DateTime DateUpdated { get; set; }
        public virtual System.DateTime DateCreated { get; set; }
    }
}
