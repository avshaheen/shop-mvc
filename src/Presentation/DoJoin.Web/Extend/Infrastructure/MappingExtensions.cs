using DoJoin.Core.Infrastructure.Mapper;
using DoJoin.Services.Extend.Models;
using DoJoin.Services.Extend.Models.Core.Order;
using DoJoin.Web.Framework.Models;


namespace DoJoin.Web.Extend.Infrastructure.Mapper;

/// <summary>
/// Represents the extensions to map entity to model and vise versa
/// </summary>
public static class MappingExtensions
{
    #region Utilities

    /// <summary>
    /// Execute a mapping from the source object to a new destination object. The source type is inferred from the source object
    /// </summary>
    /// <typeparam name="TDestination">Destination object type</typeparam>
    /// <param name="source">Source object to map from</param>
    /// <returns>Mapped destination object</returns>
    private static TDestination Map<TDestination>(this object source)
    {
        //use AutoMapper for mapping objects
        return AutoMapperConfiguration.Mapper.Map<TDestination>(source);
    }

    /// <summary>
    /// Execute a mapping from the source object to the existing destination object
    /// </summary>
    /// <typeparam name="TSource">Source object type</typeparam>
    /// <typeparam name="TDestination">Destination object type</typeparam>
    /// <param name="source">Source object to map from</param>
    /// <param name="destination">Destination object to map into</param>
    /// <returns>Mapped destination object, same instance as the passed destination object</returns>
    private static TDestination MapTo<TSource, TDestination>(this TSource source, TDestination destination)
    {
        //use AutoMapper for mapping objects
        return AutoMapperConfiguration.Mapper.Map(source, destination);
    }
    #region Model-Entity mapping

    /// <summary>
    /// Execute a mapping from the entity to a new model
    /// </summary>
    /// <typeparam name="TModel">Model type</typeparam>
    /// <param name="entity">Entity to map from</param>
    /// <returns>Mapped model</returns>
    public static TModel ToModel<TModel>(this BaseApiEntity entity) where TModel : BaseDoJoinEntityModel
    {
        ArgumentNullException.ThrowIfNull(entity);

        return entity.Map<TModel>();
    }

    public static TModel ToRequestBodyModel<TModel>(this BaseApiEntity entity) where TModel : RequestBodyModel
    {
        ArgumentNullException.ThrowIfNull(entity);

        return entity.Map<TModel>();
    }
    public static TModel BaseToBase<TModel>(this BaseApiEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return entity.Map<TModel>();
    }
    #endregion
    #endregion


}