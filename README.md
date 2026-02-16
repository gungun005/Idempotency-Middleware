# Idempotency-Middleware
Working on one feature of banking transaction system 
Knowledge Transfer: Idempotency Middleware & Service in BankingSystemCore
<br></br>
1️⃣ What is Idempotency?
Definition: An operation is idempotent if performing it multiple times has the same effect as performing it once.
Why it matters in banking:

Example: A client sends a "transfer $100" request.
If the request is retried due to network issues, you don’t want to debit the account twice.
Idempotency keys ensure repeated requests are recognized and return the same response without performing the operation again.
<br></br>
2️⃣ How Idempotency is implemented
There are two main parts:
Middleware → intercepts HTTP requests, checks the idempotency key, and returns cached response if the request was already processed.
Service (IIdempotencyService + IdempotencyService) → interacts with the database to store/retrieve request responses.
<br></br>
A) Middleware Flow
Check HTTP method: Only POST (or mutating requests) require idempotency.
Read Idempotency-Key header:
Read request body:
Needed to create a unique hash: key + body.
Use EnableBuffering() because the request body can only be read once.
Compute combined key:
SHA256 hash ensures a unique, consistent key.
Check database for existing response:
If exists → return the cached response with header X-Idempotent-Replay: true.
Capture response for new requests:
Replace HttpContext.Response.Body with a temporary MemoryStream to intercept the response.
After _next(context), save the response in DB via IdempotencyService.
Handle race conditions:
Two requests could arrive at the same time.
Catch DbUpdateException → fetch saved response and return it.
<br></br>
B) Idempotency Service
Interface IIdempotencyService:
public interface IIdempotencyService
{
    Task<string?> GetResponseAsync(string key);
    Task<bool> ExistsAsync(string key);
    Task SaveResponseAsync(string key, string responseJson, int? statusCode = null);
}
Responsibilities:
GetResponseAsync(key) → fetch stored response JSON by key
ExistsAsync(key) → check if key already exists
SaveResponseAsync(key, responseJson) → store response in DB
Important EF Core Notes:
AsNoTracking() → fetches entity without tracking (better performance for read-only).
AnyAsync() → async version of Any().
FirstOrDefaultAsync() → fetches first matching row asynchronously.
DB Schema:
Table: IdempotencyKeys
Fields: Id, Key, RequestHash, ResponseJson, StatusCode, CreatedAt
<br></br>
3️⃣ Database Considerations
Use EF Core DbSet<IdempotencyKey> in BankingDbContext.
Migration needed after updating DB context:
dotnet ef migrations add AddIdempotencyKey
dotnet ef database update
Tip: If table exists → drop it first or manually adjust migrations.
<br></br>
4️⃣ Integration in API
Middleware is added in Program.cs / Startup.cs:
app.UseMiddleware<IdempotencyMiddleware>();
Ensure IIdempotencyService is registered in DI:
builder.Services.AddScoped<IIdempotencyService, IdempotencyService>();
Routes to test:
Method	Route	Purpose
POST	/api/transaction/payment	Create a payment (idempotent)
GET	/api/transaction/{id}	Fetch transaction by ID
Testing Idempotency:
Send POST /payment twice with same Idempotency-Key → second request returns cached response.
Send POST /payment with same key but different body → a new record is created (optional: you may reject it to enforce strict key-body uniqueness).
<br></br>
5️⃣ Common Issues
404 then 200:
Happens when request body hash differs → middleware treats as new request.
DbUpdateException: duplicate key:
Two requests with the same combined hash at the same time.
Handled in middleware by catching and returning cached response.
Extension methods not found (AsNoTracking, AnyAsync):
Missing using Microsoft.EntityFrameworkCore;
Nullability warnings:
Add ? to properties that may be null or use required modifier for non-nullable fields.
Navigation issues (Account → Transaction):
If global query filters exist, ensure required relationships are carefully handled.
<br></br>
6️⃣ Summary
Middleware: Intercepts requests, checks/replays responses.
Service: Saves and fetches responses from DB.
DB: Stores key + request hash + response.
Key points: SHA256 combined key, async EF methods, race condition handling.
 
 
