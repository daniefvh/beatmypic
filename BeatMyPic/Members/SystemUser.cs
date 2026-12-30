namespace BeatMyPic.Members
{
    public partial class SystemUser
    {
        public virtual int ID { get; set; }
        public virtual string UserIdentifier { get; set; }
        public virtual System.DateTime DateUpdated { get; set; }
        public virtual System.DateTime DateCreated { get; set; }
        public virtual System.DateTime LastLoginDate { get; set; }
        public virtual int? PasswordSeed { get; set; }
        public virtual string ThirdPartyID { get; set; }
        public virtual string FirstName { get; set; }
        public virtual string LastName { get; set; }
        public virtual string LoginId { get; set; }
        public virtual string Password { get; set; }
        public virtual string Email { get; set; }
        public virtual string CountryRK { get; set; }
        public virtual string PostCode { get; set; }
        public virtual string Gender { get; set; }
        public virtual System.DateTime DOB { get; set; }
        public virtual long? PictureID { get; set; }
        public virtual bool? Enabled { get; set; }
        public virtual bool Locked { get; set; }
    }
}
