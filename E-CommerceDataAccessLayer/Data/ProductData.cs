using E_CommerceBusinessLayer.DTOs;
using E_CommerceBusinessLayer.Interfaces;
using E_CommerceDataAccessLayer.DTOs;
using Microsoft.Data.SqlClient;
using System.Data;

namespace E_CommerceDataAccessLayer.Data;

public class ProductData : IProductData
{
    private readonly SqlConnectionFactory _connectionFactory;
    public ProductData(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<ProductDTO?> GetProductByIDAsync(int productID, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _connectionFactory.CreateConnection();

        using SqlCommand command = new SqlCommand("SP_GetProductByID", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@ProductID", SqlDbType.Int).Value = productID;

        await connection.OpenAsync(cancellationToken);

        using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        int descriptionOrdinal = reader.GetOrdinal("Description");

        return new ProductDTO
        {
            ProductID = reader.GetInt32(reader.GetOrdinal("ProductID")),
            ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
            Description = reader.IsDBNull(descriptionOrdinal) ? null : reader.GetString(descriptionOrdinal),
            Price = reader.GetDecimal(reader.GetOrdinal("Price")),
            StockQuantity = reader.GetInt32(reader.GetOrdinal("StockQuantity")),
            CategoryID = reader.GetInt32(reader.GetOrdinal("CategoryID")),
            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
        };
    }

    public async Task<int> AddProductAsync(ProductDTO product, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _connectionFactory.CreateConnection();

        using SqlCommand command = new SqlCommand("SP_AddProduct", connection);

        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@ProductName", SqlDbType.NVarChar, 150).Value = product.ProductName;

        SqlParameter descriptionParameter = command.Parameters.Add("@Description", SqlDbType.NVarChar, -1);

        descriptionParameter.Value = (object?)product.Description ?? DBNull.Value;

        command.Parameters.Add("@Price", SqlDbType.Decimal).Value = product.Price;
        command.Parameters["@Price"].Precision = 10;
        command.Parameters["@Price"].Scale = 2;
        command.Parameters.Add("@StockQuantity", SqlDbType.Int).Value = product.StockQuantity;
        command.Parameters.Add("@CategoryID", SqlDbType.Int).Value = product.CategoryID;

        await connection.OpenAsync(cancellationToken);

        object? result = await command.ExecuteScalarAsync(cancellationToken);

        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateProductAsync(ProductDTO product, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _connectionFactory.CreateConnection();

        using SqlCommand command = new SqlCommand("SP_UpdateProduct", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@ProductID", SqlDbType.Int).Value = product.ProductID;
        command.Parameters.Add("@ProductName", SqlDbType.NVarChar, 100).Value = product.ProductName;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = (object?)product.Description ?? DBNull.Value;

        SqlParameter priceParameter = command.Parameters.Add("@Price", SqlDbType.Decimal);

        priceParameter.Precision = 10;
        priceParameter.Scale = 2;
        priceParameter.Value = product.Price;

        command.Parameters.Add("@StockQuantity", SqlDbType.Int).Value = product.StockQuantity;
        command.Parameters.Add("@CategoryID", SqlDbType.Int).Value = product.CategoryID;
        command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = product.IsActive;

        await connection.OpenAsync(cancellationToken);

        object? result = await command.ExecuteScalarAsync(cancellationToken);

        return result != null && result != DBNull.Value && Convert.ToInt32(result) == 1;
    }

    public async Task<bool> DeleteProductAsync(int productID, CancellationToken cancellationToken = default)
    {
        using SqlConnection connection = _connectionFactory.CreateConnection();

        using SqlCommand command = new SqlCommand("SP_DeleteProduct", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@ProductID", SqlDbType.Int).Value = productID;

        await connection.OpenAsync(cancellationToken);

        object? result = await command.ExecuteScalarAsync(cancellationToken);

        return result != null && result != DBNull.Value && Convert.ToInt32(result) == 1;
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
        using SqlConnection connection =
            _connectionFactory.CreateConnection();

        using SqlCommand command =
            new SqlCommand("SP_GetAllProducts", connection);

        command.CommandType = CommandType.StoredProcedure;

        // Pagination Parameters
        command.Parameters.Add("@PageNumber", SqlDbType.Int).Value =
            pageNumber;

        command.Parameters.Add("@PageSize", SqlDbType.Int).Value =
            pageSize;

        // Search Parameter
        command.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value =
            (object?)searchTerm ?? DBNull.Value;

        // Category Parameter
        command.Parameters.Add("@CategoryID", SqlDbType.Int).Value =
            (object?)categoryID ?? DBNull.Value;

        // Minimum Price Parameter
        SqlParameter minPriceParameter =
            command.Parameters.Add("@MinPrice", SqlDbType.Decimal);

        minPriceParameter.Precision = 10;
        minPriceParameter.Scale = 2;
        minPriceParameter.Value = (object?)minPrice ?? DBNull.Value;

        // Maximum Price Parameter
        SqlParameter maxPriceParameter =
            command.Parameters.Add("@MaxPrice", SqlDbType.Decimal);

        maxPriceParameter.Precision = 10;
        maxPriceParameter.Scale = 2;
        maxPriceParameter.Value = (object?)maxPrice ?? DBNull.Value;

        // Sorting Parameters
        command.Parameters.Add("@SortBy", SqlDbType.NVarChar, 30).Value =
            sortColumn;

        command.Parameters.Add("@SortDirection", SqlDbType.NVarChar, 4).Value =
            sortDirection;

        await connection.OpenAsync(cancellationToken);

        List<ProductDTO> products = new();

        int totalRecords = 0;

        using (SqlDataReader reader =
            await command.ExecuteReaderAsync(cancellationToken))
        {
            // Read Products Result Set

            int productIDOrdinal = reader.GetOrdinal("ProductID");
            int productNameOrdinal = reader.GetOrdinal("ProductName");
            int descriptionOrdinal = reader.GetOrdinal("Description");
            int priceOrdinal = reader.GetOrdinal("Price");
            int stockOrdinal = reader.GetOrdinal("StockQuantity");
            int categoryOrdinal = reader.GetOrdinal("CategoryID");
            int isActiveOrdinal = reader.GetOrdinal("IsActive");

            while (await reader.ReadAsync(cancellationToken))
            {
                products.Add(new ProductDTO
                {
                    ProductID = reader.GetInt32(productIDOrdinal),

                    ProductName = reader.GetString(productNameOrdinal),

                    Description = reader.IsDBNull(descriptionOrdinal)
                        ? null
                        : reader.GetString(descriptionOrdinal),

                    Price = reader.GetDecimal(priceOrdinal),

                    StockQuantity = reader.GetInt32(stockOrdinal),

                    CategoryID = reader.GetInt32(categoryOrdinal),

                    IsActive = reader.GetBoolean(isActiveOrdinal)
                });
            }

            // Read Total Records Result Set

            if (await reader.NextResultAsync(cancellationToken))
            {
                if (await reader.ReadAsync(cancellationToken))
                {
                    totalRecords = reader.GetInt32(
                        reader.GetOrdinal("TotalItems"));
                }
            }
        }

        return new PagedResult<ProductDTO>
        {
            Items = products,
            TotalRecords = totalRecords,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }
}
