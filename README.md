# Enterprise.Application.Shared
Reusable common project library for all internal level projects.

#   COMMON CLASS LIBRARY

XXX.Infrastructure
│
├── Database
│     ├── IDbConnectionFactory.cs
│     ├── SqlConnectionFactory.cs
│     ├── IDapperRepository.cs
│     ├── DapperRepository.cs
│     ├── DapperExtensions.cs
│     └── SqlTransactionHelper.cs
│
├── Email
├── BlobStorage
├── FileShare
├── Logging

ANOTHER EXAMPLE
XYZ.Infrastructure
│
├── Database
│     ├── IDapperRepository
│     ├── DapperRepository
│     ├── SqlConnectionFactory
│     └── TransactionHelper
│
├── Email
│     ├── IEmailService
│     └── SendGridEmailService
│
├── Storage
│     └── FileShareService
│
├── Compression
│     └── ZipService
│
├── Logging
│
├── Configuration
│
├── KeyVault
│
└── Common

#   PROJECT TEMPLATE
Step 1 - Build one perfect template

PROJECT.Function.Template
│
├── Directory.Build.props
├── Directory.Packages.props
├── README.md
│
├── src
│     └── PROJECT.Function.Template
│
├── tests
│
└── docs

# PROJECT TEMPLATE CHANGES
Step 2 - Use Visual Studio Rename (Don't rename folders manually)
Do this:
Copy
PROJECT.Function.Template
↓
XYZ.Function

**Open the solution.
Then in Visual Studio
Right Click Project
↓
Rename

**Rename
ODS.Function.Template
↓
YYY.Function

** Visual Studio updates:
namespaces ✅
project name ✅
references ✅
solution references ✅

Later
Ctrl + Shift + H
Replace in Entire Solution
Template
↓
PROJECT1

# email notification usage

app registration >> https://dev.to/madusanka_bandara/real-time-email-notifications-in-net-using-microsoft-graph-api-3f71

One shared org Azure app registration (not per referring project).
Referring projects only add a project reference and call send.

DI (credentials from env vars — preferred for referring apps):
services.AddGraphEmail();

Required environment variables (set once on the host/server):
GRAPH_TENANT_ID
GRAPH_CLIENT_ID
GRAPH_CLIENT_SECRET
GRAPH_SENDER_USER_ID

Usage:
await emailSender.SendAsync("user@contoso.com", "Subject", "<p>Body</p>");

# file share usage
DI:
services.AddFileShare();

Required environment variables:
FILESHARE_CONNECTION_STRING
FILESHARE_SHARE_NAME

Usage:
await fileShare.UploadAsync("folder/file.txt", bytes);
await fileShare.DownloadBytesAsync("folder/file.txt");
await fileShare.ListAsync("folder");

#   share : file share project usage
Reference

# <ProjectReference Include="..\Enterprise.Application.Shared\Storage\Storage.
# csproj" />

DI

services.AddFileShare();
Env vars

FILESHARE_CONNECTION_STRING
FILESHARE_SHARE_NAME
Usage


await fileShare.UploadAsync("folder/file.txt", bytes);
await fileShare.DownloadBytesAsync("folder/file.txt");
await fileShare.ListAsync("folder");

# compression usage
DI:
services.AddCompression();

Usage:
await compression.ZipDirectoryAsync(@"C:\data\input", @"C:\data\output.zip");
await compression.UnzipAsync(@"C:\data\output.zip", @"C:\data\extracted");

# logging (Serilog) usage
DI:
services.AddSerilogLogging(configuration);
// or for generic host:
builder.Host.UseSharedSerilog();

Optional appsettings.json Serilog section is supported.
Default sinks: Console + rolling file under Logs/log-.txt

#   Zip/unzip directories, files, streams, and bytes.

services.AddCompression();
await compression.ZipDirectoryAsync(sourceDir, zipPath);
await compression.UnzipAsync(zipPath, destDir);
Logging (Serilog)

#   Logging usage
services.AddSerilogLogging(configuration);
// or
builder.Host.UseSharedSerilog();

# Configuration — bind/validate options, required config helpers

services.AddConfiguredOptions<MyOptions>(configuration, "MySection");
var conn = configuration.GetRequiredConnectionString();

#   KeyVault — read secrets at runtime (no secrets in git)

services.AddKeyVaultSecrets(configuration);
var secret = await secrets.GetSecretAsync("FileShare--ConnectionString");
