namespace BeatMyPic.Members
{
    public partial class ChallengeVotes
    {
        public virtual long ID { get; protected set; }
        public virtual long ChallengeInfoID { get; set; }
        public virtual long WallEntryID { get; set; }
        public virtual int VoterID { get; set; }
        public virtual long PictureID { get; set; }
        public virtual System.DateTime VoteDateTime { get; set; }
    }
}
