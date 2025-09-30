using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection;

namespace BookLibrary.Domain.Entities;
[Table("UserInfo")]
public class User:BaseEntity
{

    public string? Name { get; set; }

    public string Email { get; set; }

    public string Password { get; set; }

    public string UserName { get; set; } = string.Empty;

    


}
