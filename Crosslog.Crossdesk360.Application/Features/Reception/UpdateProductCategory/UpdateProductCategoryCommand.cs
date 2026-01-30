using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Reception.UpdateProductCategory
{
    public class UpdateProductCategoryCommand: IRequest<Result>
    {
        public string ProductCode { get; set; }
        public int ProductCategory { get; set; }
    }
}
