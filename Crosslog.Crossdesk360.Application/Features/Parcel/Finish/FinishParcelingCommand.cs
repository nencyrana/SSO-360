using Crosslog.Crossdesk360.Common.Shared;
using MediatR;

namespace Crosslog.Crossdesk360.Application.Features.Parcel.Finish
{
    public class FinishParcelingCommand : IRequest<Result>
    {
        public string Identificant { get; set; }
        public int CurrentBurstGlobalId { get; set; }
        public int CustomerId { get; set; }
        public string Zone { get; set; }
        public string OrderNature { get; set; }
        public string PrinterUrl { get; set; }
        public string PrinterParcelName { get; set; }
        public string PrinterDocumentName { get; set; }
        public string PrinterParcelFormat { get; set; }
        public string PrinterA4Name { get; set; }
        public string PrinterSpecialName { get; set; }
        public string PackNumber { get; set; }
        public FinishParcelingResult[] PackEntities { get; set; }
        public ParcelProductResult[] ProductEntities { get; set; }
        public string? CrossDesk360User { get; set; }
        public string? BoxNumber { get; set; }
        public string? CustomerCode { get; set; }
        public string? UserName { get; set; }
        public string? UserPassword { get; set; }
        public string? PrinterDocumentSpeciauxName { get; set; }
        public string? ColisAssurance { get; set; }
        public string? FinColisageAuto { get; set; }
        public string? GenerateDocumentLancement { get; set; }
        public string? PackTotal { get; set; }
        public string? CustomerMail { get; set; }
        public bool? PrintTransaction { get; set; }
        public int? PalletList { get; set; }
        public int? BurstId { get; set; }
        public int? PackingList { get; set; }
        public string? CurrentNumberPack { get; set; }
        public string? BasePreparationColisage { get; set; }
        public Guid? CustomerGuid { get; set; }
    }
    public class ParcelProductResult
    {
        public int Id { get; set; }
        public string ProductCode { get; set; }
        public string BarCode { get; set; }
        public string BarCodeInternal { get; set; }
        public int Quantity { get; set; }
        public ParcelProductComponent[] ProductComponents { get; set; }
        public ParcelProductSerial[] ProductSerials { get; set; }

        public class ParcelProductComponent
        {
            public string ComponentCode { get; set; }
            public int Quantity { get; set; }
            public int CurrentQuantity { get; set; }
        }

        public class ParcelProductSerial
        {
            public string SerialNumber { get; set; }
        }
    }

}
