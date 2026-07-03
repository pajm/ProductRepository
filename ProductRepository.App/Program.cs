using ProductRepository.Core.Repositories;
using ProductRepository.Core.Services;

var service = new ProductManagementService(new InMemoryProductRepository());

await service.AddProductAsync("new product", 10, "Test Product");

var test1 = await service.GetByCategoryAsync("Clothing");
foreach (var item in test1.Value)
{
    Console.WriteLine(item);
}


var test2 = await service.GetProductAsync(5);
Console.WriteLine(test2.Value);

await service.DeleteProductAsync(5);

var test3 = await service.GetProductAsync(6);
Console.WriteLine(test3.Value);