using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Product.GetProductList
{
    public class GetProductListQuery : IRequest<Result>
    {
        public string? Libelle { get; set; }
        public string? ProductAnyCode { get; set; }
        public string? BarCode { get; set; }
        public string? Modele { get; set; }
        public string? ProductCodeExternal { get; set; }
        public string? ProductType { get; set; }
        public int? ProductLifeCycle { get; set; }
        public int? ProductCategory { get; set; }
        public int? ProductStock { get; set; }
        public string? NomFournisseur { get; set; }
        public string? DateDebut { get; set; }
        public string? DateFin { get; set; }
        public bool IsQuickSearch { get; set; } = false;
        public bool IsBarCode { get; set; } = false;
    }

}
