namespace BookLibrary.Domain.Entities;

public class BaseEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public DateTimeOffset CreatedDate { get; set; }= DateTimeOffset.Now;

    public DateTimeOffset UpdatedDate { get; set; }=DateTimeOffset.Now;

    public bool IsDeleted { get; set; } = false;



}
