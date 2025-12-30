using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QcMetric.Training.Application.Common.Dispatchers;
using QcMetric.Training.Application.Features.Products.Commands;
using QcMetric.Training.Application.Features.Products.Queries;
using QcMetric.Training.Shared.Common;
using QcMetric.Training.Shared.DTOs;
using QcMetric.Training.Shared.DTOs.Requests;
using QcMetric.Training.Shared.Response;
using QcMetric.Platform.Security.Context;

namespace QcMetric.Training.API.Controllers.V1;

/// <summary>
/// Products API Controller - Example implementation
/// Demonstrates CQRS pattern with command/query dispatchers
/// All responses wrapped in standard response formats
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Authorize] // Require authentication for all endpoints
public class ProductsController : ControllerBase
{
    private readonly ICommandDispatcher _commandDispatcher;
    private readonly IQueryDispatcher _queryDispatcher;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        ICommandDispatcher commandDispatcher,
        IQueryDispatcher queryDispatcher,
        ITenantContext tenantContext,
        ILogger<ProductsController> logger)
    {
        _commandDispatcher = commandDispatcher;
        _queryDispatcher = queryDispatcher;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    // TODO: Add Product.View policy to GlobalDB RolePolicies table, then place here:
    /// <summary>
    /// Get all products (non-paginated)
    /// </summary>
    /// <returns>List of all products</returns>
    [HttpGet]
    [Authorize(Policy = AppAuthPolicies.OwnerView)]
    [ProducesResponseType(typeof(ListDataResponse<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValueDataResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ValueDataResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ListDataResponse<ProductDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting all products for tenant {TenantId}", _tenantContext.TenantId);

        var query = new GetAllProductsQuery();

        var products = await _queryDispatcher.DispatchAsync(query, cancellationToken);

        return Ok(ListDataResponse<ProductDto>.Success(products, "Products retrieved successfully"));
    }

    /// <summary>
    /// Get paginated products with search and sorting
    /// </summary>
    /// <param name="pageIndex">Page number (1-based)</param>
    /// <param name="pageSize">Number of items per page (max 100)</param>
    /// <param name="searchTerm">Search term (searches Name, SKU, Description)</param>
    /// <param name="sortBy">Sort by field (name, sku, price, stock, createdAt)</param>
    /// <param name="sortDirection">Sort direction (asc, desc)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated list of products</returns>
    [HttpGet("paginated")]
    [Authorize(Policy = AppAuthPolicies.DocumentView)]
    [ProducesResponseType(typeof(PaginatedListResponse<ProductDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PaginatedListResponse<ProductDto>>> GetPaginated(
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string sortDirection = "asc",
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting paginated products: Page {PageIndex}, Size {PageSize}, Search: {SearchTerm}",
            pageIndex, pageSize, searchTerm);

        var query = new GetProductsPaginatedQuery
        {
            PageIndex = pageIndex,
            PageSize = pageSize,
            SearchTerm = searchTerm,
            SortBy = sortBy,
            SortDirection = sortDirection
        };

        var result = await _queryDispatcher.DispatchAsync(query, cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Get product by ID
    /// </summary>
    /// <param name="id">Product ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Product details</returns>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = AppAuthPolicies.ProductView)]
    [ProducesResponseType(typeof(ValueDataResponse<ProductDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValueDataResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<ProductDto>>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting product {ProductId}", id);

        var query = new GetProductByIdQuery
        {
            Id = id
        };

        var product = await _queryDispatcher.DispatchAsync(query, cancellationToken);

        if (product == null)
        {
            return NotFound(ValueDataResponse<ProductDto>.Failure("Product not found"));
        }

        return Ok(ValueDataResponse<ProductDto>.Success(product, "Product retrieved successfully"));
    }

    /// <summary>
    /// Create a new product
    /// </summary>
    /// <param name="request">Product creation request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created product ID</returns>
    [HttpPost]
    [Authorize(Policy = AppAuthPolicies.ProductCreate)]
    [ProducesResponseType(typeof(ValueDataResponse<Guid>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValueDataResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ValueDataResponse<Guid>>> Create(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating product: {ProductName}, SKU: {Sku}", request.Name, request.Sku);

        var command = new CreateProductCommand
        {
            Name = request.Name,
            Description = request.Description,
            Sku = request.Sku,
            CategoryId = request.CategoryId,
            UnitPrice = request.UnitPrice,
            CostPrice = request.CostPrice,
            StockQuantity = request.StockQuantity,
            ReorderLevel = request.ReorderLevel,
            Status = request.Status,
            IsTaxable = request.IsTaxable,
            TaxRate = request.TaxRate,
            ImageUrl = request.ImageUrl,
            Metadata = request.Metadata
        };

        var productId = await _commandDispatcher.DispatchAsync(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = productId },
            ValueDataResponse<Guid>.Success(productId, "Product created successfully"));
    }

    /// <summary>
    /// Update an existing product
    /// </summary>
    /// <param name="id">Product ID</param>
    /// <param name="request">Product update request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success indicator</returns>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = AppAuthPolicies.ProductUpdate)]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValueDataResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<bool>>> Update(
        Guid id,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Updating product {ProductId}", id);

        if (id != request.Id)
        {
            return BadRequest(ValueDataResponse<bool>.Failure("Product ID mismatch"));
        }

        var command = new UpdateProductCommand
        {
            Id = request.Id,
            Name = request.Name,
            Description = request.Description,
            Sku = request.Sku,
            CategoryId = request.CategoryId,
            UnitPrice = request.UnitPrice,
            CostPrice = request.CostPrice,
            StockQuantity = request.StockQuantity,
            ReorderLevel = request.ReorderLevel,
            Status = request.Status,
            IsTaxable = request.IsTaxable,
            TaxRate = request.TaxRate,
            ImageUrl = request.ImageUrl,
            Metadata = request.Metadata
        };

        var success = await _commandDispatcher.DispatchAsync(command, cancellationToken);

        if (!success)
        {
            return NotFound(ValueDataResponse<bool>.Failure("Product not found"));
        }

        return Ok(ValueDataResponse<bool>.Success(true, "Product updated successfully"));
    }

    /// <summary>
    /// Delete a product (soft delete)
    /// </summary>
    /// <param name="id">Product ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success indicator</returns>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = AppAuthPolicies.ProductDelete)]
    [ProducesResponseType(typeof(ValueDataResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValueDataResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ValueDataResponse<bool>>> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Deleting product {ProductId}", id);

        var command = new DeleteProductCommand
        {
            Id = id
        };

        var success = await _commandDispatcher.DispatchAsync(command, cancellationToken);

        if (!success)
        {
            return NotFound(ValueDataResponse<bool>.Failure("Product not found"));
        }

        return Ok(ValueDataResponse<bool>.Success(true, "Product deleted successfully"));
    }
}
