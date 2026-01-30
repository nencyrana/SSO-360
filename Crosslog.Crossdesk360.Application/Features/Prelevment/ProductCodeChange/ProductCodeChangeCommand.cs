using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Results;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Prelevment.ProductCodeChange
{
    public class ProductCodeChangeCommand : IRequest<Result>
    {
        public string ProductCode { get; set; }
        public int BurstId { get; set; }
        public string Emplacement {  get; set; }
    }
}
