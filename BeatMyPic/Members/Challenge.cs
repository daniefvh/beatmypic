namespace BeatMyPic.Members
{
    public partial class Challenge
    {
        public virtual long PictureID { get; set; }
        public virtual long ID { get; protected set; }
        public virtual long WallEntryID { get; set; }
        public virtual int? ChallengerID { get; set; }
        public virtual long? EntryVotes { get; set; }
        public virtual string Comment { get; set; }
        public virtual System.DateTime ChallengedDate { get; set; }
        public virtual System.DateTime ChallengeActiveDate { get; set; }
        public virtual bool ChallengeActive { get; set; }
        public virtual bool Reported { get; set; }
        public virtual System.DateTime ReportedDateTime { get; set; }
        public virtual bool ApprovedByAdmin { get; set; }
        public virtual System.DateTime ApprovedByAdminDateTime { get; set; }
    }
}
