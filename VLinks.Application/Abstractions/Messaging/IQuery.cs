using MediatR;
using VLinks.Domain.Abstractions;

namespace VLinks.Application.Abstractions.Messaging
{
    public interface IQuery<TResponse> : IRequest<Result<TResponse>>
    {
    }
}
