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

What changed
Project reference → Enterprise.Application.Shared\Email\Email.csproj
DI → services.AddGraphEmail()
Sample endpoint → POST /api/v1/email/send
Graph env keys in local.settings.json / template
Configure (local.settings.json → Values)
"GRAPH_TENANT_ID": "...",
"GRAPH_CLIENT_ID": "...",
"GRAPH_CLIENT_SECRET": "...",
"GRAPH_SENDER_USER_ID": "noreply@contoso.com"
Send example

POST /api/v1/email/send
{
  "to": "user@contoso.com",
  "subject": "Hello from template",
  "body": "<p>This is a test email.</p>",
  "isHtml": true
}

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

** USAGE:
What changed
Project reference → Enterprise.Application.Shared\Storage\Storage.csproj
DI → services.AddFileShare(configuration)
Sample endpoint → GET /api/v1/storage/list?directoryPath=optional
Flat env keys in local.settings.json / template:
FileShareConnectionString
FileShareName

Configure locally
In local.settings.json → Values:

"FileShareConnectionString": "your-azure-file-share-connection-string",
"FileShareName": "your-share-name"

Test
http://localhost:7071/api/v1/storage/list

Optional folder:

http://localhost:7071/api/v1/storage/list?directoryPath=folder

**Also check below end points.**
Examples
Upload

POST /api/v1/storage/upload
{
  "localFilePath": "C:\\data\\input\\report.pdf",
  "remoteFilePath": "folder/report.pdf"
}
Download

GET /api/v1/storage/download?filePath=folder/hello.txt
List


GET /api/v1/storage/list
GET /api/v1/storage/list?directoryPath=folder


# compression usage
DI:
services.AddCompression();

Usage:
await compression.ZipDirectoryAsync(@"C:\data\input", @"C:\data\output.zip");
await compression.UnzipAsync(@"C:\data\output.zip", @"C:\data\extracted");

Test after restart
http://localhost:7071/api/v1/compression/sample-zip
Also visible in Swagger: http://localhost:7071/api/swagger/ui
1) Zip directory
POST /api/v1/compression/zip-directory

{
  "sourceDirectory": "C:\\data\\input",
  "zipFilePath": "C:\\data\\output.zip"
}
Uses: ZipDirectoryAsync(sourceDirectory, zipFilePath)

2) Unzip
POST /api/v1/compression/unzip

{
  "zipFilePath": "C:\\data\\output.zip",
  "destinationDirectory": "C:\\data\\extracted"
}
Uses: UnzipAsync(zipFilePath, destinationDirectory)

# logging (Serilog) usage
DI:
services.AddSerilogLogging(configuration);
// or for generic host:
builder.Host.UseSharedSerilog();

Optional appsettings.json Serilog section is supported.
Default sinks: Console + rolling file under Logs/log-.txt

**Usage: 
Flat logging settings (appsettings.json)
"ApplicationName": "Enterprise.Function.Template",
"MinimumLevel": "Information",
"LogDirectory": "Logs",
"WriteToConsole": "true",
"WriteToFile": "true"
Restart the host; you should see Serilog console output and files under Logs/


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

** USAGE 
* What changed
Project reference → Enterprise.Application.Shared\KeyVault\KeyVault.csproj
DI → services.AddKeyVaultSecrets()
Sample endpoint → GET /api/v1/keyvault/secret?secretName=...
Env keys in local.settings.json / template
* Configure (Values)
"KEYVAULT_URI": "https://my-vault.vault.azure.net/",
"KEYVAULT_TENANT_ID": "",
"KEYVAULT_CLIENT_ID": "",
"KEYVAULT_CLIENT_SECRET": ""
KEYVAULT_URI is required
Client credentials are optional; if empty, it uses DefaultAzureCredential (VS login / Azure CLI / Managed Identity)
Test
GET /api/v1/keyvault/secret?secretName=SqlConnectionString


# INTEGRATE THIS SHARE PROJECT IN FUNCTION APP
Right-click the function project (Enterprise.Function.Template)
Add → Project Reference…
Choose Database.csproj / Configuration.csproj
That makes the shared code available to the function app
That is enough for build + using Database; + AddDatabase().

#   SECURITY

Usage:

What was added
Project reference → Enterprise.Application.Shared/Security/Security.csproj
DI → services.AddJwtSecurity(configuration) in DependencyInjection.cs
Sample → POST /api/v1/security/token (SecuritySampleFunction → IJwtTokenService.CreateToken)
Config in local.settings.json Values:
JwtIssuer, JwtAudience, JwtSecretKey (≥32 chars), JwtExpirationMinutes
README updated with Security usage and the sample route
Replace the placeholder JwtSecretKey before using the token endpoint in a real environment.
