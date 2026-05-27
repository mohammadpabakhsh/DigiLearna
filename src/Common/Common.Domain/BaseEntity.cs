namespace Common.Domain;

public class BaseEntity
{
    public DateTime CreationDate { get; set; }
    public Guid Id { get; set; }

    public BaseEntity()
    {
        CreationDate = DateTime.Now;
        Id = Guid.NewGuid();
    }
}