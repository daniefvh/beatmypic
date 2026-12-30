namespace BeatMyPic.Members
{
    public partial class WallEntry
    {
        public virtual int ChallangeTypeID { get; set; }
        public virtual int VotesToWin { get; set; }
        public virtual long ID { get; protected set; }
        public virtual int SystemUserID { get; set; }
        public virtual long? PictureId { get; set; }
        public virtual System.DateTime DateToComplete { get; set; }
        public virtual System.DateTime ChallengeCompletedDate { get; set; }
        public virtual bool ChallengeCompleted { get; set; }
        public virtual int? ChallengeWinnerID { get; set; }
        public virtual long? LeadPictureId { get; set; }
        public virtual string ChallengeNote { get; set; }
        public virtual string PostedPictureURL { get; set; }
        public virtual string PostedThumbPictureURL { get; set; }
        public virtual int? TotalVotes { get; set; }
        public virtual long CategoryId { get; set; }
        public virtual bool Posted { get; set; }
        public virtual int ChallengeCount { get; set; }
        public virtual int CommentCount { get; set; }
        public virtual int TotalVotesOnEntry { get; set; }
        public virtual string Comment { get; set; }
        public virtual System.DateTime DateTimeOnWall { get; set; }
        public virtual bool Reported { get; set; }
        public virtual bool ApprovedByAdmin { get; set; }
        public virtual int ReportedBySystemUserID { get; set; }
        public virtual int ApprovedBySystemUserID { get; set; }
        public virtual System.DateTime DateReported { get; set; }
        public virtual System.DateTime DateApproved { get; set; }
        public virtual long ClubID { get; set; }
        public virtual string SecretWord { get; set; }
    }
}
