
using toreApp.Services;

internal class UserService
{
    private toreAppDatabase database;

    public UserService(toreAppDatabase database)
    {
        this.database = database;
    }

    internal bool SignIn(string? username, string? password)
    {
        throw new NotImplementedException();
    }

    internal void SignUp(string? username, string? password)
    {
        throw new NotImplementedException();
    }
}