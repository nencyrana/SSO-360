using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Product.DeleteProductBarCode
{
    public class DeleteProductBarCodeCommand : IRequest<Result>
    {
        public int ProductBarCodeId { get; set; }
    }
}
