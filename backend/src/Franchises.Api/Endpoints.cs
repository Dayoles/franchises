using Microsoft.EntityFrameworkCore;
namespace Franchises.Api;

public static class Endpoints
{
    public static void MapApi(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api");

        api.MapGet("/franchises", async (AppDbContext db) =>
            await db.Franchises.OrderBy(x => x.Name).Select(x => new FranchiseDto(x.Id, x.Name)).ToListAsync())
            .WithSummary("List franchises");

        api.MapPost("/franchises", async (NameRequest req, AppDbContext db) =>
        {
            var errors = Rules.Name(req.Name);
            if (errors.Count > 0) return Results.ValidationProblem(errors);
            var item = new Franchise { Name = req.Name!.Trim() };
            db.Add(item);
            await db.SaveChangesAsync();
            return Results.Created($"/api/franchises/{item.Id}", new FranchiseDto(item.Id, item.Name));
        }).WithSummary("Create a franchise");

        api.MapDelete("/franchises/{franchiseId:int}", async (int franchiseId, AppDbContext db) =>
        {
            // Branches and products are removed by the database cascade.
            var deleted = await db.Franchises.Where(x => x.Id == franchiseId).ExecuteDeleteAsync();
            return deleted == 0 ? Missing("Franchise") : Results.NoContent();
        }).WithSummary("Delete a franchise with its branches and products");

        api.MapGet("/franchises/{franchiseId:int}/branches", async (int franchiseId, AppDbContext db) =>
        {
            if (!await db.Franchises.AnyAsync(x => x.Id == franchiseId)) return Missing("Franchise");
            return Results.Ok(await db.Branches.Where(x => x.FranchiseId == franchiseId).OrderBy(x => x.Name)
                .Select(x => new BranchDto(x.Id, x.FranchiseId, x.Name)).ToListAsync());
        }).WithSummary("List branches of a franchise");

        api.MapPost("/franchises/{franchiseId:int}/branches", async (int franchiseId, NameRequest req, AppDbContext db) =>
        {
            var errors = Rules.Name(req.Name);
            if (errors.Count > 0) return Results.ValidationProblem(errors);
            if (!await db.Franchises.AnyAsync(x => x.Id == franchiseId)) return Missing("Franchise");
            var item = new Branch { FranchiseId = franchiseId, Name = req.Name!.Trim() };
            db.Add(item);
            await db.SaveChangesAsync();
            return Results.Created($"/api/franchises/{franchiseId}/branches", new BranchDto(item.Id, franchiseId, item.Name));
        }).WithSummary("Create a branch");

        api.MapGet("/branches/{branchId:int}/products", async (int branchId, AppDbContext db) =>
        {
            if (!await db.Branches.AnyAsync(x => x.Id == branchId)) return Missing("Branch");
            return Results.Ok(await db.Products.Where(x => x.BranchId == branchId).OrderBy(x => x.Name)
                .Select(x => new ProductDto(x.Id, x.BranchId, x.Name, x.Stock)).ToListAsync());
        }).WithSummary("List products of a branch");

        api.MapPost("/branches/{branchId:int}/products", async (int branchId, ProductRequest req, AppDbContext db) =>
        {
            var errors = Rules.Stock(req.Stock, Rules.Name(req.Name));
            if (errors.Count > 0) return Results.ValidationProblem(errors);
            if (!await db.Branches.AnyAsync(x => x.Id == branchId)) return Missing("Branch");
            var item = new Product { BranchId = branchId, Name = req.Name!.Trim(), Stock = req.Stock!.Value };
            db.Add(item);
            await db.SaveChangesAsync();
            return Results.Created($"/api/branches/{branchId}/products", new ProductDto(item.Id, branchId, item.Name, item.Stock));
        }).WithSummary("Create a product");

        api.MapPatch("/products/{id:int}/stock", async (int id, StockRequest req, AppDbContext db) =>
        {
            var errors = Rules.Stock(req.Stock);
            if (errors.Count > 0) return Results.ValidationProblem(errors);
            var item = await db.Products.FindAsync(id);
            if (item is null) return Missing("Product");
            item.Stock = req.Stock!.Value;
            await db.SaveChangesAsync();
            return Results.Ok(new ProductDto(item.Id, item.BranchId, item.Name, item.Stock));
        }).WithSummary("Update product stock");
    }

    private static IResult Missing(string resource) =>
        Results.Problem(title: $"{resource} not found.", statusCode: StatusCodes.Status404NotFound);
}
