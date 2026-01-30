using Crosslog.Crossdesk360.Application.Features.Order.CreateOrder;
using Crosslog.Crossdesk360.Application.Features.Order.GetOrders;
using Crosslog.Crossdesk360.Domain.Models;
using Crosslog.Crossdesk360.Domain.RequestModels;
using Crosslog.Crossdesk360.Domain.Results;
using Crosslog.Crossdesk360.Domain.Shared;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using static Crosslog.Crossdesk360.Application.Features.Order.GetOrders.GetOrdersResult;

namespace Crosslog.Crossdesk360.Infrastructure.Utilities
{
    public static class OrderHelper
    {
        public static bool IntegrationRuleValid(int value, string operatorValue, int compareValue)
        {
            switch (operatorValue)
            {
                case "=":
                    return value == compareValue;
                case ">":
                    return value > compareValue;
                case "<":
                    return value < compareValue;
                case "<>":
                    return value != compareValue;
            }
            return false;
        }

        public static string ConvertToAnsiAndFormat(string utf8Text)
        {
            string ansiText = utf8Text;
            if (!string.IsNullOrEmpty(utf8Text))
            {
                byte[] utf8Bytes = Encoding.UTF8.GetBytes(utf8Text);
                byte[] ansiBytes = Encoding.Convert(Encoding.UTF8, Encoding.GetEncoding("Windows-1252"), utf8Bytes);
                ansiText = Encoding.GetEncoding("Windows-1252").GetString(ansiBytes);
                ansiText = Regex.Replace(ansiText, @"[^a-zA-Z0-9\s+]", "");
                ansiText = ansiText.Replace("*", "");
            }
            return ansiText;
        }

        public static string GetBrand(string code)
        {
            if (code == "SMC")
            {
                return "SMCP";
            }
            if (code == "CLP")
            {
                return "CLAUDIEPIERLOT";
            }
            if (code == "SDR")
            {
                return "SANDRO";
            }
            if (code == "MJE")
            {
                return "MAJE";
            }
            return "";
        }

        public static void ManageAutomaticPrice(OrderLineResult lineResult, bool isDefaultPrice)
        {
            if (lineResult == null) return;

            if (lineResult.UnitPriceTTC == 0 && isDefaultPrice)
            {
                lineResult.UnitPriceHT = 0.01m;
                lineResult.UnitPriceTTC = 0.01m;
            }
        }

        public static bool IntegrationRuleValid(decimal value, string operatorValue, decimal compareValue)
        {
            switch (operatorValue)
            {
                case "=":
                    return value == compareValue;
                case ">":
                    return value > compareValue;
                case "<":
                    return value < compareValue;
                case "<>":
                    return value != compareValue;
            }
            return false;
        }

        public static bool IntegrationRuleValid(string value, string operatorValue, string compareValue)
        {
            if (value == null)
            {
                value = "";
            }

            switch (operatorValue)
            {
                case "=":
                    return String.Compare(value, compareValue, true) == 0;
                case "<>":
                    return String.Compare(value, compareValue, true) != 0;
                case "%":
                    return value.IndexOf(compareValue, StringComparison.OrdinalIgnoreCase) > -1;
                case "!%":
                    return value.IndexOf(compareValue, StringComparison.OrdinalIgnoreCase) == -1;
                case "=%":
                    return value.StartsWith(compareValue, StringComparison.CurrentCultureIgnoreCase);
                case "?":
                    foreach (string splitValue in compareValue.Split(',', ';', '|'))
                    {
                        if (String.Compare(value, splitValue, true, CultureInfo.InvariantCulture) == 0)
                        {
                            return true;
                        }
                    }
                    return false;
                case "!?":
                    foreach (string splitValue in compareValue.Split(',', ';', '|'))
                    {
                        if (String.Compare(value, splitValue, true) == 0)
                        {
                            return false;
                        }
                    }
                    return true;
            }
            return false;
        }

        public static TransportPlanEvaluatedResult BuildTransportPlanEvaluatedEntity(GetOrdersResult customerOrderEntity, bool userInterface)
        {
            TransportPlanEvaluatedResult transportPlanEvaluatedEntity = new TransportPlanEvaluatedResult();

            decimal? productsWeight = customerOrderEntity!.Lines
                .Join(
                    customerOrderEntity.Products,
                    line => line.ProductId,
                    product => product.ProductId,
                    (line, product) => new
                    {
                        Weight = product.CalculatedWeight != 0 ? product.CalculatedWeight : product.Weight,
                        line.Quantity
                    }
                )
                .Sum(x => x.Weight * x.Quantity);

            //General
            transportPlanEvaluatedEntity.CustomerId = customerOrderEntity.CustomerId;
            transportPlanEvaluatedEntity.CmsCarrierServiceCode = customerOrderEntity.CarrierCode;
            transportPlanEvaluatedEntity.BrandCode = customerOrderEntity.BrandCode;
            transportPlanEvaluatedEntity.LanguageCode = customerOrderEntity.Language;

            //Delivery Address
            transportPlanEvaluatedEntity.City = customerOrderEntity.DeliveryAddress.City;
            transportPlanEvaluatedEntity.Zipcode = customerOrderEntity.DeliveryAddress.ZipCode;
            transportPlanEvaluatedEntity.CountryCode = customerOrderEntity.DeliveryAddress.Country;
            transportPlanEvaluatedEntity.HavePhone = !String.IsNullOrEmpty(customerOrderEntity.DeliveryAddress.MobilePhone);
            transportPlanEvaluatedEntity.HaveMail = !String.IsNullOrEmpty(customerOrderEntity.DeliveryAddress.Email);
            transportPlanEvaluatedEntity.HaveCompany = !String.IsNullOrEmpty(customerOrderEntity.DeliveryAddress.CorporateName);
            transportPlanEvaluatedEntity.Incoterm = customerOrderEntity.BillingAttribute.DdpFlag;

            //Content
            transportPlanEvaluatedEntity.Weight = productsWeight;
            transportPlanEvaluatedEntity.Price = customerOrderEntity.BillingAttribute.TotalItems;
            transportPlanEvaluatedEntity.OrderLinesCount = customerOrderEntity.Lines.Count;
            transportPlanEvaluatedEntity.OrderNatureCode = customerOrderEntity.Nature;
            transportPlanEvaluatedEntity.ProductsCount = customerOrderEntity.Products.Count;
            transportPlanEvaluatedEntity.ProductCodes = customerOrderEntity.Products.Select(x => x.ProductCode).ToList();
            transportPlanEvaluatedEntity.ProductNatureCodes = customerOrderEntity.Products.Select(x => x.Nature).Where(value => !string.IsNullOrEmpty(value)).ToList();
            transportPlanEvaluatedEntity.ProductFamilyCodes = customerOrderEntity.Products.Select(x => x.Family).Where(value => !string.IsNullOrEmpty(value)).ToList();
            transportPlanEvaluatedEntity.ProductSizes = customerOrderEntity.Products.Select(x => x.Size).Where(value => !string.IsNullOrEmpty(value)).ToList();
            transportPlanEvaluatedEntity.ProductCategoryCodes = customerOrderEntity.Products.Select(x => x.ProductTypeCategory).Where(value => !string.IsNullOrEmpty(value)).ToList();

            //System
            transportPlanEvaluatedEntity.IsManualOrder = userInterface;
            transportPlanEvaluatedEntity.IsNewOder = true;
            transportPlanEvaluatedEntity.IsPacking = false;


            return transportPlanEvaluatedEntity;
        }

        public static bool BankHoliday(DateTime date)
        {
            if ((date.Day == 1 && date.Month == 1) ||
                (date.Day == 1 && date.Month == 5) ||
                (date.Day == 8 && date.Month == 5) ||
                (date.Day == 21 && date.Month == 5) ||
                (date.Day == 14 && date.Month == 7) ||
                (date.Day == 15 && date.Month == 8) ||
                (date.Day == 1 && date.Month == 11) ||
                (date.Day == 11 && date.Month == 11) ||
                (date.Day == 25 && date.Month == 12)
                )
            {
                return true;
            }

            if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
            {
                return true;
            }

            return false;
        }
        public static string NormalizeBillType(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return code;

            switch (code.ToUpperInvariant())
            {
                case "A":
                    return "0";
                case "B":
                    return "1";
                case "9":
                    return "4";
                case "6":
                case "E":
                    return "5";
                case "8":
                    return "D";
                default:
                    return code;
            }
        }

        public static void ApplyRoleBasedQueryAdjustments(GetOrdersQuery query,
                            List<string> roles,
                            UserInfoResult? authenticationUser)
        {
            if (roles.Contains(AppConsts.Roles.SHIP_FROM_STORE) && authenticationUser != null)
            {
                query.BrandCode = authenticationUser.Brand;
            }

            if (!roles.Contains(AppConsts.Roles.EasyInjectManager))
            {
                query.HouseAirWaybillCode = query.Facture;
                query.Facture = string.Empty;
            }

            if (roles.Contains(AppConsts.Roles.EASY_COLIS_LIGHT))
            {
                query.ShowBrand = 1;
            }
        }

        public static (string sender, string subject, string body, string recipient) BuildClaimPersonalizedDefaultMail(
        SendClaimMailRequest request,
        string userName,
        IReadOnlyList<ClaimRecipient> claimRecipients)
        {
            string sender = "Litige@crosslog.fr";
            string subject = $"[LITIGE {request.CustomerCode} {request.LitigeNumber}] " +
                             $"Commande : {request.Order.Language} {request.Order.OrderNumber} - {request.ClaimNature.Label}";

            string recipient = request.MessageType == 0
                ? claimRecipients.First(x => x.ClaimRecipientId == request.ClaimNature.ClaimRecipientId!.Value).Email
                : (request.AuthorLogin != userName
                    ? request.AuthorEmail
                    : claimRecipients.First(x => x.ClaimRecipientId == request.ClaimNature.ClaimRecipientId!.Value).Email);

            string body = request.MessageType == 0
                ? $"Bonjour,<br><br>Un nouveau litige vient d'être créé dans <a href='http://mobile.crossdesk.com/'>Crossdesk</a>."
                : $"Bonjour,<br><br>Le litige {request.LitigeNumber} a reçu une réponse dans <a href='http://mobile.crossdesk.com/'>Crossdesk</a>.";

            body += $"<br>Auteur : {userName}" +
                    $"<br>Commande : {request.Order.OrderNumber}" +
                    $"<br>Type : {request.ClaimNature.Label}";

            if (!string.IsNullOrEmpty(request.ExternalReference))
                body += $"<br>Ref:SFSC: {request.ExternalReference}";
            if (!string.IsNullOrEmpty(request.LitigeState))
                body += $"<br>Statut : {request.LitigeState}";

            body += $"<br><br>Message : <br>{request.Comment}";

            if (request.MessageType == 2)
                body += "<br><br><b>Le litige est clos</b>";

            return (sender, subject, body, recipient);
        }

        public static string BuildClaimPersonalizedSmcpBody(string intro, SendClaimMailRequest request, string userName, string link)
        {
            var body = new StringBuilder();
            body.AppendLine($"Bonjour,<br><br>{intro} dans <a href='{link}'>Crossdesk</a>.");
            body.AppendLine($"<br>Auteur : {userName}");
            body.AppendLine($"<br>Numéro : {request.LitigeNumber}");
            body.AppendLine($"<br>Commande : {request.Order.OrderNumber}");
            body.AppendLine($"<br>Type : {request.ClaimNature.Label}");
            if (!string.IsNullOrEmpty(request.ExternalReference))
                body.AppendLine($"<br>Ref:SFSC: {request.ExternalReference}");
            body.AppendLine($"<br><br>Message : <br>{request.Comment}");
            return body.ToString();
        }

        public static string BuildClaimPersonalizedSmcpResponseBody(SendClaimMailRequest request, string userName, string link)
        {
            var body = new StringBuilder();
            body.AppendLine($"Bonjour,<br><br>Le litige {request.LitigeNumber} a reçu une réponse dans <a href='{link}'>Crossdesk</a>.");
            body.AppendLine($"<br>Auteur : {userName}");
            body.AppendLine($"<br>Commande : {request.Order.OrderNumber}");
            body.AppendLine($"<br>Type : {request.ClaimNature.Label}");

            if (!string.IsNullOrEmpty(request.ExternalReference))
                body.AppendLine($"<br>Ref:SFSC: {request.ExternalReference}");

            if (!string.IsNullOrEmpty(request.LitigeState))
            {
                body.AppendLine($"<br>Statut : {request.LitigeState}");
            }

            body.AppendLine($"<br><br>Message : <br>{request.Comment}");
            if (request.MessageType == 2)
                body.AppendLine("<br><br><b>Le litige est clos</b>");

            return body.ToString();
        }
        public static OrderLineResult GetOrderRetailLine(GetOrdersResult customerOrder)
        {
            if (customerOrder.Lines == null || customerOrder.Lines.Count == 0)
            {
                customerOrder.Lines = new List<OrderLineResult> { new OrderLineResult() };
            }
            return customerOrder.Lines[0];
        }

        public static string GetValueSize(MappingImportRetailResult mappingImportRetailResult, string line)
        {
            int mappingFieldStartPosition = int.Parse(mappingImportRetailResult.FieldNumber.Split('-')[0], CultureInfo.InvariantCulture) - 1;
            int mappingFieldLength = int.Parse(mappingImportRetailResult.FieldNumber.Split('-')[1], CultureInfo.InvariantCulture);
            string value = line.Substring(mappingFieldStartPosition, mappingFieldLength);

            if (string.IsNullOrEmpty(value.TrimEnd()) && !string.IsNullOrEmpty(mappingImportRetailResult.DefaultValue))
            {
                return mappingImportRetailResult.DefaultValue;
            }
            else
            {
                return value.TrimEnd();
            }
        }
        public static string Truncate(string value, int length)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Length <= length ? value : value.Substring(0, length);
        }
        public static SupplierOrderResult.LineResults GetSupplierOrderLine(SupplierOrderResult supplierOrderEntity)
        {
            if (supplierOrderEntity.Lines == null || supplierOrderEntity.Lines.Count == 0)
            {
                supplierOrderEntity.Lines = new List<SupplierOrderResult.LineResults> { new SupplierOrderResult.LineResults() };
            }
            return supplierOrderEntity.Lines[0];
        }
        public static bool IsValidCount(int count) => count is 29 or 30 or 31;

        public static bool RequiredFieldsIsReady(MappingImportResult mappingImport)
        {
            return mappingImport.MappingImportRetailResults.Count(mappingField =>
               mappingField.MappingFieldId == (int)ImportCustomerOrderReturnFiled.NumeroRetour ||
               mappingField.MappingFieldId == (int)ImportCustomerOrderReturnFiled.CodeProduit) == 2;
        }

        public static string GetValuePosition(MappingImportRetailResult mappingImportRetailResult, List<string> fields)
        {
            int mappingFieldNumber = int.Parse(mappingImportRetailResult.FieldNumber, CultureInfo.InvariantCulture) - 1;

            string returnValue = string.Empty;

            if (mappingFieldNumber == -1)
            {
                returnValue = mappingImportRetailResult.DefaultValue;
            }
            else if (string.IsNullOrEmpty(fields[mappingFieldNumber]) && !string.IsNullOrEmpty(mappingImportRetailResult.DefaultValue))
            {
                returnValue = mappingImportRetailResult.DefaultValue;
            }
            else
            {
                returnValue = fields[mappingFieldNumber];
            }

            returnValue = returnValue.Replace(";", "", StringComparison.InvariantCulture);
            returnValue = returnValue.Replace("\"", "", StringComparison.InvariantCulture);

            return returnValue;
        }

        public static bool ParseBoolean(string value)
            => value == "1";

        public static string FormatGlsInternalUrl(string trackingNumber,
            GetOrdersResult customerOrderResult)
        {
            if (customerOrderResult == null) return string.Empty;
            string lc = "EN"; // FR,EN
            if (customerOrderResult.DeliveryAddress.Country == "FR")
            {
                lc = "FR";
            }
            string un = customerOrderResult.CustomerCarrierParameters.Where(x => x.Id == AppConsts.OrderConsts.TRACKING_LOGIN).FirstOrDefault()?.Label ?? string.Empty;

            string rf = "";
            string crf = trackingNumber;

            string no = customerOrderResult.CustomerCarrierParameters.Where(x => x.Id == AppConsts.OrderConsts.TRACKING_ACCOUNT).FirstOrDefault()?.Label ?? string.Empty;

            string pwd = customerOrderResult.CustomerCarrierParameters.Where(x => x.Id == AppConsts.OrderConsts.TRACKING_PWD).FirstOrDefault()?.Label ?? string.Empty;

            string key = ToolsHelper.GetHashValue(un + rf + crf + no + pwd).Result;

            string url = "https://www.gls-group.eu/276-I-PORTAL-WEB/dLink.jsp?un=" + un + "&key=" + key + "&rf=" + rf + "&crf=" + crf + "&no=" + no + "&lc=" + lc;

            return "<a href=\"" + url + "\" target=\"_blank\"><u>" + trackingNumber + "</u></a>";
        }
    }
}
