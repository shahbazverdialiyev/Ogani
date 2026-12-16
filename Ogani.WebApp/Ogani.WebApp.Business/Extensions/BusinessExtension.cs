using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Ogani.WebApp.Business.Mappings.AutoMapper;
using Ogani.WebApp.Business.Services;
using Ogani.WebApp.Business.Services.Interfaces;
using Ogani.WebApp.Business.Services.Storage;
using Ogani.WebApp.Business.Validators.ProductValidators;

namespace Ogani.WebApp.Business.Extensions
{
    public static class BusinessExtension
    {
        public static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            //AutoMapper
            services.AddAutoMapper(typeof(ProductProfile).Assembly);

            //FluentValidation
            ValidatorOptions.Global.LanguageManager.Enabled = false;
            services.AddValidatorsFromAssemblyContaining<ProductCreateValidator>();

            // Authentication
            services.AddScoped<IAuthService, AuthManager>();
            services.AddScoped<IRefreshTokenService, RefreshTokenManager>();

            //Managers
            services.AddScoped<IUserService, AppUserManager>();
            services.AddScoped<IProductService, ProductManager>();
            services.AddScoped<ICategoryService, CategoryManager>();
            services.AddScoped<IDiscountService, DiscountManager>();
            services.AddScoped<IHeroService, HeroManager>();
            services.AddScoped<IContactService, ContactManager>();
            services.AddScoped<ISocialLinkService, SocialLinkManager>();
            services.AddScoped<IUsefulLinkService, UsefulLinkManager>();
            services.AddScoped<IWishlistService, WishlistManager>();
            services.AddScoped<IBasketService, BasketManager>();
            services.AddScoped<IOrderService, OrderManager>();

            //FileService
            services.AddScoped<IFileService, LocalFileService>();

            //EmailService
            services.AddScoped<IEmailService, EmailService>();

            return services;
        }
    }
}
