class Admin
{
    public string Name { set; get; }
    public string Surname { set; get; }
    public string Login { set; get; }
    public string Password { set; get; }

    public Admin(string name, string surname, string login, string password)
    {
        Name = name;
        Surname = surname;
        Login = login;
        Password = password;
    }

    static public bool loginCheck(string login, string password)
    {
        var storageAdmins = new JsonAdminsStorage();
        Console.WriteLine("polniy put k faylu: " + Path.GetFullPath("../../../../admins.json"));
        List<Admin> admins = storageAdmins.LoadAdmins();
        Console.WriteLine("zaqrujeno adminov: " + admins.Count);
        foreach (Admin admin in admins)
        {
            if (admin.Login == login && admin.Password == password)
            {
                return true;
            }
        }
        return false;
    }
}