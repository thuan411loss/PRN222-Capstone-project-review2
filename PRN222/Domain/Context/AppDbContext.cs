using Microsoft.EntityFrameworkCore;
using PRN222.Domain.Entity;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace PRN222.Domain.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSet cho tất cả entity
        public DbSet<Semester> Semesters { get; set; } = null!;
        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<AppUser> AppUsers { get; set; } = null!;
        public DbSet<StudentGroup> StudentGroups { get; set; } = null!;
        public DbSet<GroupMember> GroupMembers { get; set; } = null!;
        public DbSet<Topic> Topics { get; set; } = null!;
        public DbSet<Council> Councils { get; set; } = null!;
        public DbSet<CouncilMember> CouncilMembers { get; set; } = null!;
        public DbSet<DefenseSlot> DefenseSlots { get; set; } = null!;
        public DbSet<GroupSlotRegistration> GroupSlotRegistrations { get; set; } = null!;
        public DbSet<Notification> Notifications { get; set; } = null!;
        public DbSet<AuditLog> AuditLogs { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Council - CouncilMember (1 - nhiều)
            modelBuilder.Entity<CouncilMember>()
                .HasOne(cm => cm.Council)
                .WithMany(c => c.Members)
                .HasForeignKey(cm => cm.CouncilId);

            // AppUser - CouncilMember (1 user có thể ở nhiều council)
            modelBuilder.Entity<CouncilMember>()
                .HasOne(cm => cm.User)
                .WithMany(u => u.CouncilMembers)
                .HasForeignKey(cm => cm.UserId);

            // AppUser - GroupMember
            modelBuilder.Entity<GroupMember>()
                .HasOne(gm => gm.User)
                .WithMany(u => u.GroupMembers)
                .HasForeignKey(gm => gm.UserId);

            modelBuilder.Entity<GroupMember>()
                .HasOne(gm => gm.Group)
                .WithMany(g => g.Members)
                .HasForeignKey(gm => gm.GroupId);

            // Notification - AppUser
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany(u => u.Notifications)
                .HasForeignKey(n => n.UserId);

            // AuditLog - AppUser (có thể null)
            modelBuilder.Entity<AuditLog>()
                .HasOne(al => al.User)
                .WithMany(u => u.AuditLogs)
                .HasForeignKey(al => al.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Topic - Group (1 group có nhiều topic, nếu bạn cho phép)
            modelBuilder.Entity<Topic>()
                .HasOne(t => t.Group)
                .WithMany(g => g.Topics)
                .HasForeignKey(t => t.GroupId)
                .OnDelete(DeleteBehavior.NoAction);

            // Topic - Course (1 course có nhiều topic)
            modelBuilder.Entity<Topic>()
                .HasOne(t => t.Course)
                .WithMany(c => c.Topics)
                .HasForeignKey(t => t.CourseId);


            // DefenseSlot - Council
            modelBuilder.Entity<DefenseSlot>()
                .HasOne(s => s.Council)
                .WithMany(c => c.Slots)
                .HasForeignKey(s => s.CouncilId);

            // GroupSlotRegistration
            modelBuilder.Entity<GroupSlotRegistration>()
                .HasOne(r => r.Group)
                .WithMany(g => g.SlotRegistrations)
                .HasForeignKey(r => r.GroupId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<GroupSlotRegistration>()
                .HasOne(r => r.Topic)
                .WithMany(t => t.SlotRegistrations)
                .HasForeignKey(r => r.TopicId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<GroupSlotRegistration>()
                .HasOne(r => r.Slot)
                .WithMany(s => s.GroupRegistrations)
                .HasForeignKey(r => r.SlotId);

            // Council - Semester (Restrict delete to avoid cycles with Course)
            modelBuilder.Entity<Council>()
                .HasOne(c => c.Semester)
                .WithMany()
                .HasForeignKey(c => c.SemesterId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
