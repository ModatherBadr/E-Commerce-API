using E_CommerceBusinessLayer.DTOs;
using E_CommerceBusinessLayer.Interfaces;
using E_CommerceDataAccessLayer.DTOs;

namespace E_CommerceBusinessLayer.Services;

public class ProductService : IProductService
{
    private readonly IProductData _productData;
    public ProductService(IProductData productData)
    {
        _productData = productData;
    }

    public async Task<ProductDTO?> GetProductByIDAsync(int productID, CancellationToken cancellationToken = default)
    {
        if (productID <= 0)
            throw new ArgumentException("Invalid Product ID.");

        return await _productData.GetProductByIDAsync(productID, cancellationToken);
    }

    public async Task<int> AddProductAsync(ProductDTO product, CancellationToken cancellationToken = default)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product));

        if (string.IsNullOrWhiteSpace(product.ProductName))
            throw new ArgumentException("Product name is required.");

        if (product.Price <= 0)
            throw new ArgumentException("Price must be greater than zero.");

        if (product.StockQuantity < 0)
            throw new ArgumentException("Stock quantity cannot be negative.");

        if (product.CategoryID <= 0)
            throw new ArgumentException("Invalid Category ID.");

        return await _productData.AddProductAsync(product, cancellationToken);
    }

    public async Task<bool> UpdateProductAsync(ProductDTO product, CancellationToken cancellationToken = default)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product));

        if (product.ProductID <= 0)
            throw new ArgumentException("Invalid Product ID.");

        if (string.IsNullOrWhiteSpace(product.ProductName))
            throw new ArgumentException("Product name is required.");

        if (product.Price <= 0)
            throw new ArgumentException("Price must be greater than zero.");

        if (product.StockQuantity < 0)
            throw new ArgumentException("Stock quantity cannot be negative.");

        if (product.CategoryID <= 0)
            throw new ArgumentException("Invalid Category ID.");

        ProductDTO? existingProduct = await _productData.GetProductByIDAsync(product.ProductID, cancellationToken);

        if (existingProduct == null)
            return false;

        return await _productData.UpdateProductAsync(product, cancellationToken);
    }

    public async Task<bool> DeleteProductAsync(int productID, CancellationToken cancellationToken = default)
    {
        if (productID <= 0)
            throw new ArgumentException("Invalid Product ID.");

        ProductDTO? existingProduct = await _productData.GetProductByIDAsync(productID, cancellationToken);

        if (existingProduct == null)
            return false;

        if (!existingProduct.IsActive)
            return false;

        return await _productData.DeleteProductAsync( productID, cancellationToken);
    }

    public async Task<PagedResult<ProductDTO>> GetAllProductsAsync(
    int pageNumber,
    int pageSize,
    string? searchTerm,
    int? categoryID,
    decimal? minPrice,
    decimal? maxPrice,
    string sortColumn,
    string sortDirection,
    CancellationToken cancellationToken = default)
    {
        if (pageNumber <= 0)
            throw new ArgumentException("Page number must be greater than zero.");

        if (pageSize <= 0 || pageSize > 100)
            throw new ArgumentException("Page size must be between 1 and 100.");

        if (categoryID.HasValue && categoryID <= 0)
            throw new ArgumentException("Invalid Category ID.");

        if (minPrice.HasValue && minPrice < 0)
            throw new ArgumentException("Minimum price cannot be negative.");

        if (maxPrice.HasValue && maxPrice < 0)
            throw new ArgumentException("Maximum price cannot be negative.");

        if (minPrice.HasValue && maxPrice.HasValue && minPrice > maxPrice)
            throw new ArgumentException("Minimum price cannot exceed maximum price.");

        string[] allowedSortColumns =
        {
        "ProductID",
        "ProductName",
        "Price",
        "StockQuantity"
    };

        if (!allowedSortColumns.Contains(sortColumn))
            throw new ArgumentException("Invalid sort column.");

        if (sortDirection != "ASC" && sortDirection != "DESC")
            throw new ArgumentException("Invalid sort direction.");

        return await _productData.GetAllProductsAsync(
            pageNumber,
            pageSize,
            searchTerm,
            categoryID,
            minPrice,
            maxPrice,
            sortColumn,
            sortDirection,
            cancellationToken);
    }
}