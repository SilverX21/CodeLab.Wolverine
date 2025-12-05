namespace CodeLab.Wolverine.Api.Features.Register;

public static class UserRegisteredHandler
{
    public static async Task Handle(UserRegistered @event)
    {
        // Simulate some processing time
        await Task.Delay(1000);
    }
}