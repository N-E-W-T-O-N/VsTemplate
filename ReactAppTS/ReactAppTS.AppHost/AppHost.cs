var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.ReactAppTS_Server>("reactappts-server");

builder.Build().Run();
