using Crosslog.Crossdesk360.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

namespace Crosslog.Crossdesk360.Infrastructure.DataContext
{
    public class CrossAccessDbContext : IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
    {
        private readonly IHostEnvironment _environment;
        public CrossAccessDbContext(DbContextOptions<CrossAccessDbContext> options, IHostEnvironment environment) : base(options)
        {
            _environment = environment;
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Menu and Child Menus (Self-Referencing One-to-Many)
            builder.Entity<Menu>()
                .HasOne(m => m.ParentMenu)
                .WithMany(m => m.Children)
                .HasForeignKey(m => m.ParentMenuId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<HtmlEmailTemplate>()
         .HasOne(e => e.SubjectLabel)
         .WithMany(l => l.EmailSubject)
         .HasForeignKey(e => e.SubjectLocalizationLabelId)
         .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<HtmlEmailTemplate>()
                .HasOne(e => e.BodyLabel)
                .WithMany(l => l.EmailBody)
                .HasForeignKey(e => e.BodyLocalizationLabelId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ApplicationUser>().HasQueryFilter(u => !u.IsDeleted);

            builder.Entity<Menu>().HasQueryFilter(u => !u.IsDeleted);


            foreach (Microsoft.EntityFrameworkCore.Metadata.IMutableForeignKey? foreignKey in builder.Model.GetEntityTypes()
                .SelectMany(e => e.GetForeignKeys()))
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }
        public virtual DbSet<Language> Languages { get; set; }
        public virtual DbSet<Localization> Localizations { get; set; }
        public virtual DbSet<Domain.Models.Application> Applications { get; set; }
        public virtual DbSet<LocalizationLabel> LocalizationLabels { get; set; }
        public virtual DbSet<Menu> Menus { get; set; }
        public virtual DbSet<AccessResource> AccessResource { get; set; }
        public virtual DbSet<AccessRole> AccessRole { get; set; }
        public virtual DbSet<AccessRoleType> AccessRoleTypes { get; set; }
        public virtual DbSet<MenuIcon> MenuIcons { get; set; }
        public virtual DbSet<HtmlEmailTemplate> HtmlEmailTemplate { get; set; }
        public virtual DbSet<SmsTemplate> SmsTemplate { get; set; }
        public DbSet<AspNetRole> AspNetRole { get; set; }

    }
}
