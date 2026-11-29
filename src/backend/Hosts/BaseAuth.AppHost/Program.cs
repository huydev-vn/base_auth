using BaseAuth.AppHost;

var builder = DistributedApplication.CreateBuilder(args);

// ADR-0019 QD 5: mat khau dich vu dev do tham so Aspire sinh, luu bang user-secrets .NET, khong commit.
var postgresPassword = builder.AddParameter(
    "postgres-password", new GenerateParameterDefault { MinLength = 24, Special = false }, secret: true, persist: true);
var valkeyPassword = builder.AddParameter(
    "valkey-password", new GenerateParameterDefault { MinLength = 24, Special = false }, secret: true, persist: true);

var postgres = builder.AddPostgres(ResourceNames.Postgres, password: postgresPassword)
    .WithImage(ServiceImages.PostgresImage, ServiceImages.PostgresTag)
    .WithDataVolume();
var database = postgres.AddDatabase(ResourceNames.Database);

var valkey = builder.AddValkey(ResourceNames.Valkey, password: valkeyPassword)
    .WithImageTag(ServiceImages.ValkeyTag);

var objectStore = builder.AddContainer(ResourceNames.ObjectStore, ServiceImages.ObjectStoreImage, ServiceImages.ObjectStoreTag)
    .WithArgs("server", "-s3", "-dir=/data")
    .WithHttpEndpoint(targetPort: 9333, name: "master")
    .WithHttpEndpoint(targetPort: 8333, name: "s3")
    .WithHttpHealthCheck("/cluster/status", endpointName: "master")
    .WithVolume("baseauth-kho-doi-tuong-data", "/data");

var mailpit = builder.AddContainer(ResourceNames.Mailpit, ServiceImages.MailpitImage, ServiceImages.MailpitTag)
    .WithEndpoint(targetPort: 1025, name: "smtp", scheme: "tcp")
    .WithHttpEndpoint(targetPort: 8025, name: "http")
    .WithHttpHealthCheck("/livez", endpointName: "http");

// ClamAV khong co health check HTTP; Aspire khong cung cap kiem tra TCP/clamd san, nen chua co health check cho clamav (xem docs/chay-dev.md muc 5).
var clamAv = builder.AddContainer(ResourceNames.ClamAv, ServiceImages.ClamAvImage, ServiceImages.ClamAvTag)
    .WithEndpoint(targetPort: 3310, name: "clamd", scheme: "tcp");

// Angular CLI (ng serve) doc bien moi truong PORT ("Environment variable PORT detected") nen khong can truyen --port; da kiem chung chay that.
var frontend = builder.AddJavaScriptApp(
        ResourceNames.Frontend,
        Path.GetFullPath(Path.Combine(builder.AppHostDirectory, "..", "..", "..", "frontend")),
        runScriptName: "start")
    .WithHttpEndpoint(env: "PORT")
    .WithHttpHealthCheck("/");

var api = builder.AddDotnetProject(ResourceNames.Api, HostProjectPath(builder, "BaseAuth.Api"))
    .WithHttpEndpoint(env: "ASPNETCORE_HTTP_PORTS")
    .WithHttpHealthCheck(ResourceNames.ReadyPath)
    .WithReference(database)
    .WithReference(valkey)
    .WithReference(objectStore.GetEndpoint("s3"))
    .WithReference(mailpit.GetEndpoint("smtp"))
    .WithReference(clamAv.GetEndpoint("clamd"))
    .WaitFor(database)
    .WaitFor(valkey)
    .WaitFor(objectStore);

builder.AddDotnetProject(ResourceNames.Bff, HostProjectPath(builder, "BaseAuth.Bff"))
    .WithHttpEndpoint(env: "ASPNETCORE_HTTP_PORTS")
    .WithHttpHealthCheck(ResourceNames.ReadyPath)
    .WithReference(api)
    .WithReference(frontend)
    .WaitFor(api);

builder.Build().Run();

static string HostProjectPath(IDistributedApplicationBuilder builder, string projectName) =>
    Path.GetFullPath(Path.Combine(builder.AppHostDirectory, "..", projectName, $"{projectName}.csproj"));
