var builder = DistributedApplication.CreateBuilder(args);

var sql = builder.AddSqlServer("sql")
    .WithLifetime(ContainerLifetime.Persistent);

var db = sql.AddDatabase("employeedb");

builder.AddProject<Projects.EmployeePlayground>("api")
    .WithReference(db)
    .WaitFor(db);

builder.Build().Run();