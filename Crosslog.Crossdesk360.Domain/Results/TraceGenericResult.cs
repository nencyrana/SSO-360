using Crosslog.Crossdesk360.Domain.Shared;

namespace Crosslog.Crossdesk360.Domain.Results
{
    public class TracingGenericResult
    {
        public string Code
        {
            get
            {
                int value = (int)Type;

                // On considère que Type.None (valeur 0) n’est pas un cas valide
                if (!Enum.IsDefined(typeof(TracingType), Type) || value == 0)
                {
                    throw new Exception($"Le type de traçage {Type} n'est pas géré ! Merci de l'implémenter.");
                }

                // Retourne un code formaté sur 2 chiffres (ex: 01, 12, 19)
                return value.ToString().PadLeft(2, '0');
            }
        }

        public TracingType Type
        {
            get; set;
        }
        public string Login
        {
            get; set;
        }
        public string EntityId
        {
            get; set;
        }
        public string EntityFieldName
        {
            get; set;
        }
        public string TracingText
        {
            get; set;
        }

        public string StackTrace
        {
            get; set;
        }
        public string Environment
        {
            get; set;
        }
        public int CustomerId
        {
            get; set;
        }
    }
}
