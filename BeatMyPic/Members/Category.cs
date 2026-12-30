namespace BeatMyPic.Members
{
    public partial class Category
    {

        public virtual long ID { get; protected set; }
        public virtual string Description { get; set; }
        public virtual int CreatedByUserID { get; set; }
        public virtual System.DateTime CreatedDateTime { get; set; }
        public virtual bool Available { get; set; }
    }
}
