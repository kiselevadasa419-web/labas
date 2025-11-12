public class UserDatabase
{
    private List<User> _users;

    public UserDatabase()
    {
        _users = new List<User>
        {
            new User(1, "Дин Винчестер", "dean@hunter.com"),
            new User(2, "Сэм Винчестер", "sam@hunter.com")
        };
    }

    public User GetUserById(int id)
    {
        Console.WriteLine($"Поиск пользователя {id} в базе пользователей...");
        return _users.FirstOrDefault(u => u.Id == id);
    }

    public List<User> GetAllUsers()
    {
        Console.WriteLine("Получение всех пользователей из базы пользователей...");
        return _users;
    }

    public void AddUser(User user)
    {
        Console.WriteLine($"Добавление пользователя {user.Name} в базу пользователей...");
        _users.Add(user);
    }
}