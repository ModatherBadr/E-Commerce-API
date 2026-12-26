using E_CommerceBusinessLayer.DTOs;
using E_CommerceDataAccessLayer.DTOs;

namespace E_CommerceBusinessLayer.Interfaces;

public interface IProductService
{
    Task<ProductDTO?> GetProductByIDAsync(int productID, CancellationToken cancellationToken = default);

    Task<int> AddProductAsync(ProductDTO product, CancellationToken cancellationToken = default);

    Task<bool> UpdateProductAsync(ProductDTO product, CancellationToken cancellationToken = default);

    Task<bool> DeleteProductAsync(int productID, CancellationToken cancellationToken = default);

    Task<PagedResult<ProductDTO>> GetAllProductsAsync(
        int pageNumber,
        int pageSize,
        string? searchTerm,
        int? categoryID,
        decimal? minPrice,
        decimal? maxPrice,
        string sortColumn,
        string sortDirection,
        CancellationToken cancellationToken = default);
}