using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace ServerlessApi;

public class ProductsGetCreateAll
{
    private readonly DbAppContext _dbAppContext;

    public ProductsGetCreateAll( DbAppContext dbAppContext)
    {
        _dbAppContext = dbAppContext;
    }

    [Function("ProductsGetCreateAll")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "post", Route = "products")] HttpRequest req)
    {
        if (req.Method == HttpMethods.Post)
        {
            string requestbody = await new StreamReader(req.Body).ReadToEndAsync();
            var product = JsonConvert.DeserializeObject<Product>(requestbody);
            _dbAppContext.Products.Add(product);
            await _dbAppContext.SaveChangesAsync();
            return new CreatedResult("/products", product);
        }
        var products = await _dbAppContext.Products.ToListAsync();
        return new OkObjectResult(products);

    }
}