using CodeLab.Wolverine.Api.Data;
using CodeLab.Wolverine.Api.Entities;

namespace CodeLab.Wolverine.Api.Features.Register;

public class RegisterUserHandler(AppDbContext dbContext)
{
    public async Task<UserRegistered> Handle(RegisterUser command)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = command.Email,
            FirstName = command.FirstName,
            LastName = command.LastName,
            CreatedAt = DateTime.UtcNow
        };

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        //this will be a cascading message, it will redirect to the appropriate handler(s)
        return new UserRegistered(user.Id);
    }
}