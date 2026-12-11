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

            //POST /api/products
            app.MapPost("/api/products", async (IProductsService productsService, ProductAddRequest productAddRequest) =>
            {

                var addedProductResponse = await productsService.AddProduct(productAddRequest);
                if (addedProductResponse != null)
                    return Results.Created($"/api/products/search/product-id/{addedProductResponse.ProductID}", addedProductResponse);
                else
                    return Results.Problem("Error in adding product");
            });

            //PUT /api/products
            app.MapPut("/api/products", async (IProductsService productsService, ProductUpdateRequest productUpdateRequest) =>
            {
                var updatedProductResponse = await productsService.UpdateProduct(productUpdateRequest);
                if (updatedProductResponse != null)
                    return Results.Ok(updatedProductResponse);
                else
                    return Results.Problem("Error in updating product");
            });


            //DELETE /api/products/xxxxxxxxxxxxxxxxxxx
            app.MapDelete("/api/products/{ProductID:guid}", async (IProductsService productsService, Guid ProductID) =>
            {
                bool isDeleted = await productsService.DeleteProduct(ProductID);
                if (isDeleted)
                    return Results.Ok(true);
                else
                    return Results.Problem("Error in deleting product");
            });


            return app;
        }
    }
}
