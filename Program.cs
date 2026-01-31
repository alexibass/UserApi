var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.MapGet("/Downloads", () => "Downloads Page");

app.MapPut("/", () => "PUT request received at root");

app.MapDelete("/", () => "DELETE request received at root");
app.MapPost("/", () => "POST request received at root");


app.MapGet("/users/{userid}/posts/{slug}",(int userid, string slug) =>
{
    return $"User ID: {userid}, Post Slug: {slug}";
});

app.MapGet("/products/{id:int:min(0)}",(int id) =>
{
    return $"Product ID: {id}";
});

app.MapGet("/report/{year?}",(int? year = 2016) =>
{
return $"Report Year: {year}";
});

app.MapGet("/files/{*filepath}", (string filepath) =>
{
    return $"File Path: {filepath}";
});


app.MapGet("/search",(string? q, int page = 1)=>
{
    return $"Searching for {q} on page {page}";
});


app.MapGet("/store/{category}/{productid:int?}/{*extraParameter}", (string category, int? productid, string? extraParameter) =>
{
    return $"Category: {category}, Product ID: {productid}, Extra Parameter: {extraParameter}";
});

app.Run();
