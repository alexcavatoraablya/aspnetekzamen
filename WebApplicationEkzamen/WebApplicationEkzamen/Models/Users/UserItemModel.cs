namespace WebApplicationEkzamen.Models.Users;

public class UserItemModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string Image { get; set; } = null!;
}