namespace JwtWithIdentity.Models.DTOS;

public class TodoItemAddDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime Expiredate { get; set; }
    public bool IsCompleted { get; set; } = false;
    public string UserId { get; set; }
}
