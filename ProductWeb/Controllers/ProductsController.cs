using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using ProductWeb.Models;

namespace ProductWeb.Controllers;

public class ProductsController : Controller
{
    private readonly IHttpClientFactory _factory;

    public ProductsController(IHttpClientFactory factory)
    {
        _factory = factory;
    }

    public async Task<IActionResult> Index()
    {
        var client = _factory.CreateClient("ProductApi");

        var response = await client.GetAsync("api/products");

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        var products = JsonSerializer.Deserialize<List<Product>>
        (
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }
        );

        return View(products);
    }
}