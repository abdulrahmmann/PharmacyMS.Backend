namespace PharmacyMS.Domain.Common.Bases
{
    public abstract class BaseEntity : IEntity
    {
        public int Id { get; set; }

        protected BaseEntity() { }
        protected BaseEntity(int id)
        {
            Id = id;
        }
    }
}