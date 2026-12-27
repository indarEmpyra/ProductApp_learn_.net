/*================================================================================================================*/
//? What do we get when we build / publish a .NET web app? (folders, files, and what is inside each)
/*================================================================================================================*/
// Checked on a demo ASP.NET Core web project published with `dotnet publish -c Release` (.NET 9 SDK), and on this
// project's own bin/Debug/net9.0 folder. File names use "ProductApp" — it is always <AssemblyName> from the .csproj.

//# "build" and "publish" are different commands that produce different folders
//   dotnet build     -> bin/<Configuration>/<TFM>/            e.g. bin/Debug/net9.0/   (for running/debugging on YOUR machine)
//   dotnet publish   -> bin/<Configuration>/<TFM>/publish/    or any folder given with -o  (for DEPLOYING to a server)
// Publish = build + collect ONLY what the server needs + generate web.config. Copy this folder to the server.
//   dotnet publish -c Release -o C:\inetpub\ProductApp

//# A. The publish folder (what you copy to IIS / a server)

// publish/
//   ProductApp.dll                          <- All your C# (controllers, services, models, DbContext, migrations) compiled into one assembly as IL.
//   ProductApp.exe                          <- A small Windows launcher that starts the dll. IIS in-process hosting doesn't use it. (apphost) that starts ProductApp.dll
//   ProductApp.pdb                          <- Debug symbols, which give stack traces file names and line numbers.
//   ProductApp.deps.json                    <- dependency manifest, A list of every NuGet package and version, and which DLLs belong to each.
//   ProductApp.runtimeconfig.json           <- which .NET runtime to use + runtime settings, The .NET runtime it needs (Microsoft.NETCore.App and Microsoft.AspNetCore.App 9.0) and runtime settings.
//   ProductApp.staticwebassets.endpoints.json <- manifest for serving wwwroot files (.NET 9)
//   web.config                              <- Tells IIS how to start the app. It's generated for web projects and only used on IIS. (auto-generated for web projects)
//   appsettings.json                        <- Copied unchanged, including connection strings, so treat the folder as sensitive.
//   appsettings.Development.json
//   appsettings.Production.json
//   wwwroot/                                <- static files (html/css/js/images), ONLY if the project has a wwwroot folder
//   Microsoft.EntityFrameworkCore.dll ...   <- every NuGet package DLL the app uses (EF Core, SqlClient, Swashbuckle...)
//   runtimes/<rid>/native/...               <- OS-specific native DLLs some packages need (e.g. SqlClient's win-x64 files)
//   <culture folders> (de, fr, ja, ...)     <- translated resource DLLs that come with some packages (e.g. Humanizer)

//# B. What each file contains

//# ProductApp.dll — your application
// All your C# (Controllers, Services, Models, Data, Migrations, Program.cs) compiled into ONE assembly, stored as
// IL (Intermediate Language), not machine code. The runtime's JIT compiles IL to machine code when the app runs.
// Includes: the migrations (they are just classes), your DbContext, embedded resources.
// Does NOT include: the .cs source files, learn_*.cs notes (they are compiled in, but only as code — they are
// not shipped as text), Properties/launchSettings.json, ProductApp.http, .sln/.csproj.

//# ProductApp.exe — the "apphost"
// A tiny native launcher (about 160 KB). Double-click or run it and it finds the .NET runtime and runs ProductApp.dll.
// Windows only. On Linux/macOS you get an extensionless executable named ProductApp instead.
// IIS in-process hosting does NOT use it (ANCM loads the DLL directly); out-of-process hosting and web.config's
// processPath="dotnet" argument="ProductApp.dll" do use the dll (or the exe).

//# ProductApp.pdb — symbols
// Maps IL back to your source lines so stack traces show file names and line numbers and debuggers can step through.
// Safe to leave out for a locked-down production box, but keeping it gives much better exception stack traces.

//# ProductApp.deps.json — "dependency manifest"
// A JSON list of everything the app needs: every NuGet package + version (Microsoft.EntityFrameworkCore 9.0.12,
// Swashbuckle.AspNetCore 10.1.7 ...) and exactly which DLL files and native runtimes belong to each one.
// The .NET host reads it at startup to decide which DLLs to load and from where. Don't edit it by hand.

//# ProductApp.runtimeconfig.json — "which runtime and runtime settings"
// Small JSON file. For this project it says:
//   "tfm": "net9.0"
//   "frameworks": [ Microsoft.NETCore.App 9.0.0, Microsoft.AspNetCore.App 9.0.0 ]     <- required shared runtimes
//   "configProperties": { "System.GC.Server": true, ... }                               <- GC / runtime switches
// If the server doesn't have a matching .NET 9 runtime (or the Hosting Bundle for IIS), the app won't start (500.31).
// Rolls forward to newer patch versions automatically (9.0.0 means "9.0.0 or newer 9.0.x").

//# web.config — only for IIS
// Auto-generated at publish time for ASP.NET Core apps. Tells IIS: "load the ASP.NET Core Module (ANCM), start this
// app, hosting model InProcess/OutOfProcess, stdout log settings". Not used by Kestrel/Linux/Docker. If you already
// have a web.config in the project root, publish uses and updates yours instead of generating a new one.
// (See the IIS notes above, and the warning about plaintext passwords inside web.config.)

//# appsettings.json, appsettings.Development.json, appsettings.Production.json — configuration
// Copied unchanged from the project root. appsettings.json is always loaded; the file named after the current
// ASPNETCORE_ENVIRONMENT (Development / Production) is layered on top and overrides matching keys.
// They contain the connection string, logging levels, JWT settings, etc. — so the published folder can contain
// secrets. Treat the folder (and any zip of it) as sensitive. See learn_Net_config_appsetting_launchSettings.cs.

//# wwwroot/ — static files
// Only appears if the project has a wwwroot folder. Contents are served as-is by app.UseStaticFiles() /
// MapStaticAssets(). In .NET 9 publish also pre-compresses them: index.html, index.html.br (Brotli), index.html.gz.
// A pure Web API (like ProductApp, no wwwroot folder) won't have it.

//# ProductApp.staticwebassets.endpoints.json
// Manifest used by MapStaticAssets() (new in .NET 9) — lists each static file, its URL, ETag, and compressed
// variants. Present even when wwwroot is empty. Safe to ignore.

//# Package DLLs (Microsoft.*.dll, Swashbuckle.*.dll, Azure.*.dll ...)
// Each NuGet package you reference (and ITS dependencies, transitively) is copied beside your DLL.
// Framework DLLs (System.*.dll, Microsoft.AspNetCore.*.dll) are NOT copied — they come from the installed shared runtime.
// Rule: if a DLL is missing on the server you get FileNotFoundException/"Could not load file or assembly" at runtime.

//# runtimes/ folder
// Platform-specific native/managed DLLs picked by OS + CPU: runtimes/win-x64/native/..., runtimes/unix/lib/...
// Packages like Microsoft.Data.SqlClient ship one binary per OS; .NET chooses the right one at runtime.
// Keep this folder — deleting it breaks database access on some machines.

//# Language folders (af, ar, de, fr, ja, zh-Hans ...)
// "Satellite assemblies" — each holds translated strings for one culture, shipped by packages like Humanizer.
// You don't use them directly. Can be trimmed with <SatelliteResourceLanguages>en</SatelliteResourceLanguages>
// in the .csproj to shrink the output.

//? C. What does NOT get published (stays on your dev machine)
//   *.cs source files, *.csproj, *.sln, Properties/launchSettings.json (only used by `dotnet run` / VS),
//   Controllers/ Services/ Models/ folders (they're inside ProductApp.dll), Migrations/ folder (also compiled in),
//   obj/ folder, ProductApp.http, .git, learn_*.cs notes as files.
// So Migrations are NOT run automatically from the published folder — you apply them with `dotnet ef database update`
// from the source project, a generated SQL script (dotnet ef migrations script), or db.Database.Migrate() in code.

//? D. build output (bin/Debug/net9.0) vs publish output — differences
//   bin/Debug/net9.0                          publish
//   ----------------------------------------  -------------------------------------------
//   Unoptimized code, full debug info         Release: optimized code (use -c Release)
//   No web.config                             web.config generated
//   Includes DESIGN-TIME / tooling DLLs       Includes whatever the runtime asset list says
//   Not meant to be copied elsewhere          Meant to be copied to the server
//
// In THIS project bin/Debug/net9.0 has a lot of extra DLLs (Microsoft.CodeAnalysis*.dll, Microsoft.Build*.dll,
// dotnet-aspnet-codegenerator-design.dll, Humanizer + ~40 language folders). They come from the package
// Microsoft.VisualStudio.Web.CodeGeneration.Design, which is a scaffolding tool. In ProductApp.csproj the EF Design
// and Tools packages are marked PrivateAssets="all" (kept out of the output), but the CodeGeneration.Design package is
// not — so those tooling DLLs get copied. Marking it <PrivateAssets>all</PrivateAssets> too (or removing it after
// you've finished scaffolding) keeps the deployed folder much smaller.

//? E. Other publish styles (the file list changes)
//   Framework-dependent (default)           small; the server must have the .NET runtime / Hosting Bundle installed
//   dotnet publish -c Release -r win-x64 --self-contained true
//                                           adds the whole runtime (hundreds of DLLs: coreclr.dll, hostfxr.dll,
//                                           System.*.dll ...), ~70+ MB; the server needs NO .NET installed.
//   -p:PublishSingleFile=true               packs your dll + dependencies into one .exe (plus appsettings/web.config)
//   -p:PublishTrimmed=true                  self-contained only; removes unused framework code (risky with reflection/EF)
//   -p:PublishReadyToRun=true               pre-compiles to native code for faster startup; bigger files

//? F. The obj/ folder (not deployed)
// Temporary working area for the build: project.assets.json (the resolved NuGet package graph, written by
// `dotnet restore`), *.nuget.g.props/targets, generated AssemblyInfo.cs, GlobalUsings.g.cs (ImplicitUsings), and
// intermediate copies of ProductApp.dll. Safe to delete — the next build recreates it. bin/ and obj/ are in .gitignore.



# region .Net deployment

//? What are .dll files?
// .dll files are Dynamic Link Libraries, which are files that contain code and data that can be used by multiple programs simultaneously. 
// They allow for code reuse and modular programming, as they can be shared across different applications without the need for duplication. 
// .dll files can contain functions, classes, and resources that can be accessed by other programs, making them an 
// essential part of the Windows operating system and many software applications.  

//? How to deploy a .dll file?
// To deploy a .dll file, you can follow these steps:
// 1. Build the .dll file: First, you need to compile your code into a .dll file using a development environment like Visual Studio or a command-line compiler.
// 2. Copy the .dll file: Once you have the .dll file, you need to copy it to the appropriate location on the target machine. 
// This could be the same directory as the executable that will use the .dll, or a system directory like C:\Windows\System32 for global access.
// 3. Register the .dll file (if necessary): If the .dll file contains COM components, you may need to register it using the regsvr32 
// command in the command prompt. For example, you can run "regsvr32 yourfile.dll" to register the .dll file.
// 4. Update the application configuration: If your application relies on the .dll file, you may need to update the application's configuration file 
// (e.g., app.config or web.config) to reference the .dll file correctly.
// 5. Test the deployment: Finally, you should test the application to ensure that it can successfully load and use the .dll file without any issues. 
// This may involve running the application and verifying that the functionality provided by the .dll is working as expected.  

//? What are the advantages of using .dll files?
// The advantages of using .dll files include:  
// 1. Code Reusability: .dll files allow developers to reuse code across multiple applications, reducing redundancy and improving efficiency.
// 2. Modular Programming: .dll files enable developers to break down complex applications into smaller, more manageable modules, making it easier 
// to maintain and update the codebase.
// 3. Memory Efficiency: Since .dll files can be shared among multiple applications, they can help reduce memory usage by allowing multiple 
// programs to use the same code and resources without duplication.
// 4. Faster Load Times: .dll files can be loaded into memory only when needed, which can improve the startup time of applications that rely on them.
// 5. Easier Updates: When a .dll file is updated, all applications that use that .dll can benefit from the update without needing to be recompiled, 
// as long as the interface remains consistent. This allows for easier maintenance and bug fixes. 
// 6. Language Interoperability: .dll files can be created using different programming languages, allowing for interoperability between applications 
// written in different languages. This can facilitate integration and collaboration between teams using different technologies.  
// 7. Security: .dll files can be signed with a digital signature to ensure their authenticity and integrity, providing an additional layer of 
// security for applications that rely on them. This helps prevent unauthorized modifications and ensures that the .dll file has not been tampered with.  

//? What are the disadvantages of using .dll files?
// The disadvantages of using .dll files include:
// 1. Dependency Issues: If a .dll file is missing or not properly registered, applications that rely on it may fail to run, leading to errors and crashes.
// 2. Versioning Problems: If multiple applications use different versions of the same .dll file, it can lead to compatibility issues 
// and conflicts, often referred to as "DLL Hell."
// 3. Security Risks: If a .dll file is compromised or contains malicious code, it can pose a security risk to applications that use it, 
// potentially leading to data breaches or system vulnerabilities.
// 4. Performance Overhead: Loading and using .dll files can introduce performance overhead, especially if the .dll file is large or 
// contains complex code, which can slow down the application that relies on it.
// 5. Complexity in Deployment: Deploying .dll files can be complex, especially when dealing with multiple applications and different 
// versions of the same .dll file, requiring careful management and testing to ensure compatibility and stability. 
// 6. Limited Debugging: Debugging issues related to .dll files can be challenging, especially if the source code for the .dll is not available, 
// making it difficult to identify and resolve problems that may arise from using the .dll file.  

//? What are some common use cases for .dll files?
// Some common use cases for .dll files include:  
// 1. Shared Libraries: .dll files are often used to create shared libraries that can be used by multiple applications, 
// allowing for code reuse and modular programming.
// 2. Plugin Systems: .dll files can be used to create plugin systems, where applications can dynamically load and use additional functionality 
// provided by .dll files without needing to be recompiled.
// 3. Device Drivers: .dll files are commonly used in the development of device drivers, allowing for communication between the operating system and hardware devices.
// 4. COM Components: .dll files can be used to create COM (Component Object Model) components, which can be used for inter-process communication 
// and integration between different applications.
// 5. Game Development: .dll files are often used in game development to create reusable libraries for graphics, physics, and other game-related 
// functionality, allowing for efficient development and maintenance of game code.
// 6. Web Development: .dll files can be used in web development to create reusable libraries for server-side functionality, such as data access, 
// authentication, and business logic, allowing for modular and maintainable web applications.   

//? Is the .dll files only way to deploy a Net app?
// No, .dll files are not the only way to deploy a .NET application. In addition to .dll files, you can also deploy a .NET application using 
// executable (.exe) files, which contain the main entry point of the application. Additionally, you can use other deployment methods such as 
// ClickOnce, which allows for easy installation and updates of .NET applications, or you can create a self-contained deployment that includes 
// all necessary dependencies within a single package. The choice of deployment method depends on the specific requirements of your application and the target environment.    

//? How to deploy a .NET application using .dll files?
// To deploy a .NET application using .dll files, you can follow these steps:
// 1. Build the application: First, you need to compile your .NET application into a .dll file using a development environment like Visual Studio or a command-line compiler.
// 2. Copy the .dll file: Once you have the .dll file, you need to copy it to the appropriate location on the target machine. This could be the same directory as the executable that will use the .dll, or a system directory like C:\Windows\System32 for global access.
// 3. Register the .dll file (if necessary): If the .dll file contains COM components, you may need to register it using the regsvr32 command in the command prompt. For example, you can run "regsvr32 yourfile.dll" to register the .dll file.
// 4. Update the application configuration: If your application relies on the .dll file, you may need to update the application's configuration file (e.g., app.config or web.config) to reference the .dll file correctly.
// 5. Test the deployment: Finally, you should test the application to ensure that it can successfully load and use the .dll file without any issues. This may involve running the application and verifying that the functionality provided by the .dll is working as expected.  

//# Can we see step-by-step code example of deploying a .NET application using .dll files on a local IIS/IIsExpress server?
// Sure! Here is a step-by-step code example of deploying a .NET application using .dll files on a local IIS/IIS Express server:
// Step 1: Create a .NET application and build it to generate the .dll file.
// For example, you can create a simple ASP.NET Core web application and build it to generate the .dll file. In Visual Studio, 
// you can right-click on the project and select "Build" to generate the .dll file in the output directory (e.g., bin\Debug\netcoreapp3.1\).

// Step 2: Copy the .dll file to the appropriate location on the target machine.
// For example, you can copy the generated .dll file to a directory on your local machine, such as C:\MyApp\bin\. 
// Why bin? Because the .dll file is typically placed in the same directory as the executable that will use it, and in this case, the 
// executable is the web application hosted on IIS/IIS Express.  

// Step 3: Set up IIS/IIS Express to host the application.
// You can create a new site in IIS/IIS Express and point it to the directory where you copied the .dll file. Make sure to configure the 
// application pool to use the correct .NET runtime version.  

// Step 4: Update the application configuration (if necessary).
// If your application relies on the .dll file, you may need to update the application's configuration file (e.g., appsettings.json or web.config) to 
// reference the .dll file correctly. For example, you may need to specify the path to the .dll file in the configuration settings.

// Step 5: Test the deployment. 
// Finally, you should test the application to ensure that it can successfully load and use the .dll file without any issues. You can do this by 
// navigating to the URL of your application in a web browser (e.g., http://localhost:5000/) and verifying that the functionality provided by the .dll is 
// working as expected. If there are any issues, you can check the IIS/IIS Express logs for error messages and troubleshoot accordingly. 


/*_______________________________________________________________________________________________________________________________ */



//? Mental Model

// Deploying a .NET app to IIS is similar to:

// Build your application.
// Copy the published files to the server.
// Create/configure an IIS website.
// Tell IIS how to run the application.
// Ensure the required .NET runtime exists on the server.

// Think of IIS as the front door/reverse proxy and your ASP.NET Core application as the actual application process.

// Browser
//    |
//    v
//  IIS
//    |
//    v
// ASP.NET Core App (Kestrel)
//    |
//    v
// Database


//# Step 1: Install .NET Runtime on Server

// On the IIS server, install:

// .NET Hosting Bundle (recommended)
// This includes:
// .NET Runtime
// ASP.NET Core Runtime
// IIS Integration Module

// For example, if your application targets:

// <TargetFramework>net8.0</TargetFramework>

// Install the .NET 8 Hosting Bundle on the server.

// Verify:
// dotnet --info


//# Step 2: Publish the Application

// From Visual Studio:

// Right Click Project
// Publish
// Folder
// Publish -> Folder

// Output example:

// bin\Release\net8.0\publish\

// or CLI:

// dotnet publish -c Release

// Output:

// bin/Release/net8.0/publish/

// You will see files like:

// MyApp.dll
// appsettings.json
// web.config
// wwwroot/


//# Step 3: Copy Files to IIS Server

// Create a folder:

// D:\Websites\MyApp

// Copy all published files:

// D:\Websites\MyApp
//     MyApp.dll
//     web.config
//     appsettings.json
//     wwwroot

//# Step 4: Create Application Pool
// An application pool is a container for your web applications in IIS. It provides isolation and manages the resources for your application.

// Can we use the DefaultAppPool? Yes, but it's best practice to create a separate application pool for each application for better isolation and security.

// Can we manage without an application pool? No, IIS requires an application pool to run web applications. Each website in IIS must be assigned to an application pool, 
// which provides the necessary environment for the application to run. 

// Open IIS Manager.

// Application Pools
// Add Application Pool

// Example:

// Name: MyAppPool
// .NET CLR Version: No Managed Code
// Managed Pipeline: Integrated
// Why "No Managed Code"?

// ASP.NET Core runs in its own process.

// IIS simply forwards requests.

//# Step 5: Create Website
// Now we create a website in IIS that points to our application files and uses the application pool we just created.
// In IIS:

// Sites
//    -> Add Website

// Example:

// Site Name:
// MyApp

// Physical Path:
// D:\Websites\MyApp

// Port:
// 8080

// What port to choose?
// Any unused port will work. Common choices are 8080, 5000, etc. Avoid ports below 1024 as they require admin privileges.

// Assign:

// Application Pool:
// MyAppPool

//# Step 6: Give Folder Permissions

// The IIS App Pool identity needs access.

// Example:

// D:\Websites\MyApp

// Grant:

// IIS AppPool\MyAppPool

// Permissions:

// Read
// Execute
// Write (if logs/uploads required)

//# Step 7: Start Website

// Browse:

// http://server-ip:8080

// or

// http://localhost:8080

// Application should load.

//# Understanding web.config

// When you publish an ASP.NET Core app, a web.config is usually generated:

// <aspNetCore
//     processPath="dotnet"
//     arguments=".\MyApp.dll"
//     stdoutLogEnabled="false"
//     stdoutLogFile=".\logs\stdout" />

// This tells IIS:

// Run:
// dotnet MyApp.dll

// behind the scenes.

// Framework-Dependent vs Self-Contained Deployment

// Framework-Dependent

// Publish:

// dotnet publish -c Release

// Server needs:

// .NET Runtime Installed

// Deployment size:

// Small
// Self-Contained

// Publish:

// dotnet publish -c Release -r win-x64 --self-contained true

// Output contains:

// dotnet runtime
// your app
// all dependencies

// Server does NOT need .NET installed.

// Deployment size:

// Large

// Common for customer-managed servers.

//? Common IIS Errors
//#1 HTTP Error 500.30

// Meaning:

// App failed to start

// Check:

// dotnet MyApp.dll

// from command prompt.

// Usually:

// Missing config
// Missing runtime
// Startup exception

//#2 HTTP Error 500.31

// Meaning:

// Required runtime missing

// Install correct hosting bundle.

//#3 HTTP Error 502.5

// Meaning:

// Process crashed during startup

// Enable stdout logging.

// stdoutLogEnabled="true"

// Create:

// logs/

// folder and inspect logs.

// Typical Production Deployment Flow

// For the deployment system you're building with Jenkins:

// Developer
//     |
//     v
// Bitbucket
//     |
//     v
// Jenkins
//     |
//     v
// dotnet publish
//     |
//     v
// Copy publish folder
//     |
//     v
// IIS Server
//     |
//     v
// Recycle App Pool

// Example Jenkins commands:

// dotnet restore
// dotnet build -c Release
// dotnet publish -c Release -o PublishOutput

// Then:

// xcopy PublishOutput D:\Websites\MyApp /E /Y

// Finally:

// Restart-WebAppPool MyAppPool

// This is the deployment pattern you'll see in many enterprise IIS-hosted ASP.NET Core applications.



/*______________________________________________________________________________________________________________________________ */


//? Deploying an ASP.NET Core application to Azure is actually simpler than deploying to IIS because Azure manages much of the infrastructure for you.

// Mental Model

// Think of it like this:

// Your Code
//     |
//     v
// dotnet publish
//     |
//     v
// Azure App Service
//     |
//     v
// Kestrel + IIS (managed by Azure)
//     |
//     v
// Users

// You don't need to:

// Install IIS
// Configure Application Pools
// Configure Hosting Bundle
// Manage Windows Server patches

// Azure App Service handles these for you.

// Option 1: Deploy from Visual Studio (Easiest)
// Step 1: Create Azure App Service

// In Azure Portal:

// Create Resource
// Web App
// Fill:
// Subscription: Your Subscription
// Resource Group: MyRG
// Name: myapp-prod
// Runtime Stack: .NET 8
// Region: Central India

// Create.

// Step 2: Publish from Visual Studio

// Right-click project:

// Publish

// Choose:

// Azure

// Select:

// Azure App Service

// Sign in and choose:

// myapp-prod

// Click:

// Publish

// Visual Studio will:

// Build
// Publish
// Zip
// Upload
// Deploy

// Automatically.

// Option 2: Deploy Using Azure CLI

// Publish locally:

// dotnet publish -c Release

// Create zip:

// zip -r app.zip publish/*

// Deploy:

// az webapp deployment source config-zip \
//   --resource-group MyRG \
//   --name myapp-prod \
//   --src app.zip
// Option 3: Deploy via GitHub Actions (Recommended)

// This is the modern approach.

// Developer
//     |
//     v
// GitHub
//     |
//     v
// GitHub Actions
//     |
//     v
// Azure App Service

// Every push to:

// main

// automatically deploys.

// Example workflow:

// name: Build and Deploy

// on:
//   push:
//     branches:
//       - main

// jobs:
//   build:
//     runs-on: ubuntu-latest

//     steps:
//     - uses: actions/checkout@v4

//     - uses: actions/setup-dotnet@v4
//       with:
//         dotnet-version: 8.0.x

//     - run: dotnet restore
//     - run: dotnet build --configuration Release
//     - run: dotnet publish -c Release -o publish

//     - uses: azure/webapps-deploy@v3
//       with:
//         app-name: myapp-prod
//         package: publish
// Option 4: Deploy via Azure DevOps

// Many enterprises use:

// Azure Repos
// Azure Pipelines
// Azure App Service

// Pipeline:

// Build
//     ↓
// Publish Artifacts
//     ↓
// Release Pipeline
//     ↓
// Azure App Service

// Very similar to Jenkins.

// App Settings

// Instead of editing:

// appsettings.Production.json

// on the server, use:

// Azure Portal
//   ↓
// App Service
//   ↓
// Environment Variables

// Example:

// ConnectionStrings__DefaultConnection
// Server=mydb.database.windows.net;
// Database=MyDb;
// User Id=...
// Password=...

// ASP.NET Core automatically reads these.

// Database Deployment

// Typical setup:

// ASP.NET Core App
//       |
//       v
// Azure SQL Database

// Connection string:

// {
//   "ConnectionStrings": {
//     "DefaultConnection": ""
//   }
// }

// Stored securely in App Service settings.

// Logs & Troubleshooting

// Enable:

// App Service
//     ↓
// Monitoring
//     ↓
// App Service Logs

// View logs:

// Log Stream

// in Azure Portal.

// Useful for startup errors.

// Deployment Slots (Very Important)

// Production deployments often use slots.

// Example:

// Production
// Staging

// Flow:

// Deploy → Staging
// Test
// Swap
// Production

// Benefits:

// Zero downtime
// Easy rollback
// Safe releases

// Example:

// myapp-staging.azurewebsites.net

// After testing:

// Swap

// Azure instantly switches traffic.

// Custom Domain

// Default URL:

// https://myapp-prod.azurewebsites.net

// Custom:

// https://api.mycompany.com

// Configure:

// Custom Domains

// inside App Service.

// Azure can automatically manage SSL certificates for many scenarios.

// CI/CD Flow Similar to Your Jenkins Experience

// Since you've worked with Jenkins, Bitbucket, and deployment automation, a typical Azure production flow would be:

// Developer
//     |
//     v
// Bitbucket/GitHub
//     |
//     v
// Pipeline (Jenkins/Azure DevOps/GitHub Actions)
//     |
//     v
// dotnet publish
//     |
//     v
// Package Artifact
//     |
//     v
// Azure App Service (Staging Slot)
//     |
//     v
// Smoke Test
//     |
//     v
// Swap to Production

// This is one of the most common enterprise deployments for ASP.NET Core applications on Azure.







// Steps for deploying ProductApp to local IIS
// #	Step	What it does	Status
// 1	Enable IIS Windows feature	Installs the actual web server software (wasn't present on this machine at all)	✅ Done
// 2	Install .NET 9.0 Hosting Bundle	Installs the ASP.NET Core Module (ANCM) — the IIS plugin that forwards requests into a .NET process — plus the matching runtime	✅ Done
// 3	dotnet publish -c Release	Builds a clean, deployment-ready copy of the app (optimized, with auto-generated web.config) into C:\inetpub\ProductApp	✅ Done
// 4	Install SQL Server Express	Your app uses EF Core + SQL Server, but only LocalDB existed (dev-only, tied to your login). IIS runs under a different account, so a real SQL instance was needed. Installed as instance SQLEXPRESS	✅ Done
// 5	Create App Pool (ProductAppPool, No Managed Code) + Site (ProductApp, port 8080)	The app pool is the worker process that runs your code; "No Managed Code" tells IIS not to load the old .NET Framework CLR, since ASP.NET Core manages its own runtime	✅ Done
// 6	Update appsettings.json connection string	Point it at .\SQLEXPRESS instead of (localdb)\mssqllocaldb	⏳ Next
// 7	Run EF Core migrations	Creates the actual database/schema on the new SQL Server Express instance (it's empty right now)	⏳ Pending
// 8	Grant the app pool identity SQL Server access	IIS AppPool\ProductAppPool needs a SQL login + permissions on the database	⏳ Pending
// 9	Browse http://localhost:8080	Confirm the app actually loads end-to-end	⏳ Pending
// The LocalDB alternative (what we didn't take, and why)
// You can skip installing SQL Server Express and keep using (localdb)\mssqllocaldb, but it requires bending IIS's normal security model:

// LocalDB is a per-user, on-demand SQL instance — it isn't a Windows service, it spins up under whichever Windows account first touches it, and by default only that account (and processes running as that account) can connect to it.
// IIS app pools normally run as a virtual identity (ApplicationPoolIdentity), which is not your Windows account — so it simply can't see your LocalDB instance.
// To make it work, you'd have to:
// In IIS Manager → Application Pool → Advanced Settings → set Identity to your own Windows account (instead of ApplicationPoolIdentity), and set Load User Profile = True.
// This means the site now runs with your personal Windows credentials — fine for a quick solo test on your own machine, but it's not how real deployments work (a server shouldn't run web apps under a named person's login), and it breaks the moment that person's password changes or the account is disabled.
// It also doesn't reflect real-world practice — every actual IIS/production deployment uses a proper SQL Server instance (Express, Standard, or Azure SQL), not LocalDB. That's exactly why I steered toward installing SQL Server Express: it's the same pattern you'd use later on a real server, just free and local.


/*_______________________________________________________________________________________________________________________________ */

//? Local IIS deployment — repeatable runbook (worked example: ProductApp)

// Mental model:
// Browser -> IIS (port 8080) -> ASP.NET Core Module (ANCM) -> app process (Kestrel, in-process) -> EF Core -> SQL Server
// IIS never runs your C# code directly. It's a front door that hands requests to ANCM, which boots your app's
// own runtime inside the IIS worker process. That's why the app pool is set to "No Managed Code" —
// IIS's old .NET Framework CLR has nothing to do with ASP.NET Core.

//# Part A: One-time machine setup (per server, not per app)
// 1. Enable IIS (Windows feature) — the web server software itself.
// 2. Install the .NET Hosting Bundle matching your <TargetFramework> major version (e.g. net9.0 -> 9.0 Hosting Bundle,
//    not just "current", which may resolve to a newer major version like 10).
//    Installs ANCM (the IIS plugin) + the matching ASP.NET Core shared runtime.
// 3. Install a real database server if your app needs one (e.g. SQL Server Express).
//    LocalDB is dev-only — tied to a Windows user session, unreachable by the IIS app pool identity.

// Gotcha hit: the small SQL Server bootstrap installer (SSEI, ~4MB stub) failed silently — likely a corporate
// proxy blocking its internal download-the-real-media step. Fix: use the full self-contained installer instead
// (SQLEXPR_x64_ENU.exe, ~300MB, same official download.microsoft.com domain, no secondary download needed).

//# Part B: Per-application deployment (repeat for every app / every release)

// 1. Publish a Release build:
//    dotnet publish -c Release -o C:\inetpub\<AppName>
//    Different from bin/Debug — optimized, and the SDK auto-generates web.config telling ANCM how to launch
//    the app (dotnet YourApp.dll).

// 2. Create an App Pool — one per app, "No Managed Code". Isolation: one app's crash doesn't take others down.

// 3. Create the Site — physical path = publish folder, bind to a port above 1024 (avoids extra permissions needed).

// 4. Fix folder permissions if needed — app pool runs as virtual identity "IIS AppPool\<PoolName>";
//    needs read access to the publish folder (usually inherited automatically under C:\inetpub).

// 5. Point config at a reachable database:
//    - Don't edit appsettings.json directly. Add appsettings.Production.json instead.
//    - IIS defaults to the "Production" environment (no ASPNETCORE_ENVIRONMENT set = Production), so this file
//      overlays only in that context — local `dotnet run` (Development) stays on LocalDB, untouched.
//    - Use a connection string the app pool identity can actually authenticate with.

// 6. Apply EF Core migrations to the target database:
//    dotnet ef database update --connection "<production connection string>"
//    --connection overrides just for this command — no need to touch config files to run it.

// Gotcha hit: EF Core refused to migrate ("pending model changes") because a model change (new Role entity)
// had never been captured in a migration. Fix: run `dotnet ef migrations add <Name>` first whenever you see
// that error, then re-run `database update`.

// 7. Grant the app pool identity a database login (Windows Authentication):
//    CREATE LOGIN [IIS AppPool\<PoolName>] FROM WINDOWS;
//    USE YourDb;
//    CREATE USER [AppUser] FOR LOGIN [IIS AppPool\<PoolName>];
//    ALTER ROLE db_owner ADD MEMBER [AppUser];
//    Most commonly forgotten step — the app pool identity is virtual and doesn't exist in SQL Server until
//    you explicitly create a login for it.

// 8. Restart the app pool (Restart-WebAppPool -Name <PoolName>) so it picks up the new web.config/connection
//    string, then hit a REAL endpoint (not "/" — check controllers for actual routes, e.g. /api/product) to
//    confirm it works end-to-end. Root "/" returning 404 is normal for a controller-only API with no default route.

//# What to repeat next time you deploy a code change
// Only steps 1, 6 (if models changed), and 8 — app pool/site/permissions/DB login are one-time setup per app:
//    dotnet publish -c Release -o C:\inetpub\<AppName>
//    dotnet ef migrations add <Name>                    (only if models changed)
//    dotnet ef database update --connection "..."        (only if models changed)
//    Restart-WebAppPool -Name <PoolName>

# endregion



#region OfficeApp

//Root cause: HttpContext.Current.Request.ServerVariables (used throughout OneFlowAdapter/OneFlow.BusinessLayer for things like remote IP, user-agent tracking, pilot/demo server detection) depends on IServerVariablesFeature, which is only supplied by the IIS in-process hosting module. It doesn't exist when the app runs on Kestrel directly (dotnet run), so any request touching those code paths — like login — crashed with Feature ... IServerVariablesFeature is not available.

// Fixes applied (3 files):

// Start.cs — added the missing app.UseSystemWebAdapters() middleware call (the services were registered via AddSystemWebAdapters() but the middleware that wires up HttpContext.Current was never added to the pipeline).
// CommonUtilities.cs — GetRequestServerVariable now catches the missing-feature case and returns null gracefully instead of throwing, so it degrades safely under Kestrel while behaving identically under IIS.
// LoginBusiness.cs and UserTrackingBusiness.cs — two call sites (GetPilotNotice() and UpdateUserTrackForExit) called .ToUpper()/.Length directly on that value without a null check, which would have turned into a NullReferenceException once fix #2 started returning null. Made both null-safe.


//ServerVariables genuinely isn't available under Kestrel, remote-IP/user-agent tracking data will be empty when running via dotnet run locally (this was already broken, just silently — now it fails soft instead of crashing). In production under IIS in-process hosting, behavior is unchanged.


// Login crashing with IServerVariablesFeature is not available
// Cause: HttpContext.Current.Request.ServerVariables requires IIS in-process hosting; it doesn't exist under Kestrel (dotnet run). The app was missing the middleware that wires up System.Web compatibility, and downstream code wasn't null-safe against that.

// Code changes (3 files):

// OneFlowAPI/Start.cs — added the missing middleware registration:


// var app = builder.Build();

// app.UseSystemWebAdapters();   // ← added

// app.UseResponseCompression();
// OneFlowAdapter/CommonUtilities.cs — GetRequestServerVariable now catches the missing-feature exception and returns null instead of crashing:


// try
// {
//     var serverVariables = HttpContext.Current.Request.ServerVariables;
//     strValue = serverVariables.Get(strKey);
// }
// catch (InvalidOperationException)
// {
//     strValue = null;
// }
// OneFlow.BusinessLayer/LoginBusiness.cs — GetPilotNotice() called .ToUpper() directly on the (now potentially null) server variable result. Changed to compute serverName once via the null-safe Utilities.CStrN(...) helper and reuse it for both the "PILOTS" and "DEMO" checks.

// OneFlow.BusinessLayer/UserTrackingBusiness.cs — UpdateUserTrackForExit called .Length/.Substring directly on the (now potentially null) HTTP_USER_AGENT value. Changed to null-coalesce to "" first before measuring/substringing.



//  if you run this app under IIS (or IIS Express) using that web.config, with in-process hosting, ServerVariables would work correctly, because:

// In-process hosting loads ASP.NET Core directly inside the IIS worker process (w3wp.exe), and IIS's native module (Microsoft.AspNetCore.Server.IIS) supplies IServerVariablesFeature, backed by real IIS/HTTP.sys server variables (REMOTE_ADDR, HTTP_USER_AGENT, SERVER_NAME, etc.).
// Kestrel (what dotnet run launches directly) has no IIS module in front of it, so that feature is never registered — hence the crash.
// One nuance: it has to be in-process specifically (which this web.config already specifies). If it were hostingModel="OutOfProcess", IIS would just be a reverse proxy in front of Kestrel via the ASP.NET Core Module (ANCM), and you'd hit the same missing-feature problem even "on IIS."

// So to answer directly: running via IIS/IIS Express locally (using the existing web.config) would have avoided this error — but dotnet run bypasses IIS entirely, which is why it surfaced. The fixes I made keep things working either way, so you're not forced to use IIS for local dev anymore.


// Under IIS (in-process hosting, per web.config):
// IServerVariablesFeature is available, so ServerVariables.Get(strKey) succeeds normally — the try block returns the real value on the first line, the catch never triggers. Behavior is unchanged from before my fix: real IP addresses, user agents, server names, etc.

// Under Kestrel (dotnet run, no IIS in front):
// The feature is missing, the catch (InvalidOperationException) catches it, GetRequestServerVariable returns null instead of crashing. Downstream code now handles that null safely:

// RemoteIPAddress() — already safe (used CStrN(...) wrapping, so null → empty string, no crash).
// GetPilotNotice() — now null-safe via CStrN(...).
// UpdateUserTrackForExit's user-agent tracking — now null-safe via ?? "".
// So in both environments, the app won't crash. The one meaningful difference: under Kestrel, features that depend on server variables (remote-IP logging, browser/user-agent tracking, pilot/demo banner detection) will just get empty/blank values instead of real data, since that data genuinely isn't available outside IIS in-process hosting. That's a reasonable tradeoff for local dev via dotnet run — for accurate tracking data, IIS (or IIS Express with in-process hosting) is still the right choice.


//? What is in-process and out-process hosting
// These are the two ways an ASP.NET Core app can be hosted behind IIS. The difference matters for exactly the issue we just fixed.

// In-Process Hosting

// IIS (w3wp.exe)   
// └── ASP.NET Core Module (ANCM) loads CLR directly inside w3wp.exe
//     └── Your app runs inside the IIS worker process itself
// Your app runs inside the IIS worker process (w3wp.exe) — no separate process, no Kestrel involved at all.
// IIS's native module hands requests to your app directly via an in-memory API.
// Because your app lives inside IIS itself, it gets access to IIS-native features like IServerVariablesFeature — real REMOTE_ADDR, HTTP_USER_AGENT, SERVER_NAME, etc., sourced from IIS/HTTP.sys.
// Faster (no extra network hop), and is the default for ASP.NET Core apps deployed to IIS since .NET Core 3.0+.
// This is what hostingModel="InProcess" in this app's web.config selects.
// Out-of-Process Hosting

// IIS (w3wp.exe)                          Your app process (dotnet.exe / Kestrel)
// └── ASP.NET Core Module (ANCM)  ──HTTP──▶  Kestrel web server
//     acts as a reverse proxy               runs your actual app
// IIS just forwards (proxies) requests over a local loopback connection to a separate process running Kestrel — the same Kestrel that dotnet run uses directly.
// Your app never actually touches IIS internals; it just sees an HTTP request like any other Kestrel-hosted app.
// Because Kestrel doesn't implement IServerVariablesFeature, this mode has the exact same problem dotnet run had — the feature still wouldn't exist, even though IIS is technically "in front."
// Why this matters for your case
// In-process	Out-of-process	dotnet run (no IIS)
// Runs inside w3wp.exe?	Yes	No (separate process)	No
// Web server	IIS native	Kestrel (proxied)	Kestrel (direct)
// ServerVariables works?	✅ Yes	❌ No	❌ No
// So "hosted on IIS" only guarantees ServerVariables works if it's specifically in-process — which is what your web.config already specifies, and why running through Visual Studio's IIS Express (in-process by default) never showed this bug, while plain dotnet run did.

//?What do you mean by behind IIS? Do you mean IIS is just a gateway and inside asp.net core has all the set up to run the app? Please explain.

// The key fact: ASP.NET Core is self-contained
// Unlike classic ASP.NET (System.Web), which required IIS to run at all, an ASP.NET Core app is a standalone executable with its own built-in web server (Kestrel). Your OneFlowAPI.exe can listen on a port and serve HTTP all by itself — that's literally what happens with dotnet run. IIS is now optional, not a hard dependency.

// So the question becomes: when you do put IIS in front, what is IIS actually doing?

// Out-of-process: yes, IIS is "just a gateway"

// Internet/LAN → IIS (w3wp.exe) → [proxies over localhost] → dotnet.exe (Kestrel) → your app
// ANCM (the ASP.NET Core Module inside IIS) starts your app as a completely separate process, running its own Kestrel server on some internal port (e.g. 127.0.0.1:54321).
// IIS's only job is to accept the public-facing request and forward it to that internal Kestrel instance, then relay the response back — exactly like an nginx reverse proxy in front of a Node app.
// Your app has no idea IIS exists. It's the same Kestrel, same code path, as dotnet run. This is why it has the same ServerVariables limitation.
// In-process: no, IIS is not just a gateway — it becomes the server

// Internet/LAN → IIS (w3wp.exe)
//                  └── ANCM loads the .NET runtime directly inside w3wp.exe
//                      └── your app's middleware pipeline runs here, no Kestrel at all
// There's no separate process and no Kestrel. ANCM loads the CLR inside IIS's own worker process and calls directly into your app's request pipeline (the same Program.cs/middleware code, unchanged).
// IIS's native HTTP-handling layer replaces Kestrel as the low-level server component that ASP.NET Core sits on top of.
// Because your app is now living inside IIS itself, it gets direct access to IIS's native machinery — including real ServerVariables, Windows Authentication integration, HTTP.sys-level features, etc. — through an IIS-specific server implementation (IServerVariablesFeature and friends) instead of Kestrel's implementation, which doesn't have those concepts.
// The short version
// Is IIS "just a gateway"?
// Out-of-process	Yes — pure reverse proxy in front of a separate Kestrel process
// In-process	No — IIS is the server; your app's pipeline runs directly inside w3wp.exe
// Everything above the low-level server (routing, controllers, middleware, DI) is identical ASP.NET Core code in all three cases (dotnet run, out-of-process, in-process). Only the bottom layer — what actually accepts the raw HTTP connection — changes, and that's what determines whether ServerVariables is available.


#endregion



# region deployment files

// When you run a dotnet build command on a .NET Core / .NET application, the build system compiles your source code and generates a set of binaries and supporting configuration files. 
// These artifacts are placed in the bin/Debug/<framework>/ or bin/Release/<framework>/ directory.Here are all the standard files you will find in a .NET build folder:🚀 
// Primary Binaries
// ProjectName.dll: The compiled application or library. It contains the code translated into Intermediate Language (IL).ProjectName.exe: The executable file (on Windows) used to run the application. On non-Windows platforms, an extensionless executable binary is generated instead.
// ⚙️ Configuration & MetadataProjectName.runtime
// config.json: An essential file telling the .NET host exactly which shared runtime version (e.g., .NET 8.0) and settings to use to run the application.

// ProjectName.deps.json: The dependency manifest. It lists all internal and external dependencies (like NuGet packages) and their exact versions.

// 🛠️ Debugging & Compilation Artifacts
// ProjectName.pdb: Program Database (symbol) files. They map the compiled IL code back to your original C# source lines for debugging.
// ProjectName.xml: Optional XML documentation generated from your code comments (if enabled in your .csproj).

// 📦 Dependencies & Assets
// Third-Party .dll Files: Copy-local assemblies from NuGet packages or referenced projects needed at runtime.

// appsettings.json / appsettings.Development.json: Application configuration files copied from your project root (common in ASP.NET Core).

// wwwroot/ folder: For web applications, static assets like HTML, CSS, JavaScript, and images are copied over.

// What about the obj/ folder?
// While the bin/ folder contains your finalized deployment-ready output, the build also relies on an obj/ folder. This acts as a temporary workspace containing:

// project.assets.json: Generated during the package restore phase to map NuGet dependencies.

// .nuget.g.props and .nuget.g.targets: Generated MSBuild scripts.
// Partial/Incremental build cache files: Used to make consecutive compiles faster.

#endregion






//? Hosting OneFlowAPI in IIS: step-by-step notes

// Terms. IIS has sites (own port or hostname) and applications (a sub-path under a site). For this project you create an application under the existing Default Web Site, not a new site. That gives http://localhost/OneFlowAPI, and the React app's path oneflowapi/api/... matches it (IIS ignores case). A separate-site option is covered at the end, with a caveat.

// What I verified on your machine and what I didn't. Steps 1-8 follow what we did and saw here. The IIS feature installation in Part A is general Windows/IIS knowledge, so double-check it on a fresh machine.

//# Part A: One-time machine prerequisites
// You need administrator rights on the PC for all of these.

//# IIS is installed.
// Open Start → "Turn Windows features on or off".
// Tick Internet Information Services → Web Management Tools → IIS Management Console. Click OK and restart if asked.
// Check: open http://localhost/ in a browser. You should see the IIS welcome page.
// .NET 8 Hosting Bundle is installed.
// Download "ASP.NET Core Hosting Bundle" for .NET 8 from dotnet.microsoft.com and run it.
// Install it after IIS. If you install it first, run the installer again with "Repair".
// Restart IIS in an admin terminal: net stop was /y then net start w3svc.
// Check: the file C:\Program Files\IIS\Asp.Net Core Module\V2\aspnetcorev2.dll exists. On your machine it does.
// .NET SDK for building. You have SDK 9, which builds net8.0 projects.
// Network access. The VPN (or office network) must be connected so the SQL Server is reachable.


//# Part B: Create the app pool
// An app pool is the worker process IIS runs your app in.

// Press Start, type inetmgr, right-click Internet Information Services (IIS) Manager and choose Run as administrator.
// In the left tree click Application Pools. Click Add Application Pool… on the right.
// Fill in:
// Name: OneFlowAPI
// .NET CLR version: No Managed Code. This is required: ASP.NET Core runs its own runtime.
// Managed pipeline mode: Integrated.
// Click OK.

//# Part C: Create the application under Default Web Site
// In the left tree expand Sites, right-click Default Web Site, and choose Add Application….
// Fill in:
// Alias: OneFlowAPI
// Application pool: click Select… and choose OneFlowAPI
// Physical path: C:\Users\IndrjitKumar\EmpyraWork\.Net\OneFlowAPI
// Click OK. The app now appears under Default Web Site in the tree.
// The same thing from an admin shell:
// $ac = "$env:windir\System32\inetsrv\appcmd.exe"
// & $ac add apppool /name:OneFlowAPI /managedRuntimeVersion:""
// & $ac add app /site.name:"Default Web Site" /path:/OneFlowAPI /physicalPath:"C:\Users\IndrjitKumar\EmpyraWork\.Net\OneFlowAPI" /applicationPool:OneFlowAPI


//# Part D: Give the pool permission to the folder
// In File Explorer right-click the OneFlowAPI folder → Properties → Security → Edit → Add.
// Click Locations…, choose your computer name (not the domain), then type IIS AppPool\OneFlowAPI and click Check Names. If the name isn't found, it's almost always the wrong Location.
// Tick Modify, apply, and confirm. The app needs write access for logs.
// If you later see access-denied errors, also grant Read & execute on the parent folders up to your user folder. We didn't confirm that this is needed on your machine.


//# Part E: Unlock IIS config sections
// The repo's web.config sets handlers and modules, and IIS can lock those by default.

// In the same admin shell run:

// $ac = "$env:windir\System32\inetsrv\appcmd.exe"
// & $ac unlock config -section:system.webServer/modules
// & $ac unlock config -section:system.webServer/handlers
// Or in IIS Manager: click the machine name → Configuration Editor → choose the section system.webServer/modules → Unlock Section on the right. Repeat for handlers.


//# Part F: Database connection (VPN on)
// Edit the connection string in both places, pointing at the same working database:
// ConnectionStrings:DefaultConnection in appsettings.json.
// OneFlow.DataAccess.Properties.Settings.OneFlowDBConnectionString in web.config.
// Don't commit those edits (they contain credentials).


//# Part G: Build
// web.config runs bin\Debug\net8.0\OneFlowAPI.exe, so the build must be a Debug one:


// cd C:\Users\IndrjitKumar\EmpyraWork\.Net\OneFlowAPI
// dotnet build OneFlowAPI.csproj -c Debug
// In VS Code with the workspace file: Ctrl+Shift+B.

//# Part H: Test
// Open http://localhost/OneFlowAPI/swagger. The first load is slow (cold start). A Swagger page means success.
// Check the lowercase path the frontend uses: http://localhost/oneflowapi/swagger/v1/swagger.json should return JSON.
// Frontend: base URL set to http://localhost/ in helper.js, run npm start, then watch the browser's Network tab.
// Restarting the app
// After changing appsettings.json or web.config, the app restarts by itself. To force one without editing the file, in IIS Manager open Application Pools, right-click OneFlowAPI and choose Recycle.
// In-process startup failures are cached, so fix the cause and then recycle.
// After code changes, rebuild.



//# Errors and what they mean
//# Error	Cause	Fix
// 500.19, code 0x80070021: "section cannot be used at this path… locked"	IIS locks modules or handlers	Part E
// 500.19, code 0x80070005	The pool can't read web.config or the folder	Part D
// 500.19 about a missing handler/module AspNetCoreModuleV2	Hosting Bundle missing or installed before IIS	Reinstall bundle with Repair, restart IIS
// 500.30 ANCM In-Process Start Failure	The app crashed during startup	Event Viewer → Windows Logs → Application; or run dotnet bin\Debug\net8.0\OneFlowAPI.dll from the project folder to see the exception
// 500.31 native dependencies not found	.NET 8 runtime missing	Install the Hosting Bundle
// "An error occurred while starting the application" + SqlException … error 40 / network name no longer available	DB host unreachable	Connect the VPN, test port 1433, recycle
// Cannot open database "…" requested by the login	Wrong database name or the login lacks access	Part F, with the right database from your team
// 503 Service Unavailable	App pool stopped (often after repeated crashes)	Start the pool in IIS Manager; fix the crash first
// 404 on /OneFlowAPI/…	App not created, or wrong alias or physical path	Parts C, G
// Build error "file is being used by another process" / MSB3027	IIS has the DLL locked	Stop or recycle the pool, or use the app_offline.htm task
// CORS error in the browser	Origin not allowed	Allowed origins are http://localhost:3000 and http://localhost (Start.cs:124)
// First request very slow after idle	Pool shuts down after 20 idle minutes	Normal. Optionally set the pool's Idle Time-out to 0


//# Caveats
// This points IIS at the source folder, a dev convenience. Production deploys use dotnet publish and a published folder.
// Release builds won't run: web.config references bin\Debug.
// web.config has ASPNETCORE_ENVIRONMENT=Development, so the app runs in Development mode.
// HTTPS: only an HTTP binding is assumed. If you add HTTPS, UseHttpsRedirection will start redirecting, which can interfere with CORS from http://localhost:3000.
// web.config in the repo contains a plaintext DB password. Don't paste it into chats, tickets or screenshots.
// Optional: a separate site instead
// IIS Manager → Sites → Add Website…, give it a name, a physical path, the OneFlowAPI pool, and a port such as 8081. 

// The URL becomes http://localhost:8081/. Caveat: the API is then at the site root (/api/...), but the frontend adds oneflowapi/, so calls wouldn't match unless you also add UsePathBase("/oneflowapi") in the backend. That's why the application under Default Web Site is the right choice here.
