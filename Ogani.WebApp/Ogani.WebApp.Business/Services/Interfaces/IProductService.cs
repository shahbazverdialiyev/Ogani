using Ogani.WebApp.DTOs.Client;
using Ogani.WebApp.DTOs.Client.ProductDTO;
using Ogani.WebApp.DTOs.ProductDTO;

namespace Ogani.WebApp.Business.Services.Interfaces
{
    public interface IProductService : IService<ProductReadDTO, ProductDetailReadDTO, ProductCreateDTO, ProductUpdateDTO>
    {
        Task<IReadOnlyCollection<ProductReadDTO>> GetProductsByCategoryIdAsync(int categoryId);
        Task<IReadOnlyCollection<ProductReadDTO>> GetProductsByDiscountIdAsync(int categoryId);

        Task<PagedResultDTO<ProductCardDTO>> GetProductsForShopAsync(ProductFilterDTO filter, string? userId=null);
        Task<IReadOnlyCollection<ProductCardDTO>> GetFeaturedProductsAsync(string? userId=null);
        Task<IReadOnlyCollection<ProductCardDTO>> GetLatestProductsAsync(string? userId=null);
        Task<ProductDetailDTO> GetProductDetailAsync(int id, string? userId=null);
        Task<IReadOnlyCollection<ProductCardDTO>> GetProductsByCategoryForUIAsync(int id, string? userId=null);
        Task<IReadOnlyCollection<ProductCardDTO>> GetDiscountedProductsAsync(string? userId=null);
    }
}
