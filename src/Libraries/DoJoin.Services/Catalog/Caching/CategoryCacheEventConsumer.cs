using DoJoin.Core.Domain.Catalog;
using DoJoin.Services.Caching;
using DoJoin.Services.Discounts;

namespace DoJoin.Services.Catalog.Caching;

/// <summary>
/// Represents a category cache event consumer
/// </summary>
public partial class CategoryCacheEventConsumer : CacheEventConsumer<Category>
{
    /// <summary>
    /// Clear cache data
    /// </summary>
    /// <param name="entity">Entity</param>
    /// <param name="entityEventType">Entity event type</param>
    /// <returns>A task that represents the asynchronous operation</returns>
    protected override async Task ClearCacheAsync(Category entity, EntityEventType entityEventType)
    {
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.CategoriesByParentCategoryPrefix, entity);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.CategoriesByParentCategoryPrefix, entity.ParentCategoryId);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.CategoriesChildIdsPrefix, entity);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.CategoriesChildIdsPrefix, entity.ParentCategoryId);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.CategoriesHomepagePrefix);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.CategoryBreadcrumbPrefix);
        await RemoveByPrefixAsync(DoJoinCatalogDefaults.CategoryProductsNumberPrefix);
        await RemoveByPrefixAsync(DoJoinDiscountDefaults.CategoryIdsPrefix);

        if (entityEventType == EntityEventType.Delete)
        {
            await RemoveAsync(DoJoinCatalogDefaults.SpecificationAttributeOptionsByCategoryCacheKey, entity);
            await RemoveByPrefixAsync(DoJoinCatalogDefaults.ManufacturersByCategoryWithIdPrefix, entity);
        }

        if (entityEventType == EntityEventType.Delete || !entity.Published)
            await RemoveByPrefixAsync(DoJoinCatalogDefaults.ProductCategoriesByProductWithoutIdPrefix);

        await RemoveAsync(DoJoinDiscountDefaults.AppliedDiscountsCacheKey, nameof(Category), entity);

        await base.ClearCacheAsync(entity, entityEventType);
    }
}