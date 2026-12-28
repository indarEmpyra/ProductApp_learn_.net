//? Entity Framework Core (EF Core) — Methods & How To Use Them
// A practical "which method do I call?" reference. Every example uses the entities that already exist in this
// project (Product, User, Role) and the same _context field you see in Services/Implementations/ProductService.cs
// and UserService.cs. Everything below is commented out on purpose — this is a notes file, not runnable code.
//
// Related notes:  learn_SQL_DTO_Models.cs (models, ModelBuilder, migrations, DTOs)
//                 Data/AppDbContext.cs (DbContext, DbSet, connection strings)
//                 Services/Implementations/UserService.cs (LINQ basics, deferred execution)


/*================================================================================================================*/
//? PART 0 — The big picture (read this first)
/*================================================================================================================*/

//? There is no Class.List() or Class.FindById() — so what do we call instead?
// In EF Core you never call methods on the entity class itself (Product.List() does not exist).
// You call methods on _context, which is your AppDbContext instance (injected into the service):
//
//     _context.Products.ToListAsync()          // "List"       -> SELECT * FROM Products
//     _context.Products.FindAsync(5)           // "FindById"   -> SELECT ... WHERE Id = 5
//     _context.Products.Add(p)                 // "Create"     -> INSERT
//     _context.Products.Remove(p)              // "Delete"     -> DELETE
//     _context.SaveChangesAsync()              // "Commit"     -> actually sends the INSERT/UPDATE/DELETE to SQL
//
// Reading it left to right:   _context  .  Products  .  ToListAsync()
//                             (the DB)     (the table)   (what to do with it)

//# The 3 places a method can live (this is the #1 thing that makes EF "click")
//
//   1. On the DbContext itself      -> _context.SaveChanges(), _context.Entry(x), _context.Database...
//                                      "Things about the whole session / unit of work"
//
//   2. On a DbSet<T> (the table)    -> _context.Products.Add(), .Remove(), .Find(), .AddRange(), .Update()
//                                      "Things you do to ONE table's rows (change them or find by key)"
//
//   3. On a query (IQueryable<T>)   -> .Where(), .OrderBy(), .Select(), .ToList(), .FirstOrDefault(), .Count()...
//                                      "Things that BUILD or RUN a query". A DbSet is itself a query, so you can
//                                      call these straight on _context.Products.
//                                      (LINQ methods come from System.Linq, the *Async versions and Include/
//                                      AsNoTracking come from Microsoft.EntityFrameworkCore — that's why both
//                                      usings are needed.)

//# The 2 kinds of query methods — "builders" vs "runners"  (deferred execution)
//   BUILDERS  -> add to the query, return another query, do NOT touch the database yet
//                Where, OrderBy, ThenBy, Select, Skip, Take, Include, AsNoTracking, Distinct, GroupBy
//   RUNNERS   -> actually send SQL to the database NOW and give you real data
//                ToList, ToArray, First*, Single*, Find, Count, Any, All, Sum, Min, Max, Average, ...
//
//   var query = _context.Products.Where(p => p.Price > 100);   // builder -> NO SQL yet
//   var list  = await query.ToListAsync();                      // runner  -> SQL runs HERE
//
// Nothing hits the database until a runner is called. Chain as many builders as you like first.

//# The 2 kinds of write methods — "mark" vs "save"
//   MARK  -> Add, AddRange, Remove, RemoveRange, Update, or just changing a property on a tracked entity.
//            This only records what you WANT to happen, in memory (the "change tracker"). No SQL yet.
//   SAVE  -> SaveChanges / SaveChangesAsync. Turns everything marked into INSERT/UPDATE/DELETE statements and
//            runs them in ONE transaction. Forget this call and NOTHING is written to the database.


/*================================================================================================================*/
//? PART 1 — The sample entities used in every example
/*================================================================================================================*/

// public class Product                      // table: Products
// {
//     public int Id { get; set; }           // primary key (auto-increment)
//     public required string Name { get; set; }
//     public required string Description { get; set; }
//     public decimal Price { get; set; }
//     public int Quantity { get; set; } = 0;
//     public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
// }
//
// public class User                         // table: Users
// {
//     public int Id { get; set; }
//     public string FirstName { get; set; }
//     public string LastName { get; set; }
//     public string Email { get; set; }
//     public bool IsActive { get; set; } = true;
//     public int RoleId { get; set; }       // foreign key
//     public Role Role { get; set; }        // navigation property -> the related Role row
// }
//
// // In every service:
// private readonly AppDbContext _context;   // _context.Products and _context.Users are the two DbSets


/*================================================================================================================*/
//? PART 2 — Cheat sheet: "I want to ... so I call ..."
/*================================================================================================================*/

// I WANT TO...                                   CALL THIS                                        RETURNS
// ---------------------------------------------  -----------------------------------------------  ----------------
// Get ALL rows                                   _context.Products.ToListAsync()                  List<Product>
// Get ONE row by primary key (Id)                _context.Products.FindAsync(id)                  Product? (null)
// Get ONE row by any condition                   _context.Products.FirstOrDefaultAsync(p => ...)  Product? (null)
// Get ONE row, must exist, else error            _context.Products.FirstAsync(p => ...)           Product (throws)
// Get ONE row, must be the ONLY match            _context.Products.SingleOrDefaultAsync(p => ...) Product? (null)
// Get SOME rows (filter)                         _context.Products.Where(p => ...).ToListAsync()  List<Product>
// Sort                                           .OrderBy(p => p.Name) / .OrderByDescending(...)  query
// Page (page 3, 10 per page)                     .OrderBy(...).Skip(20).Take(10)                  query
// Pick only some columns                         .Select(p => new { p.Id, p.Name })               query
// Does a matching row exist?                     _context.Products.AnyAsync(p => ...)             bool
// How many rows?                                 _context.Products.CountAsync()                   int
// Total / smallest / largest / average           .SumAsync(p => p.Price) / MinAsync / MaxAsync /  decimal
//                                                .AverageAsync(p => p.Price)
// Insert one row                                 _context.Products.Add(p)  + SaveChangesAsync()   the entity
// Insert many rows                               _context.Products.AddRange(list) + SaveChanges   -
// Update a row                                   load it, change properties, SaveChangesAsync()   int (rows)
// Delete a row                                   _context.Products.Remove(p) + SaveChangesAsync() int (rows)
// Load related data (user + role)                .Include(u => u.Role)                            query
// Read-only fast query                           .AsNoTracking()                                  query
// Update/delete many rows in ONE SQL             .ExecuteUpdateAsync(...) / .ExecuteDeleteAsync() int (rows)


/*================================================================================================================*/
//? PART 3 — READ ONE ROW: Find, FirstOrDefault, First, Single, SingleOrDefault
/*================================================================================================================*/

// All five return ONE entity. They differ in HOW they search and WHAT HAPPENS when 0 or 2+ rows match.

//? FindAsync(id) — "get by primary key"  (the closest thing to Class.FindById())
// var product = await _context.Products.FindAsync(id);
// - Only searches by the PRIMARY KEY (Id). You cannot pass a condition like p.Name == "x".
// - Checks the change tracker (in-memory cache) FIRST. If this exact row was already loaded in the current
//   request, it returns it with NO database call. Otherwise it runs: SELECT TOP(1) ... WHERE [Id] = @id
// - Returns null if not found (does not throw).
// - Composite keys: pass every part in key order -> Find(orderId, productId)
// - Cannot be combined with Include/Where/AsNoTracking (it's a DbSet method, not a query method).
// Used in: ProductService.GetProductByIdAsync, UserService.GetUserByIdAsync, Update and Delete methods.

//? FirstOrDefaultAsync(condition) — "first row that matches, or null"
// var p = await _context.Products.FirstOrDefaultAsync(p => p.Name == "I-Mac");
// - Any condition, any column.   SQL: SELECT TOP(1) ... WHERE Name = 'I-Mac'
// - No match -> returns null.  Several matches -> quietly returns the first one.
// - Always hits the database (does NOT use the tracker cache like Find).
// - Works with Include/AsNoTracking:
//   var u = await _context.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email);

//? FirstAsync(condition) — same as above but THROWS if nothing matches
// var p = await _context.Products.FirstAsync(p => p.Id == id);   // InvalidOperationException if no row
// Use when "not found" would be a bug you want to crash on. Otherwise prefer FirstOrDefault + null check.

//? SingleOrDefaultAsync(condition) — "I expect AT MOST one match"
// var u = await _context.Users.SingleOrDefaultAsync(u => u.Email == email);
// - 0 matches -> null.   1 match -> the row.   2+ matches -> THROWS (InvalidOperationException).
// - SQL: SELECT TOP(2) ...  (it fetches 2 rows just to detect the duplicate).
// - Use for columns that should be UNIQUE (Email, username). The throw is a useful alarm that data is bad.

//? SingleAsync(condition) — "exactly one match, no more, no less"
// - 0 matches -> THROWS.   2+ matches -> THROWS.   Rarely needed.

//# Side-by-side: what happens in each situation?
//
//   Method                0 rows match        1 row matches    2+ rows match
//   --------------------  ------------------  ---------------  ---------------------
//   Find(id)              null                the row          n/a (Id is unique)
//   FirstOrDefault(...)   null                the row          returns the FIRST one
//   First(...)            THROWS              the row          returns the FIRST one
//   SingleOrDefault(...)  null                the row          THROWS
//   Single(...)           THROWS              the row          THROWS

//# Which should I use?
//   Looking up by Id?                 -> FindAsync
//   By another column, may not exist? -> FirstOrDefaultAsync  (then check for null)
//   By a column that must be unique?  -> SingleOrDefaultAsync
//   Need Include() with it?           -> FirstOrDefaultAsync (Find can't Include)

//# "First" without OrderBy — be careful
// FirstOrDefault() on an unordered query picks "whichever row the database returns first", which is not
// guaranteed. When "first" must mean something (newest, cheapest), sort first:
// var newest = await _context.Products.OrderByDescending(p => p.CreatedDate).FirstOrDefaultAsync();


/*================================================================================================================*/
//? PART 4 — READ MANY ROWS: ToList, Where, OrderBy, Skip/Take, Select
/*================================================================================================================*/

//? ToListAsync() — "give me everything as a List<T>"  (the closest thing to Class.List())
// var all = await _context.Products.ToListAsync();                  // SELECT * FROM Products
// - It's a RUNNER: this is the moment the SQL executes.
// - ToArrayAsync() does the same but returns Product[] instead of List<Product>.
// - Careful on big tables: with no Where/Take it loads EVERY row into memory.

//? Where(condition) — filter rows  (the SQL WHERE)
// var cheap = await _context.Products.Where(p => p.Price < 50).ToListAsync();
// var active = await _context.Users.Where(u => u.IsActive && u.RoleId == 2).ToListAsync();   // AND
// var either = await _context.Users.Where(u => u.RoleId == 1 || u.RoleId == 2).ToListAsync(); // OR
// - Builder: nothing runs until ToList/First/etc.
// - You can chain Where several times; they combine with AND.
// - p => p.Price < 50 is a lambda: "for each product p, keep it if p.Price < 50". EF translates it to SQL.

//? OrderBy / OrderByDescending / ThenBy — sort  (the SQL ORDER BY)
// var sorted = await _context.Users
//     .OrderBy(u => u.LastName)          // A -> Z
//     .ThenBy(u => u.FirstName)          // tie-breaker when last names match
//     .ToListAsync();
// var priciest = await _context.Products.OrderByDescending(p => p.Price).ToListAsync();   // high -> low

//? Skip(n) and Take(n) — paging  (SQL OFFSET ... FETCH NEXT)
// int page = 3, pageSize = 10;
// var pageOfProducts = await _context.Products
//     .OrderBy(p => p.Id)                // ALWAYS order before paging, or pages can overlap/miss rows
//     .Skip((page - 1) * pageSize)       // skip the first 20
//     .Take(pageSize)                    // then take 10  -> rows 21-30
//     .ToListAsync();
// Take(5) alone = "top 5".

//? Select(...) — pick specific columns / reshape  (projection)
// var names = await _context.Products.Select(p => p.Name).ToListAsync();                 // List<string>
// var slim  = await _context.Products.Select(p => new { p.Id, p.Name }).ToListAsync();   // anonymous type
// var dtos  = await _context.Users.Select(u => new UserResponse { Id = u.Id, FirstName = u.FirstName }).ToListAsync();
// - SQL only selects those columns (SELECT Id, Name FROM ...) -> faster than loading whole entities.
// - This is how you return a DTO instead of the entity (see learn_SQL_DTO_Models.cs).

//? Distinct() — remove duplicates
// var roleIds = await _context.Users.Select(u => u.RoleId).Distinct().ToListAsync();     // SELECT DISTINCT RoleId

//? Contains — "is this value in my list?"  (SQL IN) / "does this text contain...?"  (SQL LIKE)
// var ids = new List<int> { 1, 4, 9 };
// var some = await _context.Products.Where(p => ids.Contains(p.Id)).ToListAsync();       // WHERE Id IN (1,4,9)
// var search = await _context.Products.Where(p => p.Name.Contains("mac")).ToListAsync(); // WHERE Name LIKE '%mac%'
// Other string helpers that translate to SQL: StartsWith (LIKE 'mac%'), EndsWith, == , .ToLower().

//# Putting it together — a typical "list with search, sort, paging"
// var results = await _context.Products
//     .Where(p => p.Name.Contains(search))
//     .OrderBy(p => p.Name)
//     .Skip((page - 1) * pageSize)
//     .Take(pageSize)
//     .Select(p => new { p.Id, p.Name, p.Price })
//     .AsNoTracking()
//     .ToListAsync();                    // ONE SQL query, all the work done in the database


/*================================================================================================================*/
//? PART 5 — CHECK / COUNT / TOTAL: Any, All, Count, Sum, Min, Max, Average, GroupBy
/*================================================================================================================*/

// All of these are RUNNERS that return a single value (bool / number), not rows.

//? AnyAsync(condition) — "does at least one match exist?"  -> bool
// bool emailTaken = await _context.Users.AnyAsync(u => u.Email == email);
// bool hasProducts = await _context.Products.AnyAsync();            // no condition = "is the table non-empty?"
// - SQL uses EXISTS, so it stops at the first match. MUCH cheaper than Count() > 0 or loading rows to check.
// - The standard way to check for duplicates before inserting.

//? AllAsync(condition) — "do ALL rows satisfy this?"  -> bool
// bool everyoneActive = await _context.Users.AllAsync(u => u.IsActive);

//? CountAsync(condition) — how many rows  -> int   (LongCountAsync -> long for huge tables)
// int total  = await _context.Products.CountAsync();
// int inStock = await _context.Products.CountAsync(p => p.Quantity > 0);       // SELECT COUNT(*) ... WHERE

//? SumAsync / MinAsync / MaxAsync / AverageAsync — math on one column
// decimal inventoryValue = await _context.Products.SumAsync(p => p.Price * p.Quantity);
// decimal cheapest = await _context.Products.MinAsync(p => p.Price);
// decimal priciest = await _context.Products.MaxAsync(p => p.Price);
// decimal avg      = await _context.Products.AverageAsync(p => p.Price);
// - Min/Max/Average on an EMPTY table: Min/Max throw, Average throws for non-nullable types.
//   Guard with AnyAsync, or cast to nullable:  .MaxAsync(p => (decimal?)p.Price)  -> null when empty.
//   (Sum on empty returns 0 — safe.)

//? GroupBy — "per role / per category" summaries  (SQL GROUP BY)
// var usersPerRole = await _context.Users
//     .GroupBy(u => u.RoleId)
//     .Select(g => new { RoleId = g.Key, Count = g.Count() })        // g.Key = the grouped value
//     .ToListAsync();
// Result like: [ {RoleId=1, Count=4}, {RoleId=2, Count=17} ]


/*================================================================================================================*/
//? PART 6 — CREATE: Add, AddRange, SaveChanges
/*================================================================================================================*/

//? Add(entity) + SaveChangesAsync() — insert ONE row
// var product = new Product { Name = "I-Mac", Description = "Awesome desktop", Price = 120, Quantity = 10 };
// _context.Products.Add(product);            // 1) MARK: "I want this inserted"  (no SQL yet)
// await _context.SaveChangesAsync();         // 2) SAVE:  runs INSERT INTO Products ...
// return product;                            // product.Id is now filled in by the database!
//
// - After SaveChanges, the auto-generated Id (and any DB defaults) are written back onto your object.
//   That's why CreateProductAsync can simply `return product;` and the caller sees the new Id.
// - Don't set Id yourself for an auto-increment key; leave it 0.
// - Add() is synchronous on purpose (it only touches memory). AddAsync() exists but is almost never needed.

//? AddRange(list) — insert MANY rows
// _context.Products.AddRange(newProducts);   // or .AddRange(p1, p2, p3)
// await _context.SaveChangesAsync();         // EF batches these into few SQL round-trips
// Better than calling Add + SaveChanges inside a foreach (that would do N separate round-trips).

//# Adding an entity that has a related entity
// var user = new User { FirstName = "Ada", RoleId = 2 /* existing Role.Id */ };
// _context.Users.Add(user);
// await _context.SaveChangesAsync();
// Set the FK (RoleId) to an existing row. If RoleId doesn't exist in Roles, SQL Server rejects it with a
// foreign key violation (DbUpdateException).


/*================================================================================================================*/
//? PART 7 — UPDATE: three ways
/*================================================================================================================*/

//? WAY 1 (the normal way): Load -> change properties -> SaveChanges
// var existing = await _context.Products.FindAsync(id);
// if (existing == null) return null;
//
// existing.Name  = product.Name;             // just assign. NO Update() call needed.
// existing.Price = product.Price;
//
// await _context.SaveChangesAsync();         // runs UPDATE ... SET Name=@p0, Price=@p1 WHERE Id=@id
// return existing;
//
// WHY it works: when you Find/Load an entity, EF TRACKS it (keeps a snapshot of the original values).
// On SaveChanges it compares snapshot vs. current values and writes only the properties that changed.
// If nothing changed, no SQL runs at all.
// This is exactly what UpdateProductAsync and UpdateUserAsync do in this project.

//# "Why do I have to load it first? Can't I just save the new values?"
// You need EF to know which row you mean. Loading gives you a tracked entity. (Way 2 skips the load.)

//? WAY 2: Update(entity) — you already have a full object, skip the load
// _context.Products.Update(productFromRequest);     // marks ALL columns as modified
// await _context.SaveChangesAsync();                // UPDATE sets EVERY column (even unchanged ones)
// - productFromRequest must contain a valid Id. If a field is missing (null/0) it OVERWRITES the DB value
//   with that null/0 — a classic way to accidentally wipe data when the client sends a partial payload.
// - If Id is 0 (the default), Update() treats it as a NEW row and does an INSERT instead.
// - Tip: Way 1 is safer for API PUT/PATCH; Way 2 is fine when you fully trust the incoming object.

//? WAY 3: ExecuteUpdateAsync — change MANY rows in ONE SQL statement  (EF Core 7+, this project is EF Core 9)
// int rows = await _context.Products
//     .Where(p => p.Quantity == 0)
//     .ExecuteUpdateAsync(s => s
//         .SetProperty(p => p.Price, p => p.Price * 0.9m)        // 10% off
//         .SetProperty(p => p.Description, "Clearance"));
// - Runs IMMEDIATELY. Do NOT call SaveChanges for it. Returns how many rows changed.
// - Doesn't load rows into memory and bypasses the change tracker -> great for bulk changes.
// - SQL: UPDATE Products SET Price = Price * 0.9, Description = 'Clearance' WHERE Quantity = 0

//# Changing the State directly (advanced, rarely needed)
// _context.Entry(product).State = EntityState.Modified;       // same effect as Update()
// _context.Entry(product).Property(p => p.Price).IsModified = true;   // mark just ONE column as changed


/*================================================================================================================*/
//? PART 8 — DELETE: Remove, RemoveRange, ExecuteDelete
/*================================================================================================================*/

//? Remove(entity) + SaveChangesAsync()
// var product = await _context.Products.FindAsync(id);
// if (product == null) return false;
// _context.Products.Remove(product);         // MARK as deleted
// await _context.SaveChangesAsync();         // runs DELETE FROM Products WHERE Id = @id
// return true;
// - Remove needs an entity object, not an Id, so you usually Find() it first (like DeleteProductAsync does).
// - Trick to skip the load:  _context.Products.Remove(new Product { Id = id, Name = "", Description = "" });
//   (EF only needs the key.) Works, but the Find version is clearer and lets you return 404 for a missing row.

//? RemoveRange(list) — delete several loaded entities
// var old = await _context.Products.Where(p => p.CreatedDate < cutoff).ToListAsync();
// _context.Products.RemoveRange(old);
// await _context.SaveChangesAsync();         // one DELETE per row (batched)

//? ExecuteDeleteAsync — delete MANY rows in ONE SQL statement, without loading them  (EF Core 7+)
// int deleted = await _context.Products
//     .Where(p => p.CreatedDate < cutoff)
//     .ExecuteDeleteAsync();                 // DELETE FROM Products WHERE CreatedDate < @cutoff
// - Runs immediately, no SaveChanges. Returns the number of deleted rows.
// - This is the built-in answer to "how do I delete many rows efficiently?". (No extra library such as
//   Entity Framework Plus is needed anymore — ExecuteDelete/ExecuteUpdate are part of EF Core itself.)

//# Foreign keys & delete
// Deleting a Role that still has Users fails if the relationship is Restrict, or silently deletes the Users
// if it is Cascade. That behaviour is set in OnModelCreating (.OnDelete(DeleteBehavior.Restrict)).

//# Soft delete (very common in real apps)
// Instead of DELETE, set a flag:  user.IsActive = false; await _context.SaveChangesAsync();
// Then filter with Where(u => u.IsActive), or add a global query filter in OnModelCreating
// (HasQueryFilter) so every query hides inactive rows automatically.


/*================================================================================================================*/
//? PART 9 — SaveChanges and the Change Tracker (what EF is actually doing)
/*================================================================================================================*/

//? SaveChangesAsync() — the "commit" button
// int rowsAffected = await _context.SaveChangesAsync();
// - Looks at everything marked Added / Modified / Deleted and runs the SQL for all of them.
// - ALL changes are done in ONE transaction: either everything is saved or (on error) nothing is.
// - Returns the number of rows written. Returns 0 if nothing changed.
// - It's fine (and normal) to do several Add/Remove/edit operations and call SaveChanges ONCE at the end.

//? The Change Tracker — each tracked entity has a "state"
//
//   State       Meaning                                  Set by                                SaveChanges does
//   ----------  ---------------------------------------  ------------------------------------  ----------------
//   Detached    EF doesn't know about it                 new Product() / AsNoTracking()        nothing
//   Added       new, not in DB yet                       Add(), AddRange()                     INSERT
//   Unchanged   loaded from DB, nothing edited yet       Find/FirstOrDefault/ToList            nothing
//   Modified    loaded, then a property changed          assigning a property, Update()        UPDATE
//   Deleted     marked for removal                       Remove(), RemoveRange()               DELETE
//
// Peek at it while learning:   Console.WriteLine(_context.Entry(product).State);

//? Transactions — when ONE SaveChanges isn't enough
// using var tx = await _context.Database.BeginTransactionAsync();
// try
// {
//     _context.Products.Add(p);
//     await _context.SaveChangesAsync();          // first save
//     /* ... other work that depends on the first save ... */
//     await _context.SaveChangesAsync();          // second save
//     await tx.CommitAsync();                     // both become permanent together
// }
// catch { await tx.RollbackAsync(); throw; }      // or neither does
// Not needed for a single SaveChanges — it already wraps itself in a transaction.


/*================================================================================================================*/
//? PART 10 — RELATED DATA: Include, ThenInclude, and projection
/*================================================================================================================*/

//? Why is user.Role null even though RoleId = 2?
// EF does NOT load related tables unless you ask. A plain query only fills the Users columns:
// var u = await _context.Users.FindAsync(1);
// u.RoleId   // 2        <- the FK column, loaded
// u.Role     // null     <- the navigation property, NOT loaded

//? Include(navigation) — "also load this related row(s)"  (SQL JOIN)
// var u = await _context.Users
//     .Include(u => u.Role)                         // pulls the Role row in the same query
//     .FirstOrDefaultAsync(u => u.Id == 1);
// u.Role.Name   // now available
//
// Several related tables:   .Include(o => o.Customer).Include(o => o.OrderItems)
// Related-of-related:       .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
// Always pairs with a collection-or-reference navigation property defined on the entity.

//# Include vs Select — pick ONE approach per query
// - Include returns FULL entities plus related entities.
// - Select (projection) returns only the columns you list, and EF figures out the JOIN by itself.
// If you use Select, Include is ignored (you don't need it). For APIs returning DTOs, Select is usually better:
// var dto = await _context.Users
//     .Where(u => u.Id == id)
//     .Select(u => new { u.Id, u.FirstName, RoleName = u.Role.Name })     // JOIN happens automatically
//     .FirstOrDefaultAsync();

//# The N+1 problem (why Include matters)
// Bad:   load 10 users, then touch u.Role for each -> 1 + 10 queries (with lazy loading on).
// Good:  .Include(u => u.Role) -> 1 query.


/*================================================================================================================*/
//? PART 11 — AsNoTracking: faster read-only queries
/*================================================================================================================*/

// var list = await _context.Products.AsNoTracking().ToListAsync();
// - Tells EF: "I'm only reading, don't keep snapshots of these rows."  Faster, uses less memory.
// - Use it on GET / list endpoints that just return data.
// - BUT: entities loaded this way are Detached. If you edit one and call SaveChanges, NOTHING is saved.
//   So never use AsNoTracking on the "load -> edit -> save" path (Update/Delete methods).
// - Find() can't use AsNoTracking. Use  AsNoTracking().FirstOrDefaultAsync(p => p.Id == id)  instead.


/*================================================================================================================*/
//? PART 12 — Sync vs Async (ToList vs ToListAsync)
/*================================================================================================================*/

// Every runner has an Async twin:
//
//   Sync (blocks the thread)        Async (frees the thread while SQL runs)
//   -----------------------------   ------------------------------------------
//   ToList()                        await ToListAsync()
//   Find(id)                        await FindAsync(id)
//   FirstOrDefault(...)             await FirstOrDefaultAsync(...)
//   Single/SingleOrDefault(...)     await SingleAsync / SingleOrDefaultAsync
//   Any(...) / All(...)             await AnyAsync(...) / AllAsync(...)
//   Count() / Sum() / Max()         await CountAsync() / SumAsync() / MaxAsync()
//   SaveChanges()                   await SaveChangesAsync()
//
// Rule for Web API: always use the Async version + await, in an `async Task<...>` method.
// Methods that only touch memory (Add, AddRange, Remove, Update, Where, OrderBy, Select) have NO async twin.
//
//# Forgetting `await` is a silent bug:
//   _context.SaveChangesAsync();         // no await -> method returns before saving finishes; errors vanish
//   await _context.SaveChangesAsync();   // correct
//
// Also, never run two queries on the SAME _context at the same time (e.g. Task.WhenAll with one context).
// A DbContext is NOT thread-safe — await each call before starting the next.


/*================================================================================================================*/
//? PART 13 — Raw SQL (when LINQ isn't enough)
/*================================================================================================================*/

//? FromSql — run your own SELECT, still get entities back
// var list = await _context.Products
//     .FromSql($"SELECT * FROM Products WHERE Price > {minPrice}")       // {minPrice} becomes a SQL PARAMETER (safe)
//     .ToListAsync();
//
//? ExecuteSql — run INSERT/UPDATE/DELETE/stored procedure, returns rows affected
// int rows = await _context.Database.ExecuteSqlAsync($"UPDATE Products SET Quantity = 0 WHERE Id = {id}");
//
//! SECURITY: use the interpolated forms above (FromSql / ExecuteSql with $"...") — EF turns {values} into
//! parameters, which blocks SQL injection. NEVER build the SQL by joining strings yourself:
//!   FromSqlRaw("... WHERE Name = '" + userInput + "'")     <-- injectable, do not do this


/*================================================================================================================*/
//? PART 14 — Which methods RUN the query? (deferred execution cheat list)
/*================================================================================================================*/

//   DO NOT hit the DB (builders)          HIT the DB (runners)               WRITE to the DB
//   ------------------------------------  ---------------------------------  ------------------------------
//   Where                                 ToList / ToListAsync               SaveChanges / SaveChangesAsync
//   OrderBy / OrderByDescending / ThenBy  ToArray                            ExecuteUpdate / ExecuteDelete
//   Select                                First / FirstOrDefault             ExecuteSql
//   Skip / Take                           Single / SingleOrDefault
//   Include / ThenInclude                 Find / FindAsync
//   AsNoTracking                          Any / All / Contains(on a query)
//   Distinct / GroupBy                    Count / LongCount
//   Add / AddRange / Remove / Update      Sum / Min / Max / Average
//   (these only MARK, no SQL)             foreach over the query  <-- also runs it!
//
// Gotcha: looping over a query (foreach) or passing it to something that enumerates it runs it, too.
// Gotcha: enumerating the same un-run query twice runs the SQL twice. Call ToList() once and reuse the list.


/*================================================================================================================*/
//? PART 15 — Common mistakes (and the fix)
/*================================================================================================================*/

//# 1. Forgot SaveChanges
//   _context.Products.Add(p);                     // nothing in the DB!
//   Fix: await _context.SaveChangesAsync();
//
//# 2. Filtering AFTER ToList (loads the whole table, then filters in C#)
//   var x = (await _context.Products.ToListAsync()).Where(p => p.Price > 100);     // BAD: SELECT * then filter
//   var x = await _context.Products.Where(p => p.Price > 100).ToListAsync();       // GOOD: WHERE in SQL
//
//# 3. Using First/Single when the row might not exist
//   Throws InvalidOperationException ("Sequence contains no elements").
//   Fix: FirstOrDefault / SingleOrDefault / Find, then `if (x == null) return NotFound();`
//
//# 4. Not null-checking Find / FirstOrDefault results
//   var p = await _context.Products.FindAsync(id);
//   p.Name = "x";                                 // NullReferenceException when id doesn't exist
//   Fix: if (p == null) return null;
//
//# 5. Paging without OrderBy     -> unpredictable pages. Always OrderBy before Skip/Take.
//
//# 6. Count() > 0 to check existence   -> use Any(). It stops at the first match.
//
//# 7. Editing an AsNoTracking entity and expecting it to save   -> it won't. Load it tracked.
//
//# 8. Calling Update() for an entity you just loaded   -> unnecessary. Loaded entities are already tracked;
//     just change the properties and call SaveChanges.
//
//# 9. Using a C# method EF can't translate inside Where
//   .Where(p => MyHelper(p.Name))                 // runtime error: could not be translated
//   Fix: use plain comparisons/Contains/StartsWith in the query, or ToListAsync() first and then filter in
//   memory (only when the data set is small).
//
//# 10. Returning the entity directly from the API   -> exposes every column and can cause JSON loops with
//      navigation properties. Project to a DTO with Select.


/*================================================================================================================*/
//? PART 16 — Full CRUD in one place (maps to ProductService.cs)
/*================================================================================================================*/

// public class ProductService
// {
//     private readonly AppDbContext _context;
//     public ProductService(AppDbContext context) { _context = context; }
//
//     // LIST     -> ToListAsync
//     public async Task<List<Product>> GetAllAsync()
//         => await _context.Products.AsNoTracking().ToListAsync();
//
//     // GET BY ID -> FindAsync
//     public async Task<Product?> GetByIdAsync(int id)
//         => await _context.Products.FindAsync(id);
//
//     // SEARCH   -> Where + OrderBy + Take
//     public async Task<List<Product>> SearchAsync(string text)
//         => await _context.Products
//             .Where(p => p.Name.Contains(text))
//             .OrderBy(p => p.Name)
//             .Take(20)
//             .AsNoTracking()
//             .ToListAsync();
//
//     // CREATE   -> Add + SaveChanges
//     public async Task<Product> CreateAsync(Product product)
//     {
//         _context.Products.Add(product);
//         await _context.SaveChangesAsync();
//         return product;                                  // product.Id is filled in now
//     }
//
//     // UPDATE   -> Find + assign + SaveChanges
//     public async Task<Product?> UpdateAsync(int id, Product input)
//     {
//         var existing = await _context.Products.FindAsync(id);
//         if (existing == null) return null;
//         existing.Name = input.Name;
//         existing.Price = input.Price;
//         await _context.SaveChangesAsync();
//         return existing;
//     }
//
//     // DELETE   -> Find + Remove + SaveChanges
//     public async Task<bool> DeleteAsync(int id)
//     {
//         var product = await _context.Products.FindAsync(id);
//         if (product == null) return false;
//         _context.Products.Remove(product);
//         await _context.SaveChangesAsync();
//         return true;
//     }
//
//     // EXISTS   -> AnyAsync
//     public async Task<bool> ExistsAsync(int id)
//         => await _context.Products.AnyAsync(p => p.Id == id);
// }
//
//# Node/Mongoose mental map (if that helps)
//   Product.find()                 -> _context.Products.ToListAsync()
//   Product.findById(id)           -> _context.Products.FindAsync(id)
//   Product.findOne({ name })      -> _context.Products.FirstOrDefaultAsync(p => p.Name == name)
//   Product.find({ price: {$lt:50} }) -> _context.Products.Where(p => p.Price < 50).ToListAsync()
//   Product.create(obj)            -> _context.Products.Add(obj); await _context.SaveChangesAsync();
//   doc.save()                     -> await _context.SaveChangesAsync()
//   Product.findByIdAndDelete(id)  -> Find + Remove + SaveChangesAsync
//   Product.countDocuments()       -> _context.Products.CountAsync()
//   .populate("role")              -> .Include(u => u.Role)
//   .sort() / .skip() / .limit()   -> .OrderBy() / .Skip() / .Take()
//   .lean()                        -> .AsNoTracking()
