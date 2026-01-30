using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crosslog.Crossdesk360.Domain.Results
{
    public class MappingImportResult
    {
        #region Propriété
        public int MappingImportId { get; set; }
        public string Name { get; set; }
        public string Separator { get; set; }
        public int Default { get; set; }
        public List<MappingImportCarrierResult> MappingImportCarrierResults { get; set; }
        public List<MappingImportRetailResult> MappingImportRetailResults { get; set; }
        #endregion

    }

    public class MappingImportCarrierResult
    {
        #region Propriété
        public string CarrierCode { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int Internal { get; set; }
        #endregion

    }

    public class MappingImportRetailResult
    {
        #region Propriété
        public int MappingFieldId { get; set; }
        public string FieldNumber { get; set; }
        public string Name { get; set; }
        public string DefaultValue { get; set; }
        public int Internal { get; set; }
        #endregion

    }
}
