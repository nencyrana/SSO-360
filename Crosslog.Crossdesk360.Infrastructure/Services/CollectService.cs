#region Using Directivies
using Crosslog.Crossdesk360.Application.Abstractions;
using Crosslog.Crossdesk360.Application.Features.EasyColis.CheckCollectRequest;
using Crosslog.Crossdesk360.Application.Features.EasyColis.GetCollectes;
using Crosslog.Crossdesk360.Common.Abstractions;
using Crosslog.Crossdesk360.Common.Shared;
using Crosslog.Crossdesk360.Domain.Errors;
using Crosslog.Crossdesk360.Domain.Helpers;
using Crosslog.Crossdesk360.Domain.Models.CarrierPlateform;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using Crosslog.Crossdesk360.Domain.SqlQueries;
using Mapster;
using Mapsy;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Threading;
#endregion

namespace Crosslog.Crossdesk360.Infrastructure.Services
{
    public class CollectService(ICarrierPlateformRepository carrierPlateformRepository,
        IGlobalCustomerRepository repository,
        IGlobalCustomerService globalCustomerService,
        IWsShipmentService wsShipmentService,
        IQuickAccessService quickAccessService,
        IMessageService messageService,
        IMailService mailService,
        ICustomExceptionService customExceptionService) : ICollectService
    {
        public async Task<short> GetBagCountAsync(Guid customerId, CancellationToken cancellationToken)
        {
            short count = await carrierPlateformRepository.GetQuery<Domain.Models.CarrierPlateform.Customer>()
                        .Where(x => x.CustomerId == customerId)
                        .Select(x => x.CollectBagCount)
                        .FirstOrDefaultAsync(cancellationToken) ?? 0;
            return count;
        }

        public async Task<List<UpcomingCollectesResult>> LoadUpcomingCollectsAsync(int customerId,
            Guid customerGuid,
            CancellationToken cancellationToken)
        {
            string collectTime = await globalCustomerService.GetParameterValueAsync(customerId, "collect_time", cancellationToken);

            List<UpcomingCollectesResult> collects = await GetUpcomingCollectesAsync(customerGuid, cancellationToken);

            if (!string.IsNullOrEmpty(collectTime))
            {
                await HandleAutoCollectAsync(customerGuid, collects, collectTime.Substring(0, 2), cancellationToken);
                collects = await GetUpcomingCollectesAsync(customerGuid, cancellationToken);
            }

            return collects;
        }

        public async Task<List<UpcomingCollectesResult>> GetUpcomingCollectesAsync(Guid customerId, CancellationToken cancellationToken)
        {

            DateTime input = DateTime.Now;
            int delta = DayOfWeek.Monday - input.DayOfWeek;
            DateTime monday = input.AddDays(delta);
            DateTime startDate = monday.AddDays(-7).Date;
            DateTime endDate = startDate.AddDays(21);

            SqlBuilder sqlBuilder = EasyColisQueries.GetUpcomingCollectesSQL(customerId, startDate, endDate);

            string sql = sqlBuilder.ToSql().Replace("`", "", StringComparison.InvariantCulture);

            List<CollectResult> upcomingCollectes = await carrierPlateformRepository
                .GetSqlQuery<CollectResult>(sql, sqlBuilder.GetMsSqlParams())
                .ToListAsync(cancellationToken);

            if (upcomingCollectes == null || upcomingCollectes.Count == 0)
                return new List<UpcomingCollectesResult>();
            List<string> collectNumbers = upcomingCollectes
                .Where(x => !string.IsNullOrEmpty(x.CollectNumber))
                .Select(x => x.CollectNumber!)
                .Distinct()
                .ToList();

            List<CollectParcelResult> collectParcels = await carrierPlateformRepository.GetQuery<Domain.Models.CarrierPlateform.CollectParcel>()
                .Where(x => x.CustomerId == customerId && collectNumbers.Contains(x.CollectNumber))
                .Select(x => new CollectParcelResult
                {
                    CollectParcelId = x.CollectParcelId,
                    CustomerId = x.CustomerId,
                    CollectNumber = x.CollectNumber,
                    TrackingNumber = x.TrackingNumber,
                    DocumentFormat = x.DocumentFormat,
                    DocumentId = x.DocumentId
                })
                .ToListAsync(cancellationToken);

            List<UpcomingCollectesResult> result = upcomingCollectes.Select(collect => new UpcomingCollectesResult
            {
                Collect = collect,
                ServiceName = collect.ServiceName ?? string.Empty,
                CollectParcels = collectParcels
                    .Where(parcel => parcel.CollectNumber == collect.CollectNumber)
                    .ToList()
            }).ToList();

            return result;
        }

        public async Task HandleAutoCollectAsync(Guid customerId, List<UpcomingCollectesResult> collects,
        string hours,
            CancellationToken cancellationToken)
        {
            DateTime input = DateTime.Now;
            int delta = DayOfWeek.Monday - input.DayOfWeek;
            DateTime monday = input.AddDays(delta);

            Customer? carrierCustomer = await carrierPlateformRepository.GetQuery<Domain.Models.CarrierPlateform.Customer>()
                                  .FirstOrDefaultAsync(x => x.CustomerId == customerId, cancellationToken);

            Establishment? establishment = await carrierPlateformRepository.GetQuery<Domain.Models.CarrierPlateform.Establishment>()
                                .FirstOrDefaultAsync(x => x.EstablishmentId == carrierCustomer!.EstablishmentId, cancellationToken);

            List<Domain.Models.CarrierPlateform.Collect> addCollects = new List<Collect> ();

            for (int day = 0; day < 14; day++)
            {
                DateTime collectDate = DateTime.Parse(monday.AddDays(day).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) + " " + hours + ":00", CultureInfo.InvariantCulture);

                if (collectDate.Date > DateTime.Now.Date && collectDate.DayOfWeek != DayOfWeek.Saturday && collectDate.DayOfWeek != DayOfWeek.Sunday)
                {
                    if (collects.Exists(x => x.Collect.StartDate == collectDate))
                    {
                        continue;
                    }

                    (DateTime startDate, DateTime endDate) =await GetTimeSlotRange(collectDate, $"h/{(int.Parse(hours, CultureInfo.InvariantCulture) + 2).ToString(CultureInfo.InvariantCulture)}h" ,cancellationToken);

                    Domain.Models.CarrierPlateform.Collect collect = new Domain.Models.CarrierPlateform.Collect
                    {
                        CollectId = Guid.NewGuid(),
                        CollectNumber = GenerateCollectNumberByDate(collectDate),
                        CustomerId = customerId,
                        CarrierServiceCode = "50",
                        StartDate = startDate,
                        EndDate = endDate,
                        Quantity = 2,
                        Weight = 16,
                        Type = 1,
                        ContactName = establishment!.ContactName ?? string.Empty,
                        Address1 = establishment.Address1,
                        Address2 = establishment.Address2 ?? string.Empty,
                        Address3 = establishment.Address3 ?? string.Empty,
                        ZipCode = establishment.PostalCode,
                        City = establishment.City,
                        PhoneNumber = establishment.PhoneNumber?.Replace(" ", "", StringComparison.InvariantCulture) ?? string.Empty,
                        CountryCode = "FR",
                        CancelAttempt = 0,
                        RequestId = Guid.NewGuid(),
                        State = 1,
                        CompanyName = string.Empty

                    };

                    addCollects.Add(collect);
                }
            }

            if (addCollects.Count > 0) await carrierPlateformRepository.AddAsync(addCollects, cancellationToken: cancellationToken);
        }

        private static string GenerateCollectNumberByDate(DateTime collectDate)
        {
            return $"{collectDate.Year.ToString(CultureInfo.InvariantCulture)}{collectDate.Month.ToString(CultureInfo.InvariantCulture)}{collectDate.Day.ToString(CultureInfo.InvariantCulture)}";
        }

        private async Task<(DateTime StartDate, DateTime EndDate)> GetTimeSlotRange(DateTime collectDate, string slot,CancellationToken cancellationToken)
        {
            int startHour = 0, endHour = 0;

            if (string.IsNullOrWhiteSpace(slot))
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                {
                    { "[paramName]", nameof(slot) }
                };

                throw await customExceptionService.ThrowCustomExceptionAsync(
                    ClientErrors.MandatoryFieldMissing,
                    errorParams,
                    cancellationToken
                );

            }

            string[] hours = slot.Replace("h", "",StringComparison.OrdinalIgnoreCase).Split('/');

            if (hours.Length != 2 ||
                !int.TryParse(hours[0], out startHour) ||
                !int.TryParse(hours[1], out endHour))
            {
                Dictionary<string, string> errorParams = new Dictionary<string, string>
                {
                    { "[paramName]", nameof(slot) }
                };

                throw await customExceptionService.ThrowCustomExceptionAsync(
                    ClientErrors.InvalidSlotFormat,
                    errorParams,
                    cancellationToken
                );

            }

            DateTime dateOnly = collectDate.Date;

            DateTime startDate = dateOnly.AddHours(startHour);
            DateTime endDate = dateOnly.AddHours(endHour);

            return (startDate, endDate);
        }

        public async Task<EstablishmentResult> GetEstablishmentAsync(Guid customerId, CancellationToken cancellationToken)
        {
            SqlBuilder sqlBuilder = EasyColisQueries.GetEstablishmentByCustomerIdSQL(customerId);

            string sql = sqlBuilder.ToSql().Replace("`", "", StringComparison.InvariantCulture);

            EstablishmentResult? establishment = await carrierPlateformRepository.GetSqlQuery<EstablishmentResult>(sql
                                , sqlBuilder.GetMsSqlParams())
                                .FirstOrDefaultAsync(cancellationToken);

            return establishment!;
        }

        public async Task<List<XLCollectionReturnV2Result>> CheckCollectRequestAsync(
            Guid customerGuid,
            int customerId,
            CheckCollectRequestQuery request,
            CancellationToken cancellationToken)
        {
            Guid brandId = await carrierPlateformRepository.GetQuery<Brand>()
                                 .Where(x => x.CustomerId == customerGuid)
                                 .Select(x => x.BrandId)
                                 .FirstOrDefaultAsync(cancellationToken);

            AvailableSlotsV2SoapRequest availableSlotsRequestEntityV2 = new AvailableSlotsV2SoapRequest();
            availableSlotsRequestEntityV2.PickupDate = DateTime.ParseExact(request.Date, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            availableSlotsRequestEntityV2.TotalWeight = request.TotalWeight;
            availableSlotsRequestEntityV2.TotalQuantity = request.NoOfPackages;
            availableSlotsRequestEntityV2.CarrierCode = "50";
            availableSlotsRequestEntityV2.BrandId = brandId;
            availableSlotsRequestEntityV2.SpecialInstruction = string.Empty;

            short typeCollect = 2;

            EstablishmentResult establishmentToCollectV2 = new EstablishmentResult();
            establishmentToCollectV2.Address1 = request.Address1;
            establishmentToCollectV2.Address2 = request.Address2;
            establishmentToCollectV2.Address3 = string.Empty;
            establishmentToCollectV2.PostalCode = request.PostalCode;
            establishmentToCollectV2.City = request.City;
            establishmentToCollectV2.CountryCode = "FR";
            establishmentToCollectV2.ContactName = request.ContactName;
            establishmentToCollectV2.PhoneNumber = request.PhoneNumber;
            establishmentToCollectV2.Name = request.CompanyName;

            string? collectTimeComment = await carrierPlateformRepository.GetQuery<EstablishmentCollect>()
                                                         .Where(x => x.BrandId == brandId)
                                                         .Select(x => x.CollectTimeComment)
                                                         .FirstOrDefaultAsync(cancellationToken);

            if (!string.IsNullOrEmpty(collectTimeComment))
            {
                availableSlotsRequestEntityV2.SpecialInstruction += collectTimeComment;
            }
            if (availableSlotsRequestEntityV2.SpecialInstruction.Length > 255)
            {
                availableSlotsRequestEntityV2.SpecialInstruction = availableSlotsRequestEntityV2.SpecialInstruction.Substring(0, 255);
            }

            ShipmentResult? shipmentDetails = await quickAccessService.GetShipmentCredentialsAsync(customerId, cancellationToken);
            List<XLCollectionReturnV2Result> xLCollectionReturnV2 = await wsShipmentService.GetAvailableSlotsV2Async(shipmentDetails!,
                availableSlotsRequestEntityV2,
                establishmentToCollectV2,
                typeCollect,cancellationToken);

            return xLCollectionReturnV2;
        }
        public async Task<string> ValidatePickupRequestAsync(int customerId, Guid collectTemporaryId, CancellationToken cancellationToken)
        {
            ShipmentResult? shipmentDetails = await quickAccessService.GetShipmentCredentialsAsync(customerId, cancellationToken);

            CollectRetailResult collectRetail = await wsShipmentService.CreateCollectAsync(shipmentDetails!, collectTemporaryId, 2);

            return collectRetail.CollectNumber;
        }

        public async Task<string> UpdateBagCountAsync(Guid customerGuid, int customerId, short quantity, CancellationToken cancellationToken)
        {
            CustomerInfoResult? currentCustomer = await globalCustomerService.GetCustomerByIdAsync(customerId, cancellationToken);
            Customer? customer = await carrierPlateformRepository.GetQuery<Customer>()
                                .FirstOrDefaultAsync(x => x.CustomerId == customerGuid, cancellationToken);

            customer!.CollectBagCount = (short?)((customer.CollectBagCount ?? 0) + quantity);
            await carrierPlateformRepository.UpdateAsync(customer, cancellationToken: cancellationToken);

            await UpdateCustomerBagCountAsync(customerGuid, quantity, cancellationToken);

            MailRequest mailRequest = new MailRequest
            {
                ToEmails = ["easycolis@crosslog.fr"],
                CCEmails = ["service.client@crosslog.fr"],
                Subject = $"[Sacs de collecte {currentCustomer?.Code ?? string.Empty}] Commande de {quantity}  sacs",
                Body = $"Le client {currentCustomer?.Name ?? string.Empty} a commandé  {quantity} sacs de collecte. Merci de faire le nécessaire sans tarder."
            };

            await mailService.SendEmailAsync(mailRequest);

            EstablishmentResult warehouse = await GetEstablishmentAsync(customerGuid, cancellationToken);

            string message = await messageService.GetLocalizedMessageAsync(SuccessResult.CollectOrderTaken, cancellationToken);
            message = message.Replace("{warehouse_name}", warehouse.Name, StringComparison.InvariantCulture)
                     .Replace("{address}", warehouse.Address1, StringComparison.InvariantCulture)
                     .Replace("{postal_code}", warehouse.PostalCode, StringComparison.InvariantCulture)
                     .Replace("{city}", warehouse.City, StringComparison.InvariantCulture);

            return message;
        }

        private async Task UpdateCustomerBagCountAsync(Guid customerGuid, short quantity, CancellationToken cancellationToken)
        {
                Customer? customer = await carrierPlateformRepository.GetQuery<Customer>().FirstOrDefaultAsync(x => x.CustomerId == customerGuid, cancellationToken);

                customer!.CollectBagCount = (short?)((customer.CollectBagCount ?? 0) + quantity);
                await carrierPlateformRepository.UpdateAsync(customer, cancellationToken: cancellationToken);
           
         }

        public async Task<List<CollectParcelResult>> GetCollectLabelsAsync(Guid customerId, string collectNumber, CancellationToken cancellationToken)
        {
            List<CollectParcel> collectParcels = await carrierPlateformRepository.GetQuery<CollectParcel>()
                                                       .AsNoTracking()
                                                       .Where(x => x.CustomerId == customerId && x.CollectNumber == collectNumber)
                                                       .ToListAsync(cancellationToken);

            return collectParcels.AdaptTo<List<CollectParcelResult>>();
        }

        public async Task<Result> DeleteCollectAsync(Guid customerGuid, int customerId, string collectNumber, CancellationToken cancellationToken)
        {
            return await repository.ExecuteInTransactionAsync<Result>(async () =>
            {
                Collect? collect = await carrierPlateformRepository.GetQuery<Collect>()
                              .Where(x => x.CollectNumber == collectNumber && x.CustomerId == customerGuid)
                              .FirstOrDefaultAsync(cancellationToken);

                ShipmentResult? cred = await quickAccessService.GetShipmentCredentialsAsync(customerId, cancellationToken);

                Result result = await wsShipmentService.CancelCollectV2Async(cred!, collect!.CollectId, collect.Type);
                if (result.IsFailure)
                    return result;

                List<CollectParcel> collectParcels = await carrierPlateformRepository.GetQuery<CollectParcel>()
                                                     .Where(x => x.CollectNumber == collectNumber && x.CustomerId == customerGuid)
                                                     .ToListAsync(cancellationToken);

                if (collectParcels.Count > 0)
                {
                    await UpdateCustomerBagCountAsync(customerGuid, (short)collectParcels.Count, cancellationToken);
                    await carrierPlateformRepository.RemoveRangeAsync<CollectParcel>(collectParcels, cancellationToken: cancellationToken);
                }

                string message = await messageService.GetLocalizedMessageAsync(SuccessResult.CollectionCancelled, cancellationToken);
                return Result.Success(message: message.Replace("{collect_number}", collectNumber, StringComparison.InvariantCulture));
            }, cancellationToken);
         }

    }
}
