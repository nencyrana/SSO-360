using Crosslog.Crossdesk360.Domain.Results;

namespace Crosslog.Crossdesk360.Application.Utilities
{
    public static class QuickAccessHelper
    {
        public static List<DropdownResult> GetCurrencyList() => new List<DropdownResult>
                                {
                                    new DropdownResult { Value = "USD", Label = "Dollar (USD)" },
                                    new DropdownResult { Value = "EUR", Label = "Euro (EUR)" },
                                    new DropdownResult { Value = "GBP", Label = "Livre sterling (GBP)" },
                                    new DropdownResult { Value = "JPY", Label = "Yen japonais (JPY)" },
                                    new DropdownResult { Value = "AUD", Label = "Dollar australien (AUD)" },
                                    new DropdownResult { Value = "CAD", Label = "Dollar canadien (CAD)" },
                                    new DropdownResult { Value = "CHF", Label = "Franc suisse (CHF)" },
                                    new DropdownResult { Value = "DKK", Label = "Couronne danoise (DKK)" },
                                    new DropdownResult { Value = "CNY", Label = "Renminbi chinois (CNY)" },
                                    new DropdownResult { Value = "HKD", Label = "Dollar de Hong Kong (HKD)" },
                                    new DropdownResult { Value = "NZD", Label = "Dollar néo-zélandais (NZD)" },
                                    new DropdownResult { Value = "INR", Label = "Roupie indienne (INR)" },
                                    new DropdownResult { Value = "BRL", Label = "Real brésilien (BRL)" },
                                    new DropdownResult { Value = "ZAR", Label = "Rand sud-africain (ZAR)" },
                                    new DropdownResult { Value = "EGP", Label = "Livre égyptienne (EGP)" },
                                    new DropdownResult { Value = "MXN", Label = "Peso mexicain (MXN)" },
                                    new DropdownResult { Value = "MYR", Label = "Ringgit malaisien (MYR)" },
                                    new DropdownResult { Value = "KRW", Label = "Won sud-coréen (KRW)" },
                                    new DropdownResult { Value = "SGD", Label = "Dollar singapourien (SGD)" },
                                    new DropdownResult { Value = "TRY", Label = "Livre turque (TRY)" }
                                };
    }
}
