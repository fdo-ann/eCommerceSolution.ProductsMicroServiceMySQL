using BusinessLogicLayer.DTO;
using BusinessLogicLayer.ServiceContracts;
using BusinessLogicLayer.Services;
using System.Runtime.CompilerServices;

namespace ProductsMicroService.API.APIEndpoints
{
    public static class ProductAPIEndpoints
    {
        public static IEndpointRouteBuilder MapProductsAPIEndpoints( this IEndpointRouteBuilder app)
        {
            //app.MapGet("", async () =>{});

            app.MapGet("api/products", async (IProductsService productService)=>
            {
                List<ProductResponse?> products = await productService.GetProducts();
                return Results.Ok(products);
            });

            app.MapGet("api/products/search/product-id/{ProductId:Guid}", async(IProductsService productsService, Guid ProductID) =>{

                ProductResponse? product = await productsService.GetProductByCondition(temp => temp.ProductID == ProductID);
                return Results.Ok(product);
            });

            app.MapGet("/api/products/search/{SearchString}", async (IProductsService productsService, string SearchString) =>
            {
                List<ProductResponse?> productsByProductName = await productsService.GetProductsByCondition(temp => temp.ProductName != null && temp.ProductName.Contains(SearchString, StringComparison.OrdinalIgnoreCase));

                List<ProductResponse?> productsByCategory = await productsService.GetProductsByCondition(temp => temp.Category != null && temp.Category.Contains(SearchString, StringComparison.OrdinalIgnoreCase));

                var products = productsByProductName.Union(productsByCategory);

                return Results.Ok(products);
            });


            return app;
        }
    }
}
