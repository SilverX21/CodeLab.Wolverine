var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.CodeLab_Wolverine_Api>("codelab-wolverine-api");

builder.Build().Run();
