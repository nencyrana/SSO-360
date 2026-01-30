namespace Crosslog.Crossdesk360.Domain.EFQueryResults
{
    public class MenuEFQueryResult
    {
        public int MenuId { get; set; }
        public int LocalizationLabelId { get; set; }
        public string Path { get; set; }
        public int Order { get; set; }
        public bool IsOnProduction { get; set; }
        public int? ParentMenuId { get; set; }
        public int AccessResourceId { get; set; }
        public int? MenuIconId { get; set; }
        public int? CreatedBy { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}
