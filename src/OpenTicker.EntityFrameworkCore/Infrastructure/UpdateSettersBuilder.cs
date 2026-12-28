#if !NET10_0_OR_GREATER
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace OpenTicker.EntityFrameworkCore.Infrastructure
{
    /// <summary>
    /// Gives EF Core 8 and 9 the <c>UpdateSettersBuilder</c> of EF Core 10, so the providers are written once.
    /// It collects the setters into the single expression that the older <c>ExecuteUpdateAsync</c> takes.
    /// </summary>
    internal sealed class UpdateSettersBuilder<TSource>
    {
        private static readonly ParameterExpression Calls = Expression.Parameter(typeof(SetPropertyCalls<TSource>), "calls");
        private Expression _body = Calls;

        public UpdateSettersBuilder<TSource> SetProperty<TProperty>(
            Expression<Func<TSource, TProperty>> property, TProperty value)
        {
            // Reading the value from a closure makes EF Core send it as a parameter instead of a literal.
            Expression<Func<TProperty>> captured = () => value;
            return Add<TProperty>(property, captured.Body);
        }

        public UpdateSettersBuilder<TSource> SetProperty<TProperty>(
            Expression<Func<TSource, TProperty>> property, Expression<Func<TSource, TProperty>> value)
            => Add<TProperty>(property, value);

        internal Expression<Func<SetPropertyCalls<TSource>, SetPropertyCalls<TSource>>> Build()
            => Expression.Lambda<Func<SetPropertyCalls<TSource>, SetPropertyCalls<TSource>>>(_body, Calls);

        private UpdateSettersBuilder<TSource> Add<TProperty>(LambdaExpression property, Expression value)
        {
            _body = Expression.Call(_body, nameof(SetPropertyCalls<TSource>.SetProperty), [typeof(TProperty)], property, value);
            return this;
        }
    }

    internal static class ExecuteUpdateExtensions
    {
        internal static Task<int> ExecuteUpdateAsync<TSource>(this IQueryable<TSource> source,
            Action<UpdateSettersBuilder<TSource>> setters, CancellationToken cancellationToken = default)
        {
            var builder = new UpdateSettersBuilder<TSource>();
            setters(builder);
#if NET9_0_OR_GREATER
            return EntityFrameworkQueryableExtensions.ExecuteUpdateAsync(source, builder.Build(), cancellationToken);
#else
            return RelationalQueryableExtensions.ExecuteUpdateAsync(source, builder.Build(), cancellationToken);
#endif
        }
    }
}
#endif
