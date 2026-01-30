using Crosslog.Crossdesk360.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Infrastructure.Utilities
{
    public static class ReceptionHelper
    {
        public static int CalculateToleranceQuantity(ReceptionToleranceType type, double value, int baseQuantity)
        {
            return type switch
            {
                ReceptionToleranceType.AuthorizedValue => (int)Math.Round(value),
                ReceptionToleranceType.AuthorizedPercent => (int)Math.Round(value * baseQuantity / 100),
                _ => 0
            };
        }

        public static int GetMaxToleratedQuantity(ReceptionToleranceType type, double value, int baseQuantity)
        {
            return type switch
            {
                ReceptionToleranceType.NoLimit or ReceptionToleranceType.UnAuthorized => baseQuantity,
                ReceptionToleranceType.AuthorizedValue => (int)Math.Round(baseQuantity + value),
                ReceptionToleranceType.AuthorizedPercent => (int)Math.Round(baseQuantity * (1 + value / 100)),
                _ => baseQuantity
            };
        }

        public static bool IsAuthorizedQuantity(int supplierOrderRetailQuantity, int receptionQuantity, int supplierOrderRetailCurrentQuantity, int maxToleratedQuantity, ReceptionToleranceType toleranceType)
        {
            switch (toleranceType)
            {
                case ReceptionToleranceType.NoLimit: return true;
                case ReceptionToleranceType.UnAuthorized: return receptionQuantity <= supplierOrderRetailQuantity - supplierOrderRetailCurrentQuantity;
                case ReceptionToleranceType.AuthorizedValue: return receptionQuantity <= maxToleratedQuantity - supplierOrderRetailCurrentQuantity;
                case ReceptionToleranceType.AuthorizedPercent: return receptionQuantity <= maxToleratedQuantity - supplierOrderRetailCurrentQuantity;
            }
            return receptionQuantity <= maxToleratedQuantity - supplierOrderRetailCurrentQuantity;
        }
    }
}
