namespace BookLibrary.Domain.Dtos.User;

public class LoginRequst
{
    public Guid Id { get; set; }
    public  string UserName { get; set; }
    public  string Password { get; set; }
}
