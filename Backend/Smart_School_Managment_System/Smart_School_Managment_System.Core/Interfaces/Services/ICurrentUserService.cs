namespace Smart_School_Managment_System.Core.Interfaces.Services
{
    public interface ICurrentUserService
    {
        string UserId { get; }
        string UserName { get; }
        string Role { get; }
    }
}
