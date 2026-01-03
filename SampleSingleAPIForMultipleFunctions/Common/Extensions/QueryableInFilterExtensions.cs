using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace SampleSingleAPIForMultipleFunctions.Common.Extensions
{
    public static class QueryableInFilterExtensions
    {
        public static IQueryable<T> WhereInIgnoreCase<T>(
        this IQueryable<T> query,
        IEnumerable<string> values,
        Expression<Func<T, string?>> selector)
        {
            var list = values?.ToList();
            if (list == null || list.Count == 0)
                return query;

            // normalize filter values
            list = list.Select(v => v.ToLower()).ToList();

            var parameter = selector.Parameters[0];
            var property = selector.Body;

            // e.Property != null
            var notNull = Expression.NotEqual(
                property,
                Expression.Constant(null, typeof(string)));

            // e.Property.ToLower()
            var toLowerCall = Expression.Call(
                property,
                typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes)!);

            // list.Contains(e.Property.ToLower())
            var containsCall = Expression.Call(
                Expression.Constant(list),
                nameof(List<string>.Contains),
                Type.EmptyTypes,
                toLowerCall);

            var body = Expression.AndAlso(notNull, containsCall);

            var lambda = Expression.Lambda<Func<T, bool>>(body, parameter);

            return query.Where(lambda);
        }
    }
}
