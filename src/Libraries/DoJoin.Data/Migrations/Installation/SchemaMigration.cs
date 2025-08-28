using FluentMigrator;
using DoJoin.Core.Domain.Affiliates;
using DoJoin.Core.Domain.Blogs;
using DoJoin.Core.Domain.Catalog;
using DoJoin.Core.Domain.Common;
using DoJoin.Core.Domain.Configuration;
using DoJoin.Core.Domain.Customers;
using DoJoin.Core.Domain.Directory;
using DoJoin.Core.Domain.Discounts;
using DoJoin.Core.Domain.Forums;
using DoJoin.Core.Domain.Gdpr;
using DoJoin.Core.Domain.Localization;
using DoJoin.Core.Domain.Logging;
using DoJoin.Core.Domain.Media;
using DoJoin.Core.Domain.Messages;
using DoJoin.Core.Domain.News;
using DoJoin.Core.Domain.Orders;
using DoJoin.Core.Domain.Polls;
using DoJoin.Core.Domain.ScheduleTasks;
using DoJoin.Core.Domain.Security;
using DoJoin.Core.Domain.Seo;
using DoJoin.Core.Domain.Shipping;
using DoJoin.Core.Domain.Stores;
using DoJoin.Core.Domain.Tax;
using DoJoin.Core.Domain.Topics;
using DoJoin.Core.Domain.Vendors;
using DoJoin.Data.Extensions;

namespace DoJoin.Data.Migrations.Installation;

[DoJoinSchemaMigration("2020/01/31 11:24:16:2551771", "DoJoin.Data base schema", MigrationProcessType.Installation)]
public class SchemaMigration : ForwardOnlyMigration
{
    /// <summary>
    /// Collect the UP migration expressions
    /// <remarks>
    /// We use an explicit table creation order instead of an automatic one
    /// due to problems creating relationships between tables
    /// </remarks>
    /// </summary>
    public override void Up()
    {
        Create.TableFor<AddressAttribute>();
        Create.TableFor<AddressAttributeValue>();
        Create.TableFor<GenericAttribute>();
        Create.TableFor<SearchTerm>();
        Create.TableFor<Country>();
        Create.TableFor<Currency>();
        Create.TableFor<MeasureDimension>();
        Create.TableFor<MeasureWeight>();
        Create.TableFor<StateProvince>();
        Create.TableFor<Address>();
        Create.TableFor<Affiliate>();
        Create.TableFor<Language>();
        Create.TableFor<CustomerAttribute>();
        Create.TableFor<CustomerAttributeValue>();
        Create.TableFor<Customer>();
        Create.TableFor<CustomerPassword>();
        Create.TableFor<CustomerAddressMapping>();
        Create.TableFor<CustomerRole>();
        Create.TableFor<CustomerCustomerRoleMapping>();
        Create.TableFor<ExternalAuthenticationRecord>();
        Create.TableFor<CheckoutAttribute>();
        Create.TableFor<CheckoutAttributeValue>();
        Create.TableFor<ReturnRequestAction>();
        Create.TableFor<ReturnRequest>();
        Create.TableFor<ReturnRequestReason>();
        Create.TableFor<ProductAttribute>();
        Create.TableFor<PredefinedProductAttributeValue>();
        Create.TableFor<ProductTag>();
        Create.TableFor<Product>();
        Create.TableFor<ProductTemplate>();
        Create.TableFor<BackInStockSubscription>();
        Create.TableFor<RelatedProduct>();
        Create.TableFor<ReviewType>();
        Create.TableFor<SpecificationAttributeGroup>();
        Create.TableFor<SpecificationAttribute>();
        Create.TableFor<ProductAttributeCombination>();
        Create.TableFor<ProductAttributeCombinationPicture>();
        Create.TableFor<ProductAttributeMapping>();
        Create.TableFor<ProductAttributeValue>();
        Create.TableFor<ProductAttributeValuePicture>();
        Create.TableFor<Order>();
        Create.TableFor<OrderItem>();
        Create.TableFor<RewardPointsHistory>();
        Create.TableFor<GiftCard>();
        Create.TableFor<GiftCardUsageHistory>();
        Create.TableFor<OrderNote>();
        Create.TableFor<RecurringPayment>();
        Create.TableFor<RecurringPaymentHistory>();
        Create.TableFor<ShoppingCartItem>();
        Create.TableFor<Store>();
        Create.TableFor<StoreMapping>();
        Create.TableFor<LocaleStringResource>();
        Create.TableFor<LocalizedProperty>();
        Create.TableFor<BlogPost>();
        Create.TableFor<BlogComment>();
        Create.TableFor<Category>();
        Create.TableFor<CategoryTemplate>();
        Create.TableFor<ProductCategory>();
        Create.TableFor<CrossSellProduct>();
        Create.TableFor<Manufacturer>();
        Create.TableFor<ManufacturerTemplate>();
        Create.TableFor<ProductManufacturer>();
        Create.TableFor<ProductProductTagMapping>();
        Create.TableFor<ProductReview>();
        Create.TableFor<ProductReviewHelpfulness>();
        Create.TableFor<ProductReviewReviewTypeMapping>();
        Create.TableFor<SpecificationAttributeOption>();
        Create.TableFor<ProductSpecificationAttribute>();
        Create.TableFor<TierPrice>();
        Create.TableFor<Warehouse>();
        Create.TableFor<DeliveryDate>();
        Create.TableFor<ProductAvailabilityRange>();
        Create.TableFor<Shipment>();
        Create.TableFor<ShipmentItem>();
        Create.TableFor<ShippingMethod>();
        Create.TableFor<ShippingMethodCountryMapping>();
        Create.TableFor<ProductWarehouseInventory>();
        Create.TableFor<StockQuantityHistory>();
        Create.TableFor<Download>();
        Create.TableFor<Picture>();
        Create.TableFor<PictureBinary>();
        Create.TableFor<ProductPicture>();
        Create.TableFor<Video>();
        Create.TableFor<ProductVideo>();
        Create.TableFor<Setting>();
        Create.TableFor<Discount>();
        Create.TableFor<DiscountCategoryMapping>();
        Create.TableFor<DiscountProductMapping>();
        Create.TableFor<DiscountRequirement>();
        Create.TableFor<DiscountUsageHistory>();
        Create.TableFor<DiscountManufacturerMapping>();
        Create.TableFor<PrivateMessage>();
        Create.TableFor<ForumGroup>();
        Create.TableFor<Forum>();
        Create.TableFor<ForumTopic>();
        Create.TableFor<ForumPost>();
        Create.TableFor<ForumPostVote>();
        Create.TableFor<ForumSubscription>();
        Create.TableFor<GdprConsent>();
        Create.TableFor<GdprLog>();
        Create.TableFor<ActivityLogType>();
        Create.TableFor<ActivityLog>();
        Create.TableFor<Log>();
        Create.TableFor<Campaign>();
        Create.TableFor<EmailAccount>();
        Create.TableFor<MessageTemplate>();
        Create.TableFor<NewsLetterSubscription>();
        Create.TableFor<QueuedEmail>();
        Create.TableFor<NewsItem>();
        Create.TableFor<NewsComment>();
        Create.TableFor<Poll>();
        Create.TableFor<PollAnswer>();
        Create.TableFor<PollVotingRecord>();
        Create.TableFor<AclRecord>();
        Create.TableFor<PermissionRecord>();
        Create.TableFor<PermissionRecordCustomerRoleMapping>();
        Create.TableFor<UrlRecord>();
        Create.TableFor<ScheduleTask>();
        Create.TableFor<TaxCategory>();
        Create.TableFor<TopicTemplate>();
        Create.TableFor<Topic>();
        Create.TableFor<Vendor>();
        Create.TableFor<VendorAttribute>();
        Create.TableFor<VendorAttributeValue>();
        Create.TableFor<VendorNote>();
    }
}