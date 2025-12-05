# Wolverine Demo

This project is for us to get to know wolverine package.
This is the link for the documentation: https://wolverinefx.net/

First, let's install the wolverine package: `WolverineFx`

Here we will use something that looks like the Mediatr pattern:

1- first we create a `Features`folder. Features will be inside folders, in this case we will create the folder "Register" for user registration
2- then we create a class, it `RegisterUser`
3- then let's define a hendler for this class, it will be `RegisterUserHandler`
4- finally we will create a controller to call the handler, it will be `RegisterController`
5- create a migration using this command:
`dotnet ef migrations add InitialCreate --project CodeLab.Wolverine.Api --startup-project CodeLab.Wolverine.Api --context AppDbContext --output-dir "Data/Migrations"`