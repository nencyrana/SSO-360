using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductLocationType
{
    public class UpdateProductLocationTypeCommand: IRequest<Result>
    {
        public string ProductCode { get; set; }
        public string ProductLocationType { get; set; }
    }
}
