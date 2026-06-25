namespace CoreWebAPI.Extensions
{
    public interface IJwtService
    {
        string GenareteToken(int UserId,string UserName);
    }
}
