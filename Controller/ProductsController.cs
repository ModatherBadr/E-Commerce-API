using E_CommerceBusinessLayer.DTOs;
using E_CommerceBusinessLayer.Interfaces;
using E_CommerceDataAccessLayer.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceApiProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }


    //
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProductByID(int id, CancellationToken cancellationToken)
    {
        ProductDTO? product = await _productService.GetProductByIDAsync(id, cancellationToken);

        if (product == null)
            return NotFound();

        return Ok(product);
    }


    //
    [HttpGet]
    public async Task<IActionResult> GetAllProducts(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] string? searchTerm = null,
    [FromQuery] int? categoryID = null,
    [FromQuery] decimal? minPrice = null,
    [FromQuery] decimal? maxPrice = null,
    [FromQuery] string sortColumn = "ProductID",
    [FromQuery] string sortDirection = "ASC",
    CancellationToken cancellationToken = default)
    {
        PagedResult<ProductDTO> result =
            await _productService.GetAllProductsAsync(
                pageNumber,
                pageSize,
                searchTerm,
                categoryID,
                minPrice,
                maxPrice,
                sortColumn,
                sortDirection,
                cancellationToken);

        return Ok(result);
    }


    //
    [HttpPost]
    //[Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddProduct(ProductDTO product, CancellationToken cancellationToken)
    {
        int productID = await _productService.AddProductAsync(product, cancellationToken);

        return CreatedAtAction(
            nameof(GetProductByID),
            new { id = productID },
            new { productID }
        );
    }


    //
    [HttpPut("{id:int}")]
    //[Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateProduct(int id, ProductDTO product, CancellationToken cancellationToken)
    {
        product.ProductID = id;

        bool isUpdated = await _productService.UpdateProductAsync(product, cancellationToken);

        if (!isUpdated)
            return NotFound();

        return Ok();
    }


    //
    [HttpDelete("{id:int}")]
    //[Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteProduct(int id, CancellationToken cancellationToken)
    {
        bool isDeleted = await _productService.DeleteProductAsync(id, cancellationToken);

        if (!isDeleted)
            return NotFound();

        return NoContent();
    }

}