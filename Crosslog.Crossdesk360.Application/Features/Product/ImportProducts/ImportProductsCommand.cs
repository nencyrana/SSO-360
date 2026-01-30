using Crosslog.Crossdesk360.Common.Shared;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Crosslog.Crossdesk360.Application.Features.Product.ImportProducts
{
    public class ImportProductsCommand:IRequest<Result>
    {
        public string Model {  get; set; }
        public IFormFile File { get; set; }
        public int Type { get; set; }
    }
}
