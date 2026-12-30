namespace BeatMyPic.Members
{
    public partial class WallEntryComment
    {
        public virtual long ID { get; protected set; }
        public virtual bool Reported { get; set; }
        public virtual bool Approved { get; set; }
        public virtual System.DateTime DateReported { get; set; }
        public virtual System.DateTime DateApproved { get; set; }
        public virtual int ApprovedByUserID { get; set; }
        public virtual long WallEntryID { get; set; }
        public virtual string Comment { get; set; }
        public virtual string NickName { get; set; }
        public virtual int SystemUserID { get; set; }
        public virtual long PictureID { get; set; }
        public virtual System.DateTime? CommentDate { get; set; }
    }
}
