using Aduberaba.Data.Entities;
using Aduberaba.Data.Maps;
using AdUberaba.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AdUberaba.Api.Data
{
    public class AdUberabaContext : DbContext
    {
        public AdUberabaContext(
            DbContextOptions<AdUberabaContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<MinisterDocument> MinisterDocuments => Set<MinisterDocument>();
        public DbSet<Member> Members => Set<Member>();
        public DbSet<MemberDocument> MemberDocuments => Set<MemberDocument>();
        public DbSet<Congregation> Congregations => Set<Congregation>();
        public DbSet<FieldAgendaEvent> FieldAgendaEvents => Set<FieldAgendaEvent>();
        public DbSet<PrayerRequest> PrayerRequests => Set<PrayerRequest>();
        public DbSet<PrayerCircle> PrayerCircles => Set<PrayerCircle>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new UserMap());
            modelBuilder.ApplyConfiguration(new MinisterDocumentMap());
            modelBuilder.ApplyConfiguration(new MemberMap());
            modelBuilder.ApplyConfiguration(new MemberDocumentMap());
            modelBuilder.ApplyConfiguration(new CongregationMap());
            modelBuilder.ApplyConfiguration(new FieldAgendaEventMap());
            modelBuilder.ApplyConfiguration(new PrayerRequestMap());
            modelBuilder.ApplyConfiguration(new PrayerCircleMap());
        }
    }
}