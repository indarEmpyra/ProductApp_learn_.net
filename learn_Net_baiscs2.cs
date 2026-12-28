
//MARK: .Net layers
//? Layers in .Net Application

//# Controller Layer (API Endpoints)
// [ApiController]
// [Route("tasks")]
// public class TaskController : ControllerBase
// {
//     private readonly ITaskService _taskService;

//     public TaskController(ITaskService taskService)
//     {
//         _taskService = taskService;
//     }

//     [HttpGet]
//     [Authorize(Roles = "Admin,User")]
//     public async Task<IActionResult> GetTasks()
//     {
//         var tasks = await _taskService.GetTasks();
//         return Ok(tasks);
//     }
// }

//# Service Layer (Business Logic)
// public class TaskService : ITaskService
// {
//     private readonly ITaskRepository _repo;

//     public TaskService(ITaskRepository repo)
//     {
//         _repo = repo;
//     }

//     public async Task<List<Task>> GetTasks()
//     {
//         return await _repo.GetAll();
//     }
// }


//# Repository Layer (Data Access)
// public class TaskRepository : ITaskRepository
// {
//     private readonly AppDbContext _context;

//     public TaskRepository(AppDbContext context)
//     {
//         _context = context;
//     }

//     public async Task<List<Task>> GetAll()
//     {
//         return await _context.Tasks.ToListAsync();
//     }
// }

//# Entity (Database Model)
// public class Task
// {
//     public int Id { get; set; }
//     public string Title { get; set; }
//     public bool IsCompleted { get; set; }
// }


// Why.NET Uses Interfaces Everywhere

// You’ll notice:

// ITaskService
// ITaskRepository

// Example:

// ITaskService
// TaskService

// Why?

// Because Dependency Injection container uses interfaces.

//# But Modern .NET Has a Twist

// Many teams skip the repository layer when using Entity Framework.
// Instead they do:

// Controller
//    ↓
// Service
//    ↓
// DbContext

// Because EF already acts like a repository + unit of work.

// Example:

// public class TaskService
// {
//   private readonly AppDbContext _context;

//   public TaskService(AppDbContext context)
//   {
//     _context = context;
//   }

//   public async Task<List<Task>> GetTasks()
//   {
//     return await _context.Tasks.ToListAsync();
//   }
// }


//MARK: DTOs and Request/Response models
//? What is the use of DTOs and Request/Response object in .Net. How does DTO paly it's part in CQRS architecture pattern.

//DTOs (Data Transfer Objects) and Request/Response objects act as clean, secure boundaries between your API and your internal database models, while in CQRS (Command Query Responsibility Segregation), they strictly separate the data structures used to modify state from those used to read state.

//# 1.Why Use DTOs and Request/Response Objects in .NET?

// In .NET applications (such as ASP.NET Core Web APIs), you typically have Domain Entities (classes representing your database tables via EF Core). Exposing these entities directly to clients causes several problems that DTOs and Request/Response objects solve:
// • Security(Preventing Over - Posting & Data Leaks): If your User entity has a PasswordHash or IsAdmin property, returning the entity directly leaks sensitive data. Accepting it on an update endpoint lets malicious users overwrite IsAdmin = true. DTOs expose only what is safe.
// • Decoupling API Contracts from the Database: If you rename a column in your database entity, you don't want to break every mobile app or frontend consuming your API. DTOs keep your public API contract stable even as your internal database schema evolves.
// • Tailored Validation: A CreateUserRequest needs[Required] on a password field, whereas an UpdateUserRequest might make it optional. Putting validation attributes on separate Request objects avoids messy conditional logic on a single database model.
// • Payload Optimization: Entities often contain large navigation properties (e.g., an Order with 50 OrderItems and full Customer details). A DTO lets you flatten and trim the payload to send only what the UI screen actually needs.


// 
//$ Request/Response Objects vs. General DTOs

// While Request/Response objects are a specialized form of DTO, developers often distinguish them by layer:

// Concept	Where It Lives	Purpose
// Request / Response Objects	API / Presentation Layer	Represent the exact HTTP JSON payload coming into or going out of a specific controller endpoint (e.g., RegisterUserRequest).
// DTOs	Application / Service Layer	Carry data between internal application layers (e.g., passing UserDto from a service to a controller, or between microservices).


//# 2. How DTOs Fit Into the CQRS Pattern

// CQRS splits your application into two distinct paths: Commands (writes/mutations) and Queries (reads). Instead of sharing one bloated model for both reading and writing, DTOs split cleanly along these two paths:

// A. The Command Side (Writes)

// • Write DTOs / Command Objects: When a user wants to change data (e.g., place an order), the API accepts a PlaceOrderRequest and maps it to a Command (like PlaceOrderCommand).
// • Purpose: Commands are lightweight DTOs carrying only the intent and minimum input required to perform an action (e.g., CustomerId and a list of ProductIds + Quantities).
// • Return Value: Commands usually return nothing (void/Task), a simple acknowledgment, or just the newly created ID—not a full data object.

// B. The Query Side (Reads)

// • Read DTOs (ViewModels): When a user requests data, a Query (like GetOrderSummaryQuery) fetches data and projects it directly into a Read DTO (like OrderSummaryDto).
// • Purpose: Read DTOs are flat, denormalized structures shaped specifically for the UI. In EF Core, you project directly from the database into the Read DTO using .Select(...), bypassing heavy domain entities completely for maximum query speed.

//# 3. Quick .NET Code Example (CQRS + DTOs)

// csharp
// // 1. WRITE SIDE: Request -> Command DTO
// public record CreateProductRequest(string Name, decimal Price, int Stock);
// public record CreateProductCommand(string Name, decimal Price, int Stock); // Handled by CommandHandler

// // 2. READ SIDE: Query -> Read DTO
// public record ProductDetailsDto(int Id, string Name, string FormattedPrice, bool InStock);

// // In your Query Handler (EF Core projection directly to Read DTO)
// public async Task<ProductDetailsDto?> Handle(GetProductByIdQuery query)
// {
//     return await _dbContext.Products
//         .Where(p => p.Id == query.Id)
//         .Select(p => new ProductDetailsDto(
//             p.Id,
//             p.Name,
//             $"${p.Price:F2}",
//             p.Stock > 0
//         ))
//         .FirstOrDefaultAsync();
// }
// Use code with caution.
// Notice how CreateProductCommand contains raw input fields needed for business logic, while ProductDetailsDto transforms that data (FormattedPrice, InStock boolean) specifically for display.



//# 1. Why Have Both a DTO and a Response Model? (And When to Skip One)

// If a ProductDto from your Application layer has the exact same fields as a ProductResponse in your API layer, creating two identical classes is unnecessary boilerplate. In small-to-medium .NET APIs, developers simply return the ProductDto directly from the controller.
// You only separate them when the Application layer and the HTTP/API layer have different needs:

// Scenario	Application DTO (OrderDto)	API Response (OrderResponse)
// HTTP Metadata & Envelopes	Holds pure business data (Id, Total, Items).	Wraps the DTO with pagination info, HATEOAS links, or API versioning fields (Data, NextPageUrl, ApiVersion).
// Multiple Clients (Web vs. Mobile)	One shared UserDto returned by your core service.	WebUserResponse (full profile) vs. MobileUserResponse (stripped-down fields) mapped at the controller level.
// Format & Serialization	Uses clean C# types (DateTimeOffset, decimal, enums).	Formats fields specifically for JSON consumers (e.g., string currency "$19.99" or custom [JsonPropertyName] attributes) without polluting your core Application layer with web concerns.

// 1. Why Have Both a DTO and a Response Model? (And When to Skip One)Export to Sheets
// Rule of thumb: Start by returning your Read DTO directly as the HTTP response. Only introduce a separate Response class if you need to add HTTP-specific metadata, mask fields for a specific endpoint, or support different client formats.

//# 2. Does CQRS Exist to Avoid Business Logic Penetration on Reads?

// Yes—that is a core benefit. In a traditional layered architecture, reading data often forces you through the same heavy machinery designed for writing data:
// • The Traditional Problem: To display an order summary screen, a traditional service might load the full Order domain entity, hydrate all child OrderItems, run domain validation/invariant rules in constructors, and calculate properties in C# memory—even though you aren't changing anything.
// • How CQRS Solves It:
// 	• Write Side (Commands): Goes through full Domain Entities, aggregates, domain events, and strict business rules to protect data integrity.
// 	• Read Side (Queries): Completely bypasses the Domain Layer. A Query Handler talks straight to the database (e.g., via EF Core .AsNoTracking().Select(...) or raw SQL with Dapper) and projects columns directly into a flat Read DTO.

// Other Key Reasons Teams Use CQRS

// Beyond keeping reads fast and free of domain logic, CQRS also gives you:
// • Independent Scaling: Reads usually outnumber writes 100-to-1. CQRS lets you point Queries to a read-replica database or Redis cache while Commands hit the primary transactional database.
// • Tailored Data Models: You can write normalized relational data on the Command side (for consistency) while querying denormalized views or NoSQL documents on the Read side (for UI speed).


//? files and folders structure in .NET application
//
// In a modern .NET (ASP.NET Core) project, files and folders are organized around startup configuration, request handling, static assets, and your application code.

//$ Core Root Files

// • Program.cs: The entry point where you create the web app builder, register services in the dependency injection (DI) container, build the middleware pipeline, and start the app.
// • *.csproj: The MSBuild project file that tracks your target .NET framework version, NuGet package references, and build settings.
// • appsettings.json & appsettings.Development.json: JSON configuration files for app settings, connection strings, and logging—environment-specific files override the base appsettings.json.

//$ Common Project Folders

// • Properties/launchSettings.json: Local development launch profiles (URLs, ports, HTTPS settings, environment variables). Not used in production deployment.
// • wwwroot/: The web root for public static files like css/, js/, images, and fonts.
// • Controllers/ (MVC / Web API): Classes that handle incoming HTTP requests, call services or models, and return responses or views.
// • Models/ (MVC): Classes representing domain/data shapes or view models passed to the UI.
// • Views/ (MVC): Razor (.cshtml) templates, controller subfolders, _ViewStart.cshtml, _ViewImports.cshtml, and Shared/ layouts.
// • bin/ & obj/: Generated build output folders (bin holds compiled binaries/DLLs; obj holds intermediate compilation files). Usually excluded from Git via .gitignore.

//$ Larger App & Architecture Layouts

// • Layer-based: Groups code by technical role (Controllers/, Services/, Repositories/, Models/, DTOs/). Good for small-to-medium apps, though a single feature can span several folders.
// • Feature / Vertical Slice (Features/): Groups everything for one user action or feature together (e.g., Features/Orders/PlaceOrder/ with endpoint, command/handler, validator, and DTOs).
// • Multi-project / Clean Architecture: Splits a .sln solution into separate projects such as *.Web (or *.Api), *.Application, *.Domain, *.Infrastructure, and *.Tests.


//$ For published/deployed apps, the output directory shifts to compiled assemblies (*.dll), *.deps.json, *.runtimeconfig.json, static assets, and views/pages (if not precompiled).


//? Files and folders of the .NET build folder

// A .NET build mainly creates two folders—obj (for intermediate build files) and bin (for final compiled outputs)—organized under configuration and target framework subfolders like Debug/net10.0/ or Release/net10.0/.

//$ Main Folders Created During a Build

// • obj/ (Intermediate output): Holds temporary compilation artifacts, generated code (like AssemblyInfo files), NuGet asset caches, and incremental build state. You generally don't deploy this folder.
// • bin/ (Final output): Holds the compiled binaries, runtime metadata, and copied content files ready to run.
// • Configuration & TFM subfolders: Inside bin and obj, you'll typically see paths like Debug/net10.0/ or Release/net10.0/ (plus a Runtime Identifier folder if you build for a specific OS/architecture).

//$ Key Files in the Build Output (bin/...)

// • <ProjectName>.dll (and <ProjectName>.exe on Windows): Your compiled application or library assembly.
// • <ProjectName>.pdb: Program database symbol file used for debugging and stack trace line numbers.
// • <ProjectName>.deps.json: Lists dependencies and version details needed to resolve packages and libraries at runtime.
// • <ProjectName>.runtimeconfig.json: Tells the .NET runtime which shared framework version and runtime options to use.
// • Referenced DLLs & content files: Assemblies from referenced projects/packages and any project files set to copy to the output folder.
// You can customize where these folders go using MSBuild properties like BaseOutputPath, BaseIntermediateOutputPath, or OutputPath in your .csproj or Directory.Build.props.



//? How to implement CORS in .NET 6 or .NET 7?
// Add builder.Services.AddCors() before builder.Build(). Inside this method, define your specific origin requirements.

// Step 1: Register the CORS Service
// var builder = WebApplication.CreateBuilder(args);

// // Define a policy name string
// var myAllowSpecificOrigins = "_myAllowSpecificOrigins";

// // Add CORS services to the container
// builder.Services.AddCors(options =>
// {
//     options.AddPolicy(name: myAllowSpecificOrigins,
//                       policy =>
//                       {
//                           policy.WithOrigins("https://localhost:3000", "https://example.com")
//                                 .AllowAnyHeader()
//                                 .AllowAnyMethod();
//                       });
// });

// builder.Services.AddControllers();


// Step 2: Enable the CORS Middleware
// // Apply CORS policy here
// app.UseCors(myAllowSpecificOrigins);

//# Alternative Implementation Options

//$ Instead of hardcoding URLs, read your allowed domains dynamically from your appsettings.json configuration file:appsettings.jsonjson{
//   "Cors": {
//     "AllowedOrigins": [ "https://localhost:3000", "https://myfrontend.com" ]
//   }
// }

// var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string();

// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("ConfigAppCors", policy =>
//     {
//         policy.WithOrigins(allowedOrigins)
//               .AllowAnyHeader()
//               .AllowAnyMethod();
//     });
// });

// app.UseCors("ConfigAppCors");


//$ . Attribute-Based Routing (Controller Level)
// If you want to define a policy but only enforce it on specific endpoints, you can leave app.UseCors() out of the global middleware and use the [EnableCors] attribute instead
// using Microsoft.AspNetCore.Cors;

// [ApiController]
// [Route("[controller]")]
// [EnableCors("_myAllowSpecificOrigins")] // Applies to all actions in this controller
// public class WeatherForecastController : ControllerBase
// {
//     [HttpGet]
//     public IEnumerable<WeatherForecast> Get() => ...
// }


//? Conventions:
// 1. Class names should be in PascalCase (e.g., TaskService, ITaskRepository).
// 2. Method names should also be in PascalCase (e.g., GetTasks, AddTask).
// 3. Interface names should start with "I" followed by PascalCase (e.g., ITaskService, ITaskRepository).
// 4. Private fields should be in camelCase and prefixed with an underscore (e.g., _taskService, _repo).
// 5. Constants should be in PascalCase (e.g., MaxItems, DefaultTimeout).
// 6. Use meaningful names for variables, methods, and classes to improve code readability.
// 7. Use singular names for classes that represent a single entity (e.g., Task, User) and plural names for collections (e.g., Tasks, Users). 
// 8. Use verb-noun pairs for method names to indicate the action being performed (e.g., GetTasks, AddTask).
// 9. Use namespaces to organize code into logical groups (e.g., MyApp.Services, MyApp.Repositories).

//? Model Conventions:
// 1. Use PascalCase for property names (e.g., FirstName, LastName).
// 2. Use singular names for classes that represent a single entity (e.g., Task, User) and plural names for collections (e.g., Tasks, Users).
// 3. Use data annotations to specify validation rules and constraints (e.g., [Required], [StringLength(100)]).
// 4. Use nullable reference types to indicate whether a property can be null or not (e.g., string? Nickname).
// 5. Use appropriate data types for properties based on the data they represent (e.g., int for whole numbers, DateTime for dates).
// 6. Use navigation properties to represent relationships between entities (e.g., public ICollection<Task> Tasks { get; set; }).
// 7. Use foreign key properties to represent relationships between entities (e.g., public int UserId { get; set; }).
// 8. Use [Key] attribute to specify the primary key of an entity (e.g., [Key] public int Id { get; set; }).
// 9. Use [Table] attribute to specify the database table name for an entity (e.g., [Table("Tasks")]).
// 10. Use [Column] attribute to specify the database column name for a property (e.g., [Column("TaskTitle")] public string Title { get; set; }). 
// 11. Use [NotMapped] attribute to specify that a property should not be mapped to a database column (e.g., [NotMapped] public string FullName { get; set; }).
// 12. Use [ForeignKey] attribute to specify the foreign key relationship between entities (e.g., [ForeignKey("UserId")] public User User { get; set; }).
// 13. Use [InverseProperty] attribute to specify the inverse navigation property for a relationship (e.g., [InverseProperty("Tasks")] public User User { get; set; }).
// 14. Use [Required] attribute to specify that a property is required and cannot be null (e.g., [Required] public string Title { get; set; }).
// 15. Use [StringLength] attribute to specify the maximum length of a string property (e.g., [StringLength(100)] public string Title { get; set; }).
// 16. Use [Range] attribute to specify the valid range of values for a numeric property (e.g., [Range(1, 100)] public int Priority { get; set; }).
// 17. Use [DataType] attribute to specify the data type of a property (e.g., [DataType(DataType.EmailAddress)] public string Email { get; set; }).
// 18. Use [Display] attribute to specify the display name and format for a property (e.g., [Display(Name = "Task Title")] public string Title { get; set; }).  
// 19. Use [Timestamp] attribute to specify a property that should be used for concurrency checking (e.g., [Timestamp] public byte[] RowVersion { get; set; }).
// 20. Use [ConcurrencyCheck] attribute to specify a property that should be used for concurrency checking (e.g., [ConcurrencyCheck] public int Version { get; set; }).
// 21. Use [Index] attribute to specify that a property should be indexed in the database (e.g., [Index] public string Title { get; set; }).
// 22. Use [Unique] attribute to specify that a property should have a unique constraint in the database (e.g., [Unique] public string Email { get; set; }).
// 23. Use [DefaultValue] attribute to specify the default value for a property (e.g., [DefaultValue(0)] public int Priority { get; set; }).
// 24. Use[JsonIgnore] attribute to specify that a property should be ignored during JSON serialization (e.g., [JsonIgnore] public string Password { get; set; })
// 25. Use [JsonProperty] attribute to specify the JSON property name for a property (e.g., [JsonProperty("task_title")] public string Title { get; set; }).
// 

// NOTE: Very Important

//? What's the MediatR + CQRS?
// MediatR is a library that implements the Mediator pattern, which allows for decoupling of request handling and 
// response processing in an application. It provides a way to send requests and receive responses without having 
// to know the details of how the requests are handled. MediatR is often used 
// in conjunction with the CQRS (Command Query Responsibility Segregation) pattern, which separates read and 
// write operations into different models.

// CQRS is a design pattern that separates the read and write operations of an application into different models. 
// It allows for better scalability and performance by optimizing the read and write operations separately. 
// CQRS is often used in applications that have complex business logic or require high performance, 
// as it allows for more efficient handling of read and write operations. While MediatR can be used to 
// implement the Mediator pattern in a CQRS architecture, it is not a requirement for using CQRS.


//? Controller -> Service Interface -> Service Implementation -> Repository Interface -> Repository Implementation -> DbContext 
//? Vs 
//? MediatR + CQRS pattern

// CQRS (Command Query Responsibility Segregation) is a design pattern that separates 
// the read and write operations of an application into different models. 

// MediatR is a library that implements the Mediator pattern, 
// which allows for decoupling of request handling and response processing in an application. 

// Nuget Package: MediatR
// MediatR is often used in conjunction with the CQRS pattern, as it provides a way to send requests and receive 
// responses without having to know the details of how the requests are handled.  

// In a traditional architecture, the flow of data and control is typically as follows:
// Controller -> Service Interface -> Service Implementation -> Repository Interface -> Repository Implementation -> DbContext
// In a CQRS architecture using MediatR, the flow of data and control is typically as follows:
// Controller -> MediatR -> Command/Query Handler -> Repository Interface -> Repository Implementation -> DbContext

// The main difference between the two architectures is that in a traditional architecture, the controller 
// directly calls the service interface,  
// which then calls the service implementation and repository interface. In a CQRS architecture using MediatR, 
// the controller sends a command or query to MediatR,
// which then invokes the appropriate command or query handler to handle the request. 
// This allows for better separation of concerns and more flexible handling of requests,
// as the command or query handlers can be implemented independently of the controller and service layers. 
// Additionally, CQRS allows for better scalability and performance by separating read and write operations 
// into different models, while a traditional architecture may not provide the same level of optimization 
// for read and write operations.

// In summary, while both architectures can be used to build applications, a CQRS architecture using 
// MediatR provides better separation of concerns and more flexible handling of requests, while a traditional 
// architecture may be simpler to implement but may not provide the same level of optimization for read and write operations.  
// 

//? Which approach is better, traditional architecture or CQRS architecture using MediatR?
// The choice between a traditional architecture and a CQRS architecture using MediatR depends on the
// specific requirements and complexity of the application being built.
// A traditional architecture may be simpler to implement and may be sufficient for applications with
// straightforward business logic and low scalability requirements. It can be easier to understand and maintain, especially for smaller teams or projects with limited resources. However, it may not provide the same level of 
// optimization for read and write operations,  
// On the other hand, a CQRS architecture using MediatR may be more suitable for applications with complex business logic, 
// high scalability requirements, or the need for optimized read and write operations.
// 


//# CQRS (Command Query Responsibility Segregation) 
// is a higher-level architectural pattern. It splits the conceptual model of your application into two distinct parts:
// Commands: Data mutations (Create, Update, Delete).
// Queries: Data reads (Select, Fetch).Here is a breakdown of what CQRS actually entails, how it differs from simple handler organization, and why it matters

// The Real Difference:
// Your Description (In-Process Messaging): Separating requests (interfaces/DTOs) from handlers (implementations) decouples your application layers. You can do this while still using the exact same database, tables, and ORM models for both reading and writing.
// CQRS (Architectural Segregation): CQRS means the code path, business logic, and potentially the data storage for reading data are entirely separate from writing data.


//# Levels of CQRS Implementation

// CQRS is a spectrum. You can implement it at different levels of complexity:

// 1.Logical Separation(Single Database)
// Write Side: Uses a heavy ORM (like Entity Framework or Hibernate) to handle complex business rules, validation, and database transactions.
// Read Side: Bypasses the heavy ORM entirely. It uses lightweight SQL queries (like Dapper) or views to fetch raw data directly into DTOs for maximum speed.

// 2.Physical Separation(Dual Databases)
// Write Database: A relational database optimized for fast updates and data integrity (normalized structure).
// Read Database: A NoSQL database or cache optimized for lightning-fast search and retrieval (denormalized structure).
// Synchronization: An event-driven mechanism (like Kafka or RabbitMQ) updates the read database whenever a command alters the write database (Eventual Consistency).⚖️ 

// Why Use CQRS?
// Optimized Performance: Read operations usually outnumber write operations 10:1.You can scale your read database independently.
// Simplified Security: It is easier to ensure that only authorized commands can mutate state, while read endpoints remain isolated.
// Schema Flexibility: The UI often requires data formatted differently than how it is stored. The read model can match the UI exactly.

//# I thought controller-service-repository was the standard way to build .NET applications. Why is CQRS becoming more popular?
// While the controller-service-repository pattern has been a standard way to build .NET applications,
// CQRS is becoming more popular due to its ability to provide better separation of concerns, scalability, 
// and performance optimization for read and write operations.  
// CQRS allows for more flexible handling of requests, as the command and query handlers can be implemented 
// independently of the controller and service layers. 
// 

//# is there any other way which industry is using to build .NET applications?
// Yes, there are other architectural patterns and approaches that the industry is using to build .NET
// applications, depending on the specific requirements and complexity of the application being built. Some of these approaches include:
// 1. Clean Architecture: This approach emphasizes separation of concerns and the use of interfaces to decouple the different 
// layers of the application. It promotes a clear separation between the domain, application, and infrastructure layers, 
// allowing for better maintainability and testability.
// 2. Hexagonal Architecture (Ports and Adapters): This approach focuses on creating a
// flexible and modular architecture by defining clear boundaries between the core domain logic and the external 
// systems (e.g., databases, APIs). It allows for easier testing and integration with different external systems. 
// 3. Microservices Architecture: This approach involves breaking down the application into smaller, independent 
// services that can be developed, deployed, and scaled independently. Each service is responsible for a specific 
// business capability and communicates with other services through APIs or messaging systems. 
// This approach allows for better scalability, fault isolation, and flexibility in technology choices.  
// 

//? How to implement CQRS in .NET using MediatR?
// To implement CQRS in .NET using MediatR, you can follow these steps:
// 1. Install the MediatR NuGet package:
//    Install-Package MediatR

// How to install MediatR in .NET 6 or .NET 7?
// You can install MediatR in .NET 6 or .NET 7 using the NuGet Package Manager or the .NET CLI. Here are the steps for both methods:
// NuGet Package Manager:
// Install-Package MediatR
// .NET CLI:
// dotnet add package MediatR

// 2. Define your command and query classes:
// public class CreateProductCommand : IRequest<Product> { 
// Properties for the product to be created
// int Id { get; set; }
//  }
// public class GetProductByIdQuery : IRequest<Product> { 
// Properties for the product ID
// int Id { get; set; }

//  }

// 3. Implement the command and query handlers:
// public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Product> { ... }
// public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, Product> { ... }

// 4. Register MediatR in the Startup.cs or Program.cs:
// services.AddMediatR(typeof(Startup).Assembly);

// 5. Use MediatR in your controller:
// public class ProductsController : ControllerBase
// {
//     private readonly IMediator _mediator;
//     public ProductsController(IMediator mediator)
//     {
//         _mediator = mediator;
//     }
//     public async Task<IActionResult> CreateProduct(CreateProductCommand command)
//     {
//         var result = await _mediator.Send(command);
//         return Ok(result);
//     }
// }
