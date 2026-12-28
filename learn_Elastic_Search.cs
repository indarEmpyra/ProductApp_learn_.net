//? Elasticsearch — what it is, why use it, how to add it to ProductApp, and when to copy data into it
// A notes file (everything is commented out on purpose). The C# samples in PART 5 were compiled in a scratch
// project against the NuGet package Elastic.Clients.Elasticsearch 9.6.2. They were NOT run against a real
// Elasticsearch server, so treat the query results/behaviour described here as "how it is documented to work".
// The fluent API (the lambdas) changes between client major versions — if IntelliSense disagrees with a sample,
// trust IntelliSense and the official client docs for the version you installed.
//
// Related notes: learn_SQL_Entity_Framework.cs (the SQL side), learn_AI_VectorDB.cs (search by meaning),
//                learn_Net_config_appsetting_launchSettings.cs (appsettings / secrets).


/*================================================================================================================*/
//? PART 1 — What is Elasticsearch?
/*================================================================================================================*/

// Elasticsearch is a SEARCH ENGINE you run as a separate server. You send it JSON documents, it builds a search
// index over them, and you query it over HTTP (REST). It is built on Apache Lucene.
//
//   Your app  --- HTTP + JSON --->  Elasticsearch server (default port 9200)
//
// It is designed to answer questions like these in milliseconds, even on millions of rows:
//   - "find products matching 'wireles headfone'"   (typos tolerated, best matches first)
//   - "products in category Audio, price 50-200, sorted by relevance, with a count per brand"
//   - "autocomplete: user typed 'mac'  ->  suggest 'MacBook', 'Mac Mini', 'Macro lens'"
//   - "search 50 million log lines for 'timeout' in the last hour"

//# How is that different from SQL Server?
// SQL Server is a DATABASE: it stores your data, guarantees correctness (transactions, constraints, foreign keys)
// and answers exact questions well.   WHERE Price < 50   /   WHERE Id = 5   /   JOIN Orders ...
// Elasticsearch is a SEARCH INDEX: it stores a copy of the data shaped for fast, fuzzy, ranked text search.
// It does not give you foreign keys, joins or multi-table transactions.
//
//   Question                          SQL Server                          Elasticsearch
//   --------------------------------  ----------------------------------  -----------------------------------
//   Get product with Id = 5           great                               works, but SQL is the right tool
//   Name LIKE '%phone%'               slow on big tables (full scan,      fast (inverted index)
//                                     can't use a normal index)
//   Handle typos ("iphne")            no                                  yes (fuzziness)
//   "Best match first" ranking        no built-in relevance               yes (relevance score, _score)
//   Facets (count per brand)          GROUP BY, slower at scale           built in (aggregations)
//   Transactions, FK, constraints     yes                                 no
//   Source of truth for data          YES                                 NO — it is a copy

//# Why is it fast? The "inverted index"
// A SQL LIKE '%phone%' has to look at every row. Elasticsearch splits each text into words (tokens) at write time
// and stores a lookup table from word -> which documents contain it, like the index at the back of a book:
//
//   "Apple iPhone 15 Pro"      ->  apple:[1]  iphone:[1,3]  15:[1]  pro:[1,2]
//   "Dell Pro Laptop"          ->  dell:[2]   pro:[1,2]     laptop:[2]
//   "iPhone case"              ->  iphone:[1,3]  case:[3]
//
// Searching for "iphone" is then a single lookup, not a table scan. Results are scored with BM25 (words that are
// rare across all documents and frequent in one document score higher).

//# Related names you'll hear
//   Elastic Stack / "ELK"  = Elasticsearch + Logstash (ingest pipelines) + Kibana (web UI). Often used for logs.
//   Kibana                 = browser UI for Elasticsearch. Its "Dev Tools -> Console" lets you run REST calls by hand.
//   OpenSearch             = an AWS-maintained fork of Elasticsearch 7.10. Similar, but a different product with its
//                            own .NET client (OpenSearch.Client). Don't mix the two clients/servers.
//   Elastic Cloud          = the hosted (paid) Elasticsearch, if you don't want to run servers yourself.


/*================================================================================================================*/
//? PART 2 — Vocabulary: SQL words vs Elasticsearch words
/*================================================================================================================*/

//   SQL Server                  Elasticsearch              Notes
//   --------------------------  -------------------------  ----------------------------------------------------
//   Database                    Cluster                    one or more servers (nodes) working together
//   Table (Products)            Index ("products")         lowercase name, by convention
//   Row                         Document                   one JSON object
//   Column                      Field                      "name", "price" ...
//   Primary key (Id)            _id                        we set it to the SQL Id, so re-indexing overwrites
//   Schema                      Mapping                    field types: text, keyword, integer, date ...
//   WHERE / ORDER BY / GROUP BY Query DSL / sort / aggs    queries are JSON
//   (nothing)                   Shard / Replica            an index is split into shards for size/speed; replicas
//                                                          are copies for failover and read speed
//   (nothing)                   Analyzer                   how text is cut into searchable tokens (lowercase,
//                                                          split on spaces, stemming, ...)
//   (nothing)                   _score                     relevance of each hit

//# "text" vs "keyword" — the most important mapping choice
//   text     -> analyzed (split into words, lowercased). Use for things people SEARCH: name, description.
//               "Wireless Headphones" matches a search for "headphones".
//   keyword  -> kept as ONE exact value. Use for things you FILTER / SORT / COUNT by: category, brand, status, sku.
//               "Audio" only matches exactly "Audio".
// A text field can't be reliably sorted on or used for exact filters; a keyword field can't do word search.
// If you don't define a mapping, Elasticsearch guesses ("dynamic mapping") and gives strings BOTH a text field
// and a .keyword sub-field. Fine for learning, but define the mapping yourself for production.


/*================================================================================================================*/
//? PART 3 — Benefits (and the honest downsides)
/*================================================================================================================*/

//# Benefits
//   1. Relevance-ranked full-text search     best matches first, matches in "name" can count more than "description"
//   2. Typo tolerance                        fuzziness: "iphne" still finds "iPhone"
//   3. Speed at scale                        search is a lookup, not a table scan; scales out across nodes
//   4. Facets / filters / counts             "Brand: Apple (12), Dell (7)" — the left-hand filters on shopping sites
//   5. Autocomplete / "search as you type"   prefix and n-gram matching, suggesters
//   6. Takes load off SQL Server             heavy search traffic hits Elasticsearch, not your transactional DB
//   7. Flexible text features                synonyms (tv = television), stemming (run = running), languages
//   8. Also great for logs/metrics           the original ELK use case — searching app logs from many servers

//# Costs / downsides — read before adding it
//   1. Another system to run, secure, monitor, upgrade and pay for (RAM hungry: it likes several GB).
//   2. It is a COPY of your data -> you must keep it in sync (see PART 6). This is the hard part.
//   3. Eventually consistent: a new/changed row is searchable after ~1 second (refresh interval), and can be stale
//      if a sync step failed.
//   4. No joins, no transactions, no constraints. You denormalise: put the data you want to search (e.g. role name)
//      INTO the document.
//   5. Another skill to learn: mappings, analyzers, query DSL, shard sizing.

//# So, do we need it in ProductApp?
// For the current Products table (a handful of rows) — NO. EF Core is enough:
//   _context.Products.Where(p => p.Name.Contains(text))        // LIKE '%text%' is perfectly fine at this size
// Reasons that justify Elasticsearch later:
//   - tens/hundreds of thousands+ of rows and LIKE '%...%' gets slow
//   - users expect typo tolerance, relevance ranking, autocomplete or facet counts
//   - you must search several fields/entities together (products + users + docs) from one box
//   - search traffic is high enough to hurt SQL Server
// It is a great thing to learn, and a good fit once any of those become true.


/*================================================================================================================*/
//? PART 4 — How the integration works (architecture)
/*================================================================================================================*/

//# Golden rule: SQL Server stays the SOURCE OF TRUTH. Elasticsearch is a read-optimised COPY.
//
//   WRITE path (create / update / delete a product)
//
//     Client -> ProductController -> ProductService
//                                       |  1. save to SQL Server (EF Core SaveChanges)   <- the real write
//                                       |  2. then copy to Elasticsearch (index / delete)<- the copy
//                                       v
//                              SQL Server (truth)        Elasticsearch (copy)
//
//   READ path
//
//     GET /api/product/5            -> ProductService -> SQL Server            (exact lookups: ALWAYS from SQL)
//     GET /api/product/search?q=... -> ProductSearchService -> Elasticsearch   (fuzzy / ranked / faceted search)
//
//   Search returns documents directly (denormalised copies, enough to render a results list). If you need the
//   freshest/full record, take the ids from the search hits and load them from SQL (WHERE Id IN (...)).

//# Why save to SQL FIRST, Elasticsearch second?
// If SQL succeeded and Elasticsearch failed, you have a real product that is merely missing from search — fixable
// by a retry/re-sync. The other order could put a product in search that doesn't exist in the database.

//# The document is NOT the EF entity
// Create a separate class (ProductDocument) shaped for search. Reasons: you control exactly which fields go to
// Elasticsearch (never index internal columns or secrets), you can add denormalised fields (CategoryName, RoleName),
// and changing the EF entity/migrations won't silently change the search mapping.


/*================================================================================================================*/
//? PART 5 — Adding it to ProductApp, step by step
/*================================================================================================================*/

//# Step 1: Run an Elasticsearch server (local development, Docker)
// docker-compose.yml (single node, security OFF — local dev only, never expose this):
//
//   services:
//     elasticsearch:
//       image: docker.elastic.co/elasticsearch/elasticsearch:9.0.0     # use the same MAJOR version as the NuGet client
//       environment:
//         - discovery.type=single-node
//         - xpack.security.enabled=false
//         - ES_JAVA_OPTS=-Xms512m -Xmx512m
//       ports:
//         - "9200:9200"
//       volumes:
//         - esdata:/usr/share/elasticsearch/data
//     kibana:                                  # optional: web UI + Dev Tools console at http://localhost:5601
//       image: docker.elastic.co/kibana/kibana:9.0.0
//       environment:
//         - ELASTICSEARCH_HOSTS=http://elasticsearch:9200
//       ports:
//         - "5601:5601"
//   volumes:
//     esdata:
//
//   docker compose up -d
//   Check it is alive:  curl http://localhost:9200     -> JSON with "cluster_name" and "version"
//
// Without Docker: download the zip from elastic.co, or use Elastic Cloud (hosted) and copy its endpoint + API key.
// By default (when security is ON, which is the default in 8.x/9.x) the server uses https, a generated password
// and a self-signed certificate — that's what production/Cloud look like. The setting above turns that off for dev.

//# Step 2: Install the .NET client (in the folder with ProductApp.csproj)
//   dotnet add package Elastic.Clients.Elasticsearch
//
// - This is Elastic's current official client. Keep its MAJOR version equal to the server's (client 9.x <-> server 9.x,
//   8.x <-> 8.x). Mismatched majors can fail in confusing ways.
// - "NEST" / "Elasticsearch.Net" are the OLD 7.x clients. Don't use them for new code.
// - This changes ProductApp.csproj (a new <PackageReference>) — same as every other NuGet package in this project.
// - It targets modern .NET and works on this project's net9.0.

//# Step 3: Configuration (appsettings.json / appsettings.Development.json)
//   "Elastic": {
//     "Url": "http://localhost:9200",
//     "ProductsIndex": "products"
//   }
// For a real server put the credentials in user-secrets / environment variables / a vault — NOT in a committed file:
//   dotnet user-secrets set "Elastic:ApiKey" "<your-api-key>"
//   (or env var  Elastic__ApiKey=...  — the double underscore maps to the ":" in config keys)

//# Step 4: The code. Everything below compiled against Elastic.Clients.Elasticsearch 9.6.2.

// ---- 4a. Models/ProductDocument.cs — the shape stored in Elasticsearch -------------------------------------------
// public class ProductDocument
// {
//   public int Id { get; set; }
//   public string Name { get; set; } = "";
//   public string Description { get; set; } = "";
//   public decimal Price { get; set; }
//   public int Quantity { get; set; }
//   public DateTime CreatedDate { get; set; }
// }

// ---- 4b. Options + client factory --------------------------------------------------------------------------------
// public class ElasticOptions
// {
//   public string Url { get; set; } = "http://localhost:9200";
//   public string? ApiKey { get; set; }
//   public string? Username { get; set; }
//   public string? Password { get; set; }
//   public string ProductsIndex { get; set; } = "products";
// }
//
// public static class ElasticSetup
// {
//   public static ElasticsearchClient Create(ElasticOptions o)
//   {
//     var settings = new ElasticsearchClientSettings(new Uri(o.Url)).DefaultIndex(o.ProductsIndex);
//     if (!string.IsNullOrEmpty(o.ApiKey)) settings.Authentication(new ApiKey(o.ApiKey));
//     else if (!string.IsNullOrEmpty(o.Username)) settings.Authentication(new BasicAuthentication(o.Username, o.Password!));
//     return new ElasticsearchClient(settings);
//   }
// }
// usings:  Elastic.Clients.Elasticsearch;  Elastic.Transport;   (ApiKey / BasicAuthentication live in Elastic.Transport)

// ---- 4c. Program.cs registration (next to AddScoped<IProductService, ProductService>) -----------------------------
// var elasticOptions = builder.Configuration.GetSection("Elastic").Get<ElasticOptions>() ?? new ElasticOptions();
// builder.Services.AddSingleton(elasticOptions);
// builder.Services.AddSingleton(ElasticSetup.Create(elasticOptions));   // ONE client for the whole app
// builder.Services.AddScoped<ProductSearchService>();
//
//# Why Singleton for the client but Scoped for our service?
// ElasticsearchClient is thread-safe and holds the HTTP connection pool — create it ONCE and reuse it.
// (Contrast with AppDbContext, which is Scoped = one per request, because a DbContext is NOT thread-safe.)

// ---- 4d. Services/ProductSearchService.cs ------------------------------------------------------------------------
// public class ProductSearchService
// {
//   private readonly ElasticsearchClient _es;
//   private readonly string _index;
//   public ProductSearchService(ElasticsearchClient es, ElasticOptions o) { _es = es; _index = o.ProductsIndex; }
//
//   // Create the index + mapping once (e.g. at startup or in a one-off admin endpoint)
//   public async Task CreateIndexAsync()
//   {
//     var exists = await _es.Indices.ExistsAsync(_index);
//     if (exists.Exists) return;
//     await _es.Indices.CreateAsync<ProductDocument>(_index, c => c
//       .Mappings(m => m.Properties(p => p
//         .IntegerNumber(x => x.Id)
//         .Text(x => x.Name)              // searchable words
//         .Text(x => x.Description)
//         .DoubleNumber(x => x.Price)     // decimal has no exact ES type; double is fine for filtering/sorting
//         .IntegerNumber(x => x.Quantity)
//         .Date(x => x.CreatedDate))));
//   }
//
//   // INSERT or UPDATE: same call. Same _id => the document is overwritten (this is what makes sync "idempotent")
//   public async Task<bool> IndexAsync(ProductDocument doc)
//   {
//     var r = await _es.IndexAsync(doc, i => i.Index(_index).Id(doc.Id));
//     return r.IsValidResponse;
//   }
//
//   // GET BY ID  (rarely needed — prefer SQL for this)
//   public async Task<ProductDocument?> GetAsync(int id)
//   {
//     var r = await _es.GetAsync<ProductDocument>(id, g => g.Index(_index));
//     return r.Found ? r.Source : null;
//   }
//
//   // DELETE
//   public async Task<bool> DeleteAsync(int id)
//   {
//     var r = await _es.DeleteAsync<ProductDocument>(id, d => d.Index(_index));
//     return r.IsValidResponse;
//   }
//
//   // BULK: send many documents in ONE request (initial load / re-sync). Never loop IndexAsync over 100k rows.
//   public async Task BulkIndexAsync(IEnumerable<ProductDocument> docs)
//   {
//     var r = await _es.BulkAsync(b => b.Index(_index).IndexMany(docs));
//     if (r.Errors) throw new InvalidOperationException("Bulk had errors");   // r.ItemsWithErrors tells which docs
//   }
//
//   // SEARCH: words in name (boosted x2) or description, typo-tolerant, paged
//   public async Task<(long Total, IReadOnlyCollection<ProductDocument> Items)> SearchAsync(string text, int page, int size)
//   {
//     var r = await _es.SearchAsync<ProductDocument>(s => s
//       .Index(_index)
//       .From((page - 1) * size)
//       .Size(size)
//       .Query(q => q.MultiMatch(mm => mm
//         .Query(text)
//         .Fields(Fields.FromStrings(new[] { "name^2", "description" }))    // ^2 = name matches count double
//         .Fuzziness(new Fuzziness("AUTO")))));                              // tolerate typos
//     return (r.Total, r.Documents);
//   }
//
//   // A simpler single-field search
//   public async Task<IReadOnlyCollection<ProductDocument>> SearchSimpleAsync(string text)
//   {
//     var r = await _es.SearchAsync<ProductDocument>(s => s
//       .Index(_index)
//       .Query(q => q.Match(m => m.Field(p => p.Name).Query(text))));
//     return r.Documents;
//   }
// }
// usings: Elastic.Clients.Elasticsearch;  Elastic.Clients.Elasticsearch.Mapping;  Elastic.Clients.Elasticsearch.QueryDsl;

//# Reading a response — it does NOT throw on a failed request by default
// var r = await _es.IndexAsync(...);
// if (!r.IsValidResponse) { _logger.LogError("ES failed: {Debug}", r.DebugInformation); }
// An unreachable server / rejected request comes back as IsValidResponse == false (details in DebugInformation,
// r.ElasticsearchServerError). Always check it, otherwise failures are silent.
// (Calling settings.ThrowExceptions() makes the client throw instead.)

// ---- 4e. Controller endpoint (Controllers/ProductController.cs) --------------------------------------------------
// [HttpGet("search")]
// public async Task<IActionResult> Search([FromQuery] string q, [FromQuery] int page = 1, [FromQuery] int size = 10)
// {
//   var (total, items) = await _search.SearchAsync(q, page, size);
//   return Ok(new { total, page, size, items });
// }
// -> GET /api/product/search?q=wireles+headfone&page=1&size=10
// Put the literal route "search" BEFORE any "{id}" route, or "search" gets treated as an id.


/*================================================================================================================*/
//? PART 6 — WHEN do we copy data into Elasticsearch? (sync strategies and triggers)
/*================================================================================================================*/

//# The events that must update the copy
//
//   Event in SQL                             What to do in Elasticsearch              Notes
//   ---------------------------------------  ---------------------------------------  -----------------------------
//   Product created                          IndexAsync(doc)                          after SaveChanges succeeded
//   Product updated (any searchable field)   IndexAsync(doc)  — same Id overwrites    re-send the WHOLE document
//   Product deleted                          DeleteAsync(id)
//   Soft delete / deactivate (IsActive=false) DeleteAsync(id)  (or index IsActive and  pick one rule and keep it
//                                            filter on it in every query)
//   User status changed etc. (if indexed)    IndexAsync(doc)                          every field that's in the doc
//   Bulk import / data fix script            BulkIndexAsync(docs)
//   FIRST deployment of search               create index + mapping, then backfill ALL rows (bulk)
//   Mapping / analyzer change                build a NEW index, reindex into it, switch an alias (see below)
//   Related data changed (e.g. Category name) re-index every product that embeds it   the cost of denormalising

//# Strategy 1 — Dual write inside the service (simplest; fine to start, good for learning)
// public async Task<Product> CreateProductAsync(Product product)
// {
//   _context.Products.Add(product);
//   await _context.SaveChangesAsync();                      // 1. SQL first — product.Id is filled in now
//
//   try { await _search.IndexAsync(MapToDocument(product)); }   // 2. then the copy
//   catch (Exception ex) { _logger.LogError(ex, "Search index failed for product {Id}", product.Id); }
//   return product;
// }
// Same idea after UpdateProductAsync (index again) and DeleteProductAsync (DeleteAsync).
// Problem: the two writes are NOT atomic. If Elasticsearch is down, or the app crashes between step 1 and 2, the
// copy silently falls behind and nothing retries. Fix with a periodic full re-sync (Strategy 4) as a safety net,
// or move to Strategy 2.
// Should a failed ES write fail the user's request? Usually NO — the product WAS saved. Log it, keep going.

//# Strategy 2 — Outbox pattern (reliable; the production-grade version of the same idea)
//   a. In the SAME SQL transaction as the product change, insert a row into an "OutboxEvents" table:
//        { Id, EntityType="Product", EntityId=5, Action="Upsert"|"Delete", CreatedAt, ProcessedAt=null }
//      -> either both the product change and the event are saved, or neither is. No lost events.
//   b. A BackgroundService (hosted service) polls OutboxEvents WHERE ProcessedAt IS NULL, loads the current product,
//      indexes/deletes it in Elasticsearch, then sets ProcessedAt.
//   c. If Elasticsearch is down the events just wait and are retried. Because indexing by the same _id is idempotent,
//      processing an event twice is harmless.
//   Register with:  builder.Services.AddHostedService<ProductSearchSyncWorker>();

//# Strategy 3 — Poll for changes (no code in the write path)
// Add UpdatedDate (User already has one) to rows; a worker every N seconds indexes rows with UpdatedDate > lastRun.
// Misses hard DELETES (the row is gone) unless you use soft delete. Alternatives that read SQL Server's own change
// log: SQL Server Change Tracking / CDC, or Logstash's JDBC input / Elastic connectors on a schedule.

//# Strategy 4 — Full reindex (initial load, schema change, or nightly safety net)
// public async Task ReindexAllAsync()
// {
//   const int batch = 1000;
//   int skip = 0;
//   while (true)
//   {
//     var rows = await _context.Products.AsNoTracking().OrderBy(p => p.Id).Skip(skip).Take(batch).ToListAsync();
//     if (rows.Count == 0) break;
//     await _search.BulkIndexAsync(rows.Select(MapToDocument));
//     skip += batch;
//   }
// }
// Triggers: an admin-only endpoint (POST /api/admin/search/reindex), a command-line flag at startup, or a scheduled job.

//# Changing the mapping without downtime — aliases
// You cannot change the type of an existing field. So: create "products_v2" with the new mapping, reindex into it,
// then atomically point the alias "products" (what your code searches) from products_v1 to products_v2:
//   POST _aliases { "actions": [ { "remove": {"index":"products_v1","alias":"products"} },
//                                { "add":    {"index":"products_v2","alias":"products"} } ] }
// Your C# never changes because it always uses the name "products". Then delete products_v1.

//# Which one should we pick?
//   Learning / small app            Strategy 1 (+ ReindexAll endpoint as a repair button)
//   Production, search matters      Strategy 2 (outbox) + occasional Strategy 4 to heal drift
//   Can't touch the write code      Strategy 3 or Logstash/connectors

//# "Why don't I see my new product in search instantly?"
// Elasticsearch makes new documents searchable on a refresh, every 1 second by default ("near real-time").
// Don't build flows that index and immediately search expecting a hit. In tests only, you can ask for an
// immediate refresh (Refresh option on the index request, or POST /products/_refresh).
// Rule: exact lookups after a write (e.g. "open the product I just created") go to SQL, not search.


/*================================================================================================================*/
//? PART 7 — Query examples (try these in Kibana -> Dev Tools -> Console)
/*================================================================================================================*/

// Put a document:                     PUT products/_doc/1
//                                     { "id":1, "name":"Wireless Headphones", "description":"Noise cancelling", "price":129.99 }
// Get it:                             GET products/_doc/1
// Delete it:                          DELETE products/_doc/1
// See the mapping:                    GET products/_mapping
// Count documents:                    GET products/_count
// Cluster health:                     GET _cluster/health            (green / yellow / red; single-node dev is usually yellow)

//# Full-text, typo tolerant, name matters double
//   GET products/_search
//   { "query": { "multi_match": { "query": "wireles headfone", "fields": ["name^2","description"], "fuzziness": "AUTO" } } }

//# Text search + exact filters (filters don't affect score and are cached — put non-text conditions here)
//   GET products/_search
//   { "query": { "bool": {
//       "must":   [ { "match": { "name": "headphones" } } ],
//       "filter": [ { "range": { "price": { "gte": 50, "lte": 200 } } },
//                   { "range": { "quantity": { "gt": 0 } } } ] } },
//     "sort": [ { "price": "asc" } ], "from": 0, "size": 10 }
//   (SQL equivalent:  WHERE Name LIKE ... AND Price BETWEEN 50 AND 200 AND Quantity > 0 ORDER BY Price)

//# Facets / counts (aggregations) — "Brand: Apple (12) ..."  (needs a keyword field, e.g. "brand")
//   GET products/_search
//   { "size": 0, "aggs": { "by_brand": { "terms": { "field": "brand" } } } }

//# Highlight the matching words in the results
//   { "query": { "match": { "name": "headphones" } }, "highlight": { "fields": { "name": {} } } }
//   -> hit comes back with  "highlight": { "name": ["Wireless <em>Headphones</em>"] }

//# Autocomplete ("search as you type")
//   Easiest: map the field as "search_as_you_type" and query it with multi_match type "bool_prefix".
//   Alternatives: edge_ngram analyzer, or the completion suggester.

//# Paging limit
// from + size can't exceed 10,000 by default (index.max_result_window). For deep paging/exports use
// "search_after" with a sort, or a point-in-time (PIT) — not a bigger from.


/*================================================================================================================*/
//? PART 8 — Security & operations checklist
/*================================================================================================================*/

//   - NEVER expose port 9200 to the internet or to browsers. Only the API server talks to Elasticsearch; the React
//     app calls OUR API (/api/product/search), which calls Elasticsearch. Elasticsearch has no concept of your users.
//   - Production: security ON (TLS + API key / user). Give the app's API key only the rights it needs
//     (read+write on "products*"), not the superuser "elastic" account.
//   - Credentials: user-secrets / environment variables / vault — not appsettings.json in git.
//   - Don't index sensitive fields (passwords, tokens, personal data you don't need to search). Searching a user's
//     email/phone also means a second copy of personal data to protect, back up and delete (GDPR / DPDP erasure
//     requests must remove it from the index too).
//   - Authorisation still applies to results: if a user may only see some products, filter the query accordingly.
//   - Keep Elasticsearch data on a volume; take snapshots for backup. Rebuildable from SQL, but a reindex can be slow.
//   - Give it memory: Elasticsearch needs real RAM (set the JVM heap, e.g. -Xms/-Xmx, to ~half the box's memory, max ~30GB).
//   - Monitor: GET _cluster/health, disk space (it goes read-only when the disk is nearly full), and failed bulk items.
//   - Upgrades: match client and server major versions; read the breaking-changes notes between majors.
//   - Timeouts / resilience: if Elasticsearch is down, SEARCH should degrade gracefully (fall back to the SQL LIKE
//     query, or return a friendly error) instead of taking down the whole product page.


/*================================================================================================================*/
//? PART 9 — Common mistakes
/*================================================================================================================*/

//# 1. Treating Elasticsearch as the database   -> it can lose/diverge from data; SQL is the truth, ES is rebuildable.
//# 2. Not checking IsValidResponse             -> failures are silent and the index quietly drifts.
//# 3. Creating a new client per request        -> exhausts connections; use one singleton client.
//# 4. Indexing in a loop, one request per row  -> use BulkAsync for batches.
//# 5. Using "text" for things you filter/sort  -> use "keyword" (category, status, brand).
//# 6. Forgetting deletes                       -> removed/deactivated rows keep appearing in search.
//# 7. Indexing the EF entity directly          -> leaks columns, navigation-property cycles, couples mapping to migrations.
//# 8. Expecting instant visibility             -> ~1 second refresh; read-your-write goes to SQL.
//# 9. Client/server major versions differ      -> use 9.x client with 9.x server (8.x with 8.x).
//# 10. Wildcard queries like "*text*" on big data -> slow; use proper analyzers (ngrams) instead.


/*================================================================================================================*/
//? PART 10 — Checklist: adding Elasticsearch to ProductApp
/*================================================================================================================*/

//   [ ] 1. Decide you actually need it (PART 3) — otherwise keep EF Core's Contains().
//   [ ] 2. docker compose up -d  (Elasticsearch, optionally Kibana); curl http://localhost:9200
//   [ ] 3. dotnet add package Elastic.Clients.Elasticsearch   (same major as the server)
//   [ ] 4. Add the "Elastic" section to appsettings.json; secrets via user-secrets / env vars
//   [ ] 5. Add ProductDocument, ElasticOptions, ElasticSetup, ProductSearchService
//   [ ] 6. Register in Program.cs: options (singleton), ElasticsearchClient (singleton), service (scoped)
//   [ ] 7. Create the index with mapping (CreateIndexAsync) — once at startup or from an admin endpoint
//   [ ] 8. Backfill existing rows with the bulk ReindexAll
//   [ ] 9. Hook Create / Update / Delete in ProductService (Strategy 1) — SQL first, index second, log on failure
//   [ ] 10. Add GET /api/product/search?q=... to ProductController
//   [ ] 11. Test in Kibana Dev Tools; try typos, filters, paging
//   [ ] 12. Later: outbox + background worker (Strategy 2), nightly full reindex, aliases for mapping changes,
//           fallback to SQL search when Elasticsearch is unavailable
