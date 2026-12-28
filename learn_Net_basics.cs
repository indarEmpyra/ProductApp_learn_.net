
//? HOW .NET WORKS - from "dotnet run" to the response
//
// Every example uses THIS project (ProductApp, net9.0, Web API + EF Core + SQL Server).
//
// CONTENTS
//   1.  The big picture: what is .NET?
//   2.  The project file (.csproj)
//   3.  Restore: how dependencies are pulled
//   4.  Build: how code is compiled into assemblies
//   5.  Run: how the app starts
//   6.  Program.cs, step by step
//   7.  Configuration
//   8.  Dependency Injection (DI)
//   9.  Middleware: the pipeline
//   10. What happens when a request comes
//   11. async / await and threads
//   12. Concurrency vs parallelism, thousands of requests
//   13. Thread safety and race conditions
//   14. Database: DbContext, connections, pooling
//   15. Multiple database connections
//   16. Memory and Garbage Collection
//   17. Errors, logging, background work, outgoing HTTP
//   18. Publish and hosting
//   19. Notes on this project
//   20. The whole story on one page



//? 1. THE BIG PICTURE: WHAT IS .NET?

//# The pieces
//   C#            -> the language you write
//   Roslyn        -> the C# compiler
//   IL            -> Intermediate Language, the compiler output (not machine code yet)
//   CLR (CoreCLR) -> the runtime that executes your app (memory, threads, exceptions, types)
//   JIT           -> part of the CLR, turns IL into machine code while the app runs
//   BCL           -> base class library (List, Task, File, HttpClient ...)
//   ASP.NET Core  -> web framework on top of .NET (Kestrel, middleware, controllers)
//   EF Core       -> ORM, turns C# queries into SQL
//   SDK           -> tools to BUILD (dotnet CLI, compiler, NuGet)
//   Runtime       -> only what is needed to RUN
//
//# The journey of your code
//
//   .cs files
//      |  compile (Roslyn)                       <- build time
//      v
//   ProductApp.dll  (IL + metadata)
//      |  load (CLR)                             <- run time
//      v
//   JIT compiles each method on first call
//      v
//   machine code for THIS CPU
//
// Why two steps? The same DLL can run on Windows, Linux or Mac, x64 or ARM.
// The JIT knows the real CPU, so it can optimise for it.



//? 2. THE PROJECT FILE (.csproj)
//
// ProductApp.csproj is the recipe for your app.
//
//   <Project Sdk="Microsoft.NET.Sdk.Web">      -> "this is a web app" (brings in ASP.NET Core)
//   <TargetFramework>net9.0</TargetFramework>  -> which .NET it runs on
//   <Nullable>enable</Nullable>                -> compiler warns about possible nulls
//   <ImplicitUsings>enable</ImplicitUsings>    -> common "using" lines are added for you
//   <PackageReference .../>                    -> libraries you depend on
//
// Every .cs file in the folder is compiled automatically. You do not list them.
// (This file is compiled too. It is only comments, so it adds nothing to the DLL.)
//
//# Solution (.sln)
// A solution is just a list of projects that are opened and built together.
//
//# global.json (optional)
// Pins which SDK builds the project. Without it, the newest installed SDK is used.
//
//# Project reference vs package reference
//   <ProjectReference> -> source code in your own solution
//   <PackageReference> -> a ready-made DLL from NuGet



//? 3. RESTORE: HOW DEPENDENCIES ARE PULLED
//
//   dotnet restore        (also runs automatically inside dotnet build / dotnet run)
//
//# What happens
//   1. NuGet reads the <PackageReference> lines in the .csproj
//   2. Looks in the local cache:  %userprofile%\.nuget\packages
//   3. If missing, downloads from the feed (nuget.org or your company feed, see nuget.config)
//   4. Reads what EACH package depends on, and pulls those too (transitive dependencies)
//   5. Picks ONE version of every package
//   6. Writes obj\project.assets.json  (the full resolved dependency tree)
//
//# Example
//   You reference:   Microsoft.EntityFrameworkCore.SqlServer
//   It brings in:      Microsoft.EntityFrameworkCore.Relational
//                        Microsoft.EntityFrameworkCore
//                      Microsoft.Data.SqlClient
//                        ... and more
//
//# Version conflicts
//   - Your direct reference wins over a transitive one (it is "nearer").
//   - If two packages ask for different versions, NuGet picks one that satisfies both.
//   - A downgrade shows warning/error NU1605.
//   - Version="9.*" means "latest 9.x". Handy, but two builds on different days may differ.
//     Prefer exact versions.
//
//# Useful commands
//   dotnet add package <Name>
//   dotnet remove package <Name>
//   dotnet list package --include-transitive
//   dotnet list package --vulnerable
//
// PrivateAssets="all" (used on the EF tools packages) means:
// "I need this to develop, do not pass it on to projects that reference me."



//? 4. BUILD: HOW CODE IS COMPILED AND ASSEMBLIES ARE CREATED
//
//   dotnet build
//
//# Steps (run by MSBuild)
//   1. Restore (section 3)
//   2. Generate helper files in obj\ (implicit usings, assembly info)
//   3. Roslyn compiles ALL .cs files of the project together into ONE assembly
//      (file order does not matter, classes can use each other freely)
//   4. Source generators and analyzers run as part of compilation
//   5. Copy the DLLs you need into bin\
//
//# What is an assembly?
// A .dll (or .exe) that contains:
//   - IL code            (your methods)
//   - Metadata           (every type, method, property, attribute)
//   - Manifest           (name, version, which other assemblies it needs)
//   - Embedded resources (optional)
//
// Metadata is why REFLECTION works: at run time .NET can ask
// "which classes have [ApiController]?" and that is how controllers are found.
//
//# One project = one assembly
//   Namespace  -> a name for grouping code (logical)
//   Assembly   -> a file on disk (physical)
// They are not the same thing.
//
//# What you find in bin\Debug\net9.0\
//   ProductApp.dll                 -> your compiled code
//   ProductApp.exe                 -> small launcher ("apphost") that starts the DLL
//   ProductApp.pdb                 -> debug symbols (line numbers in stack traces, breakpoints)
//   ProductApp.deps.json           -> list of every DLL the app needs and where it comes from
//   ProductApp.runtimeconfig.json  -> which .NET runtime to use
//   appsettings*.json              -> copied config
//   Microsoft.EntityFrameworkCore.dll ... -> your package DLLs
//
//# obj\ vs bin\
//   obj\  -> temporary working files of the build
//   bin\  -> the finished output
// Both are safe to delete. Build creates them again.
//
//# Debug vs Release
//   Debug   -> little optimisation, easy to debug
//   Release -> optimised, use for production     (dotnet build -c Release)
//
//# See it yourself
//   Open ProductApp.dll in ILSpy (free) to view the IL and metadata.



//? 5. RUN: HOW THE APP STARTS
//
//   dotnet run               -> build, then start (for development)
//   dotnet ProductApp.dll    -> start an already built app (typical on a server)
//
// NOTE: "dotnet run" also reads Properties\launchSettings.json (URLs, environment).
// That file is NOT used in production.
//
//# The startup chain
//
//   dotnet (or ProductApp.exe)
//     |
//     v
//   hostfxr       reads runtimeconfig.json and picks the runtime version
//     |
//     v
//   hostpolicy    reads deps.json and builds the list of DLL locations
//     |
//     v
//   CoreCLR       the runtime starts: GC, thread pool, type system
//     |
//     v
//   loads ProductApp.dll
//     |
//     v
//   calls Main()  -> which is your Program.cs
//
//# Where is Main()?
// Program.cs uses "top-level statements". The compiler wraps them into a
// Program class with a Main method for you.
//
//# Shared frameworks
// A web app uses two frameworks installed on the machine:
//   Microsoft.NETCore.App       -> runtime + BCL
//   Microsoft.AspNetCore.App    -> Kestrel, MVC, DI, logging, config
//
//# Assemblies are loaded LAZILY
// A DLL is loaded only when code first needs a type from it.
// (The loader is called AssemblyLoadContext.)
//
//# JIT is lazy too
//   First call of a method  -> JIT compiles it (a bit slow)
//   Next calls              -> run the machine code directly (fast)
// That is why the first request after startup is slower ("cold start").
//
//   Tiered compilation -> compile quickly first, then re-optimise "hot" methods
//   ReadyToRun         -> pre-compile at publish time for faster startup
//   Native AOT         -> compile fully to machine code, no JIT.
//                         Fast start, but limited: MVC controllers are not supported.



//? 6. PROGRAM.CS, STEP BY STEP
//
// There are two phases. Remember this and most of ASP.NET becomes clear.
//
//   PHASE A: REGISTER  (before Build) -> "what exists"
//   PHASE B: CONFIGURE (after Build)  -> "what happens to a request"
//
//# Phase A
//   var builder = WebApplication.CreateBuilder(args);
//       loads configuration, sets up logging, prepares Kestrel,
//       creates an empty list of services (builder.Services)
//
//   builder.Services.AddDbContext<AppDbContext>(...);
//   builder.Services.AddControllers();
//   builder.Services.AddScoped<IUserService, UserService>();
//       these only WRITE DOWN recipes. No object is created yet.
//
//# The switch
//   var app = builder.Build();
//       creates the DI container from the recipes.
//       After this line you cannot register new services.
//       In Development it also checks for missing or wrong-lifetime dependencies.
//
//# Phase B
//   app.UseSwagger();          // add middleware (order matters)
//   app.UseHttpsRedirection();
//   app.UseStaticFiles();
//   app.UseAuthorization();
//   app.UseMiddleware<RequestLoggingMiddleware>();
//   app.MapControllers();      // build the route table from controller attributes
//
//# Start
//   app.Run();
//       builds the middleware pipeline (once),
//       starts hosted services,
//       Kestrel opens the ports and listens,
//       then blocks until the app is stopped (Ctrl+C / SIGTERM).
//
//# After startup, what is in memory?
//   - DI container (+ singletons as they are first used)
//   - Middleware pipeline
//   - Route table
//   - Configuration
//   - Kestrel, thread pool, GC
// No controller, no service, no DbContext yet.



//? 7. CONFIGURATION
//
// Loaded in this order. LATER ONES OVERRIDE earlier ones:
//
//   1. appsettings.json
//   2. appsettings.{Environment}.json
//   3. User secrets              (Development only)
//   4. Environment variables
//   5. Command line arguments
//
// Environment comes from ASPNETCORE_ENVIRONMENT (default: Production).
//
//# Reading config
//   builder.Configuration.GetConnectionString("DefaultConnection")
//   builder.Configuration["Logging:LogLevel:Default"]
//
// As an environment variable, use double underscore:
//   ConnectionStrings__DefaultConnection
//
//# Options pattern (typed settings)
//   builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("Smtp"));
//   public UserService(IOptions<SmtpSettings> options) { ... }
//
//   IOptions<T>          -> read once
//   IOptionsSnapshot<T>  -> re-read per request
//   IOptionsMonitor<T>   -> live changes, usable in singletons
//
//# Secrets
// Never commit passwords to git.
// Local: dotnet user-secrets.  Server: environment variables or a secret vault.



//? 8. DEPENDENCY INJECTION (DI)
//
// You do not write "new UserService(new AppDbContext(...))".
// You ASK for it in the constructor, and the container builds it.
//
//   public UserController(IUserService userService) { ... }
//
//# How the container builds an object
//   UserController needs IUserService
//       -> registered as UserService
//   UserService needs AppDbContext
//       -> registered by AddDbContext
//   AppDbContext needs DbContextOptions<AppDbContext>
//       -> also registered by AddDbContext
//
// It creates them bottom-up: options -> DbContext -> UserService -> UserController
//
//# Lifetimes
//   AddSingleton  -> one object for the whole app
//   AddScoped     -> one object per request
//   AddTransient  -> a new object every time it is asked for
//
//   Request A: [Controller A] [UserService A] [DbContext A]  \
//                                                             > share the singletons
//   Request B: [Controller B] [UserService B] [DbContext B]  /
//
//# The golden rule
// A long-living object must not hold a short-living one.
//   Singleton -> Scoped    WRONG (the scoped object never dies: "captive dependency")
//   Scoped    -> Singleton OK
//
// If a singleton needs a scoped service, it creates its own scope:
//
//   using var scope = _scopeFactory.CreateScope();
//   var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
//
//# Disposal
// When the request ends, the scope ends, and the container calls Dispose()
// on the IDisposable objects it created (the DbContext, for example).
// Objects without Dispose are simply collected later by the GC.
//
//# Why interfaces?
// The controller knows IUserService, not UserService.
// You can swap the class (or use a fake in tests) without touching the controller.
//
//# Several implementations of one interface
//   AddScoped<INotifier, EmailNotifier>();
//   AddScoped<INotifier, SmsNotifier>();
//     ask for INotifier               -> you get the LAST one (Sms)
//     ask for IEnumerable<INotifier>  -> you get both
//   Or name them with keyed services:
//   AddKeyedScoped<INotifier, EmailNotifier>("email");
//   public X([FromKeyedServices("email")] INotifier notifier)



//? 9. MIDDLEWARE: THE PIPELINE
//
// A middleware is one step every request passes through.
// Each step can: do work, call the next step, do work on the way back,
// or STOP the request (short-circuit).
//
//   request  -> [A] -> [B] -> [C] -> controller
//   response <- [A] <- [B] <- [C] <-
//
//# Your RequestLoggingMiddleware
//   public async Task InvokeAsync(HttpContext context)
//   {
//       Console.WriteLine("Incoming ...");    // on the way IN
//       await _next(context);                 // everything after me
//       Console.WriteLine("Outgoing ...");    // on the way OUT
//   }
//
//# When do middlewares get pulled in?
//   app.UseXxx()   -> only adds it to a list (startup)
//   app.Run()      -> chains the list into one delegate and creates each
//                     middleware object ONCE
//   each request   -> calls InvokeAsync on those same objects
//
// So a normal middleware behaves like a SINGLETON.
//   - Do not keep request data in its fields (all requests share them).
//   - Do not inject scoped services in the constructor.
//     Inject them in InvokeAsync instead:
//
//     public async Task InvokeAsync(HttpContext context, AppDbContext db) { ... }
//
// (Alternative: implement IMiddleware and register it in DI. Then it is
//  created per request according to its registered lifetime.)
//
//# Middleware the framework adds for you
//   - Routing at the start and endpoint execution at the end
//   - The developer exception page in Development
//   - Authentication/authorization, if their services are registered and you
//     did not add them yourself
//
//# Order matters
// Recommended order:
//   1. Exception handling      (outermost, so it catches everything below)
//   2. HTTPS redirection
//   3. Static files            (can answer and stop here)
//   4. Routing                 (decides WHICH endpoint)
//   5. CORS
//   6. Authentication          (WHO are you?)
//   7. Authorization           (are you ALLOWED?)
//   8. Your own middleware
//   9. Endpoint                (your controller)
//
//# Use, Run, Map
//   app.Use(async (ctx, next) => { await next(); });  // may continue
//   app.Run(async ctx => { });                        // ends the pipeline
//   app.Map("/health", branch => { });                // separate branch for a path



//? 10. WHAT HAPPENS WHEN A REQUEST COMES
//
// Example: GET /api/users/5   (the exact route comes from your [Route] attributes)
//
//   1.  DNS finds the server IP. TCP connection is made, then TLS (for https).
//       Connections are reused for many requests.
//   2.  Kestrel (the built-in web server) reads the bytes and parses HTTP.
//   3.  ASP.NET creates an HttpContext (Request, Response, User, Items).
//   4.  A DI SCOPE is created for this request.
//   5.  A thread-pool thread starts running the pipeline.
//   6.  Routing matches the URL + verb to a controller action.
//   7.  Middlewares run one after another (section 9).
//   8.  Authorization checks [Authorize] rules of the chosen endpoint.
//   9.  The controller is created; DI supplies its constructor arguments.
//   10. MVC filters run around the action:
//       authorization -> resource -> model binding -> action -> result
//   11. Model binding fills your method parameters from route, query, headers, body.
//       With [ApiController], invalid input returns 400 automatically.
//   12. Your action runs -> service -> DbContext -> SQL Server.
//   13. The result object is serialised to JSON (System.Text.Json).
//   14. The response travels back through the middleware in reverse order.
//   15. Kestrel sends the bytes.
//   16. The scope is disposed. The DbContext is disposed.
//
// NOTE: once the response has started being sent, you can no longer change
// the status code or headers.



//? 11. ASYNC / AWAIT AND THREADS
//
//# Thread pool
// .NET keeps a set of ready threads. A request borrows one, then gives it back.
// Creating a new thread per request would be far too expensive.
//
//# What await really does
//   var user = await _db.Users.FindAsync(id);
//
//   1. Thread sends the SQL over the network
//   2. The database has not answered yet, so the method PAUSES
//   3. The thread goes back to the pool and serves other requests
//   4. The database answers (the operating system signals it)
//   5. A pool thread (maybe a different one) continues after the await
//
// The compiler turns every async method into a small state machine that
// remembers where it stopped.
//
// async does NOT make one request faster.
// It lets the server handle MANY MORE requests with few threads.
//
//# Do and do not
//   DO      await all the way up
//   DO      use ...Async methods for database, files, HTTP
//   DO NOT  use .Result or .Wait()   -> blocks the thread
//   DO NOT  use async void           -> exceptions cannot be caught by the caller
//
//# Thread pool starvation
// If many requests block (.Result, Thread.Sleep, sync database calls), all
// threads are stuck waiting. The pool adds new ones only slowly, so requests
// queue up. Symptom: slow app while CPU is low.
//
//# CancellationToken
// If the client disconnects, stop working:
//   public async Task<IActionResult> Get(CancellationToken ct)
//       => Ok(await _db.Users.ToListAsync(ct));



//? 12. CONCURRENCY vs PARALLELISM, THOUSANDS OF REQUESTS
//
//   Concurrency -> many things IN PROGRESS at once (they take turns)
//   Parallelism -> many things RUNNING at the same instant (needs many CPU cores)
//
//   8 cores -> at most 8 threads execute at one instant,
//              yet thousands of requests can be in progress,
//              because most of them are just WAITING for the database.
//
//# Picture: a restaurant
//   requests = customers, threads = waiters, database = kitchen
//   A good waiter takes an order, gives it to the kitchen, and serves another
//   table. They do not stand at the kitchen door waiting.
//
//# What limits you (usually in this order)
//   1. Slow queries, missing indexes
//   2. Database connection pool (section 14)
//   3. Blocking code
//   4. CPU and memory
//
//# Parallel work inside ONE request
//   var a = _weatherClient.GetAsync();
//   var b = _priceClient.GetAsync();
//   await Task.WhenAll(a, b);            // both wait at the same time
//
//   DANGER: one DbContext cannot run two queries at once.
//   For parallel queries, use a separate DbContext for each (section 15).
//
//   CPU-heavy loop:  Parallel.ForEach(...)   (avoid in web requests, it takes
//                                             threads away from other requests)
//   Many async jobs: Parallel.ForEachAsync(items, new ParallelOptions
//                    { MaxDegreeOfParallelism = 5 }, ...)
//
//# Protecting the server
//   Rate limiting   -> builder.Services.AddRateLimiter(...)
//   Caching         -> IMemoryCache, Redis, output caching
//   Pagination      -> never return a whole table
//   Scale out       -> run several instances behind a load balancer.
//                      Keep them stateless: no user data in process memory.
//   Queues          -> do slow work later in the background



//? 13. THREAD SAFETY AND RACE CONDITIONS
//
// Scoped objects belong to one request, so they are normally safe.
// Danger starts with SHARED things: singletons, static fields, middleware fields.
//
//# The bug
//   private static int _count;
//   _count++;                       // read, add, write -> two threads can collide
//
//# The fixes
//   Interlocked.Increment(ref _count);     // single numbers
//   ConcurrentDictionary<K, V>             // shared dictionaries
//   lock (_gate) { ... }                   // short, synchronous sections
//   await _semaphore.WaitAsync();          // async sections (you cannot await inside lock)
//   try { ... } finally { _semaphore.Release(); }
//
// These work inside ONE process only. With several servers, rely on the
// database (or a distributed lock).
//
//# Two requests writing the same database row
// The database locks the row, so writes happen one after another.
// Without protection, the last writer wins and the first change is lost.
//
//   Optimistic concurrency:
//     [Timestamp]
//     public byte[] RowVersion { get; set; }
//   If the row changed since you read it, EF throws DbUpdateConcurrencyException.
//
//# The upsert race
//   Request A: does email exist? no
//   Request B: does email exist? no
//   Request A: insert
//   Request B: insert   -> duplicate!
//
//   "Check first, then insert" is NOT enough.
//   Add a UNIQUE INDEX in the database, and handle the DbUpdateException.
//     modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();



//? 14. DATABASE: DBCONTEXT, CONNECTIONS, POOLING
//
//# DbContext
// Your session with the database: runs queries, tracks changed objects,
// and saves them. Scoped. Not thread safe. Keep it short-lived.
//
//# From LINQ to SQL
//   var list = await _db.Users.Where(u => u.Id > 10).ToListAsync();
//
//   Where(...)     -> only builds an expression tree, nothing is sent
//   ToListAsync()  -> EF translates it to SQL, sends it, creates objects
//
// SaveChangesAsync() wraps all pending changes in ONE transaction.
//
//# Connection pooling
// Opening a database connection is expensive, so ADO.NET keeps a pool.
//
//   EF needs to query  -> borrows a connection from the pool
//   query finishes     -> returns it (it stays open inside the pool)
//
//   - Creating a DbContext does NOT open a connection.
//   - There is one pool per connection string (per process).
//   - SQL Server default: Max Pool Size = 100.
//   - If all are busy, the next request waits, then times out.
//
//   AddDbContextPool<AppDbContext>(...) is a different thing: it reuses
//   DbContext OBJECTS, not connections.
//
//# Good habits
//   AsNoTracking()         for read-only queries
//   Select(...)            fetch only the columns you need
//   Include(...)           avoid the "N+1 queries" problem
//   EnableRetryOnFailure() survive short network or cloud failures
//
//# Migrations (change the schema from your C# models)
//   dotnet ef migrations add <Name>
//   dotnet ef database update



//? 15. MULTIPLE DATABASE CONNECTIONS
//
//# Step 1: one connection string per database (appsettings.json)
//   "ConnectionStrings": {
//     "DefaultConnection": "...",
//     "ReportingConnection": "..."
//   }
//
//# Step 2: one DbContext class per database
//   public class ReportDbContext : DbContext
//   {
//       public ReportDbContext(DbContextOptions<ReportDbContext> options) : base(options) { }
//       public DbSet<SalesReport> SalesReports { get; set; }
//   }
//
// The generic type DbContextOptions<ReportDbContext> is important. It is how
// DI knows which settings belong to which context.
//
//# Step 3: register both
//   builder.Services.AddDbContext<AppDbContext>(o =>
//       o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
//
//   builder.Services.AddDbContext<ReportDbContext>(o =>
//       o.UseSqlServer(builder.Configuration.GetConnectionString("ReportingConnection")));
//
// Another database type works the same way, with its own provider package:
//   o.UseNpgsql(...)   // PostgreSQL
//   o.UseSqlite(...)   // SQLite
//
//# Step 4: inject what you need
//   public ReportService(AppDbContext app, ReportDbContext report) { ... }
//
//# Step 5: migrations, one context at a time
//   dotnet ef migrations add Init --context ReportDbContext --output-dir Migrations/Report
//   dotnet ef database update --context ReportDbContext
//
//# Read replica
// Same tables, two connection strings: write to the primary, read from the copy.
// A replica can be slightly behind.
//
//# Parallel queries: use a factory
//   builder.Services.AddDbContextFactory<ReportDbContext>(o => o.UseSqlServer(...));
//   // use this INSTEAD of AddDbContext for that context
//
//   await using var db1 = await _factory.CreateDbContextAsync();
//   await using var db2 = await _factory.CreateDbContextAsync();
//   var t1 = db1.SalesReports.CountAsync();
//   var t2 = db2.SalesReports.ToListAsync();
//   await Task.WhenAll(t1, t2);
//
//# One database per customer (multi-tenant)
// Choose the connection string per request:
//   builder.Services.AddDbContext<AppDbContext>((serviceProvider, o) =>
//   {
//       var tenant = serviceProvider.GetRequiredService<ITenantProvider>();
//       o.UseSqlServer(tenant.GetConnectionString());
//   });
// Take the tenant id from the logged-in user's verified token, never from a
// value the caller can freely type, or one customer can read another's data.
//
//# Transactions across two databases
// One SaveChanges cannot cover two databases. If the second save fails, the
// first one stays. Common solution: the "outbox pattern" - save the change and
// a message in the same database, then a background job applies it to the other.



//? 16. MEMORY AND GARBAGE COLLECTION
//
//   Stack -> local value types and method calls, freed when the method returns
//   Heap  -> objects (class instances), freed by the Garbage Collector (GC)
//
//   (A value type inside an object, or kept across an await, lives on the heap.)
//
//# Generations
//   Gen 0 -> new objects, collected often and cheaply
//   Gen 1 -> survived once
//   Gen 2 -> long living (singletons, caches), collected rarely
//   LOH   -> large objects (about 85 KB and more)
//
// Most request objects die in Gen 0. Web apps use "Server GC" by default.
//
//# GC does not replace Dispose
// Files, sockets, database connections must be released early:
//   using var stream = File.OpenRead(path);
//
//# Typical memory leaks in .NET
//   - a static or singleton list that only grows
//   - a cache with no expiry
//   - event handlers that are never removed



//? 17. ERRORS, LOGGING, BACKGROUND WORK, OUTGOING HTTP
//
//# Errors
// One global handler at the start of the pipeline
// (your own middleware, or app.UseExceptionHandler + IExceptionHandler).
// Log the full error. Send the client a safe message, not ex.Message.
//
//# Logging
//   public UserService(ILogger<UserService> logger)
//   logger.LogInformation("User {UserId} created", id);
// Use placeholders, not string concatenation. Do not log passwords or personal data.
//
//# Background work
//   public class CleanupJob : BackgroundService
//   {
//       protected override async Task ExecuteAsync(CancellationToken stoppingToken) { ... }
//   }
//   builder.Services.AddHostedService<CleanupJob>();
//
// It is a singleton: create a scope to use a DbContext (section 8).
// Do not fire-and-forget from a request (Task.Run without await): the scope is
// disposed and the work may be lost.
//
//# Calling other APIs
// Do not write "new HttpClient()" per request (it can run out of sockets).
//   builder.Services.AddHttpClient<WeatherClient>();
//
//# Health and shutdown
//   AddHealthChecks() + MapHealthChecks("/health") lets a load balancer check you.
//   On shutdown, Kestrel stops accepting and lets running requests finish.



//? 18. PUBLISH AND HOSTING
//
//   dotnet publish -c Release -o ./publish
//
// Publish = build + collect everything needed to run into one folder.
//
//   Framework-dependent -> small, server must have .NET installed (default)
//   Self-contained      -> carries the runtime with it, bigger
//                          dotnet publish -r linux-x64 --self-contained true
//
//# Where it runs
//   Kestrel alone              -> possible, simple
//   Behind Nginx (Linux)       -> Nginx forwards to Kestrel
//   IIS in-process (Windows)   -> app runs inside the IIS worker process,
//                                 IIS HTTP Server is used instead of Kestrel
//   Docker / Kubernetes / Azure App Service -> very common
//
// More detail: learn_Net_deployment.cs



//? 19. NOTES ON THIS PROJECT (as of when this was written)
//
//   - ExceptionMiddleware (Middleware/ExceptionHandlerMiddleWare.cs) is never
//     added in Program.cs, so it does not run. It also returns ex.Message to the
//     client, which can leak internal details.
//   - RequestAuthenticationMiddleware is not added either.
//   - UseAuthorization is present, but no authentication is configured.
//   - RequestLoggingMiddleware is after UseStaticFiles and UseAuthorization, so
//     requests stopped by those are not logged.



//? 20. THE WHOLE STORY ON ONE PAGE
//
//   WRITE      .cs files + .csproj
//   RESTORE    NuGet downloads packages        -> obj\project.assets.json
//   BUILD      Roslyn compiles to IL           -> bin\ProductApp.dll
//   START      host finds runtime -> CLR loads DLL -> Main (Program.cs)
//   REGISTER   builder.Services...             (recipes)
//   BUILD APP  DI container is created
//   CONFIGURE  app.Use... / app.Map...         (pipeline and routes)
//   RUN        Kestrel listens
//
//   For every request:
//     HttpContext + DI scope
//       -> middleware
//       -> routing
//       -> controller -> service -> DbContext -> pooled connection -> database
//       -> JSON
//       -> middleware (reverse)
//       -> response
//       -> dispose scope
//
//   Many requests at once: few threads, async/await gives threads back while
//   waiting, each request has its own objects, shared objects must be thread safe,
//   and the database is the referee for shared data.



//? CHECK YOURSELF
//   1. What is inside a .dll?                                   (section 4)
//   2. When is a controller created? A middleware?              (sections 8, 9)
//   3. Why must a singleton not hold a DbContext?               (section 8)
//   4. What does the thread do during an await?                 (section 11)
//   5. Two users register the same email at once. What saves you? (section 13)
//   6. How do you run two queries in parallel?                  (section 15)
