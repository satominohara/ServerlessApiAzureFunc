using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace ServerlessApi;

public class ProductsGetbyIdUpdateDelete
{
    private readonly DbAppContext _dbAppContext;

    public ProductsGetbyIdUpdateDelete(DbAppContext dbAppContext)
    {
        _dbAppContext = dbAppContext;
    }

    [Function("ProductsGetbyIdUpdateDelete")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "put", "delete", Route = "products/{id}")]
    HttpRequest req, int id)
    {
        if (req.Method == HttpMethods.Get)
        {
            var product = await _dbAppContext.Products.FirstOrDefaultAsync(x => x.Id == id);
            if (product == null) { return new NotFoundResult(); }
            return new OkObjectResult(product);
        }

        else if (req.Method == HttpMethods.Put)
        {
            string requestbody = await new StreamReader(req.Body).ReadToEndAsync();
            var product = JsonConvert.DeserializeObject<Product>(requestbody);
            product.Id = id;
            _dbAppContext.Products.Update(product);
            await _dbAppContext.SaveChangesAsync();
            return new OkObjectResult(product);
        }

        else
        {
            var product = await _dbAppContext.Products.FirstOrDefaultAsync(x => x.Id == id);
            if (product == null) { return new NotFoundResult(); }

            _dbAppContext.Products.Remove(product);
            await _dbAppContext.SaveChangesAsync();
            return new NoContentResult();
        }
    }
}