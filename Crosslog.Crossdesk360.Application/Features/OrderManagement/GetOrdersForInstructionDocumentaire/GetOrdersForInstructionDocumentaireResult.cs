using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Application.Features.OrderManagement.GetOrdersForInstructionDocumentaire
{
    public class GetOrdersForInstructionDocumentaireResult
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }

        public string? OrderNumber { get; set; }
        public string? AuthorizationNumber { get; set; }
        public string? ExternalNumber { get; set; }
        public string? PostalCode { get; set; }
        public string? CarrierName { get; set; }

        /// <summary>
        /// StateCode = OrderState.Code + " - " + OrderState.Label
        /// </summary>
        public string? StateCode { get; set; }

        public int? InstructionDocumentsBlocking { get; set; }
        public string? AuthorizationNumberPallet { get; set; }
        public int? OrderGroupingId { get; set; }

        /// <summary>
        /// Stored as "0"/"1" to match old char(1) column, but you could refactor to bool.
        /// </summary>
        public string? IsPalletized { get; set; }

        public bool? IsPalletizationValidated { get; set; }
        public string? CountryCode { get; set; }
        public string? LastName { get; set; }

        /// <summary>
        /// Max(event.StateDate + event.StateTime) per order group.
        /// </summary>
        public DateTime? StateDate { get; set; }
    }
}
