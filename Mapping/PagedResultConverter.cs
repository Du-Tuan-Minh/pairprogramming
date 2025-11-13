using AutoMapper;
using RealTimeCollaborativeApp.Utils;


namespace RealTimeCollaborativeApp.Mapping
{

    public class PagedResultConverter<TSource, TDestination>
        : ITypeConverter<PagedResult<TSource>, PagedResult<TDestination>>
    {
        public PagedResult<TDestination> Convert(
            PagedResult<TSource> source,
            PagedResult<TDestination> destination,
            ResolutionContext context)
        {
            return new PagedResult<TDestination>
            {
                Items = context.Mapper.Map<IEnumerable<TDestination>>(source.Items),
                Page = source.Page,
                PageSize = source.PageSize,
                TotalCount = source.TotalCount
            };
        }
    }
}
