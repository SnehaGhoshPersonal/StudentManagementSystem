namespace Student_Management_System.Services.Interface
{
    public interface ITokenService
    {
        string GenerateToken(string username);
        
    }
}
