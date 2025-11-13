using AutoMapper;
using Microsoft.EntityFrameworkCore;
using RealTimeCollaborativeApp.Models;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace RealTimeCollaborativeApp.Data
{
    public class PairProgrammingDbContext : DbContext
    {
        public PairProgrammingDbContext(DbContextOptions<PairProgrammingDbContext> options)
            : base(options)
        {
        }
        // Define your DbSets (tables) here
        // DbSets
        public DbSet<Role> Roles { get; set; }
        public DbSet<Models.Profile> Profiles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<UserNotification> UserNotifications { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<GroupMember> GroupMembers { get; set; }
        public DbSet<AdminSetting> AdminSettings { get; set; }
        public DbSet<Bank> Banks { get; set; }
        public DbSet<Practice> Practices { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<PracticeTag> PracticeTags { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<SessionParticipant> SessionParticipants { get; set; }
        public DbSet<Exam> Exams { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<ExamMember> ExamMembers { get; set; }
        public DbSet<Testcase> Testcases { get; set; }
        public DbSet<PracticeTestcase> PracticeTestcases { get; set; }
        public DbSet<QuestionTestcase> QuestionTestcases { get; set; }
        public DbSet<Submission> Submissions { get; set; }
        public DbSet<SubmissionTag> SubmissionTags { get; set; }
        public DbSet<Hint> Hints { get; set; }
        public DbSet<PracticeHint> PracticeHints { get; set; }
        public DbSet<QuestionHint> QuestionHints { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<BlogComment> BlogComments { get; set; }
        public DbSet<SubmissionComment> SubmissionComments { get; set; }
        public DbSet<BlogInteraction> BlogInteractions { get; set; }
        public DbSet<CommentInteraction> CommentInteractions { get; set; }
        public DbSet<SubmissionInteraction> SubmissionInteractions { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<PaymentCard> PaymentCards { get; set; }
        public DbSet<PaymentQR> PaymentQRs { get; set; }
        public DbSet<PaymentLog> PaymentLogs { get; set; }

        public DbSet<QuestionTag> QuestionTags { get; set; }
        public DbSet<QuestionSubmission> QuestionSubmissions { get; set; }
        public DbSet<PracticeComment> PracticeComments { get; set; }
        public DbSet<PracticeSubmission> PracticeSubmissions { get; set; }
        public DbSet<FavoritePractice> FavoritePractices { get; set; }
        public DbSet<BlogTag> BlogTags { get; set; }
        public DbSet<ExamComment> ExamComments { get; set; }

        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            UpdateTimestamps();

            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();

            return base.SaveChangesAsync(cancellationToken);
        }

        public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();

            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);

            // Apply globally for DateTime
            configurationBuilder
                .Properties<DateTime>()
                .HaveColumnType("timestamp without time zone");

            // Apply globally for nullable DateTime
            configurationBuilder
                .Properties<DateTime?>()
                .HaveColumnType("timestamp without time zone");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Automatically apply "timestamp without time zone" to all DateTime properties
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?))
                    {
                        property.SetColumnType("timestamp without time zone");
                    }
                }
            }
            // 1. Role - User (One-to-Many, RESTRICT on delete)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // 2. Profile - User (One-to-One, CASCADE on delete)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Profile)
                .WithOne(p => p.User)
                .HasForeignKey<Models.Profile>(u => u.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>()
                .HasMany(u => u.AdminSettings)
                .WithOne(a => a.User)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>()
                .HasMany(s => s.AdminSettings)
                .WithOne(s => s.User)
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // 3. Notification - UserNotification (One-to-Many, RESTRICT)
            modelBuilder.Entity<UserNotification>()
                .HasOne(un => un.Notification)
                .WithMany(n => n.UserNotifications)
                .HasForeignKey(un => un.NotificationId)
                .OnDelete(DeleteBehavior.Restrict);

            // 4. User - UserNotification (One-to-Many, CASCADE)
            modelBuilder.Entity<UserNotification>()
                .HasOne(un => un.User)
                .WithMany(u => u.UserNotifications)
                .HasForeignKey(un => un.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // 5. User - Group (One-to-Many as owner, SetNull)
            modelBuilder.Entity<Group>()
                .HasOne(g => g.Owner)
                .WithMany(u => u.OwnerGroups)
                .HasForeignKey(g => g.OwnId)
                .OnDelete(DeleteBehavior.SetNull);

            // 6. Group - GroupMember (One-to-Many, CASCADE)
            modelBuilder.Entity<GroupMember>()
                .HasOne(gm => gm.Group)
                .WithMany(g => g.Members)
                .HasForeignKey(gm => gm.GroupId)
                .OnDelete(DeleteBehavior.Cascade);

            // 7. User - GroupMember (One-to-Many, CASCADE)
            modelBuilder.Entity<GroupMember>()
                .HasOne(gm => gm.User)
                .WithMany(u => u.GroupMemberships)
                .HasForeignKey(gm => gm.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // 11. User - Practice (One-to-Many as creator, CASCADE; updater SET NULL)
            modelBuilder.Entity<Practice>()
                .HasOne(p => p.Creator)
                .WithMany(u => u.Practices)
                .HasForeignKey(p => p.CreateBy)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Practice>()
                .HasOne(p => p.Updater)
                .WithMany()  // No reverse nav for updater
                .HasForeignKey(p => p.UpdateBy)
                .OnDelete(DeleteBehavior.SetNull);

            // 12. Practice - PracticeTag (One-to-Many, CASCADE)
            modelBuilder.Entity<PracticeTag>()
                .HasOne(pt => pt.Practice)
                .WithMany(p => p.PracticeTags)
                .HasForeignKey(pt => pt.PracticeId)
                .OnDelete(DeleteBehavior.Cascade);

            // 13. Tag - PracticeTag (One-to-Many, CASCADE)
            modelBuilder.Entity<PracticeTag>()
                .HasOne(pt => pt.Tag)
                .WithMany(t => t.PracticeTags)
                .HasForeignKey(pt => pt.TagId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PracticeComment>()
                .HasOne(pc => pc.Practice)
                .WithMany(p => p.PracticeComments)
                .HasForeignKey(pc => pc.PracticeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PracticeComment>()
                .HasOne(pc => pc.Comment)
                .WithOne(c => c.PracticeComment)
                .HasForeignKey<PracticeComment>(pc => pc.CommentId)
                .OnDelete(DeleteBehavior.Cascade);

            // 15. User - Session (One-to-Many as host, CASCADE)
            modelBuilder.Entity<Session>()
                .HasOne(s => s.HostUser)
                .WithMany(u => u.Sessions)
                .HasForeignKey(s => s.HostUserId)
                .OnDelete(DeleteBehavior.Cascade);

            // 16. Session - SessionParticipant (One-to-Many, CASCADE)
            modelBuilder.Entity<SessionParticipant>()
                .HasOne(sp => sp.Session)
                .WithMany(s => s.Participants)
                .HasForeignKey(sp => sp.SessionId)
                .OnDelete(DeleteBehavior.Cascade);

            // 17. User - SessionParticipant (One-to-Many, CASCADE)
            modelBuilder.Entity<SessionParticipant>()
                .HasOne(sp => sp.User)
                .WithMany(u => u.SessionParticipations)
                .HasForeignKey(sp => sp.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // 18. User - Exam (One-to-Many as creator, CASCADE; updater SET NULL)
            modelBuilder.Entity<Exam>()
                .HasOne(e => e.Creator)
                .WithMany(u => u.CreatedExams)
                .HasForeignKey(e => e.CreateBy)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Exam>()
                .HasOne(e => e.Updater)
                .WithMany(u => u.UpdatedExams)
                .HasForeignKey(e => e.UpdateBy)
                .OnDelete(DeleteBehavior.SetNull);

            // 19. Group - Exam (One-to-Many, SET NULL)
            modelBuilder.Entity<Exam>()
                .HasOne(e => e.Group)
                .WithMany(g => g.Exams)
                .HasForeignKey(e => e.GroupId)
                .OnDelete(DeleteBehavior.SetNull);

            // 20. Exam - Question (One-to-Many, CASCADE)
            modelBuilder.Entity<Exam>()
                .HasMany(e => e.Questions)
                .WithOne(q => q.Exam)
                .HasForeignKey(q => q.ExamId)
                .OnDelete(DeleteBehavior.Cascade);

            // 21. Exam - ExamMember (Many-to-Many via junction, CASCADE)
            modelBuilder.Entity<ExamMember>()
                .HasOne(em => em.Exam)
                .WithMany(e => e.Members)
                .HasForeignKey(em => em.ExamId)
                .OnDelete(DeleteBehavior.Cascade);

            // 22. User - ExamMember (Many-to-Many, CASCADE)
            modelBuilder.Entity<ExamMember>()
                .HasOne(em => em.User)
                .WithMany(u => u.ExamMembers)
                .HasForeignKey(em => em.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ExamMember>()
                .HasMany(sc => sc.QuestionSubmissions)
                .WithOne(sc => sc.ExamMember)
                .HasForeignKey(sc => sc.ExamMemberId)
                .OnDelete(DeleteBehavior.SetNull);

            // 23. Exam - ExamComment (One-to-Many, CASCADE)
            modelBuilder.Entity<ExamComment>()
                .HasOne(ec => ec.Exam)
                .WithMany(e => e.ExamComments)
                .HasForeignKey(ec => ec.ExamId)
                .OnDelete(DeleteBehavior.Cascade);

            // 24. Comment - ExamComment (One-to-Many, CASCADE)
            modelBuilder.Entity<ExamComment>()
                .HasOne(ec => ec.Comment)
                .WithOne(e => e.ExamComment)
                .HasForeignKey<ExamComment>(ec => ec.CommentId)
                .OnDelete(DeleteBehavior.Cascade);

            // 25. Practice - PracticeTestcase (One-to-Many, CASCADE)
            modelBuilder.Entity<PracticeTestcase>()
                .HasOne(pt => pt.Practice)
                .WithMany(p => p.PracticeTestcases)
                .HasForeignKey(pt => pt.PracticeId)
                .OnDelete(DeleteBehavior.Cascade);

            // 26. Testcase - PracticeTestcase (One-to-Many, CASCADE)
            modelBuilder.Entity<PracticeTestcase>()
                .HasOne(pt => pt.Testcase)
                .WithOne(tc => tc.PracticeTestcase)
                .HasForeignKey<PracticeTestcase>(pt => pt.TestcaseId)
                .OnDelete(DeleteBehavior.Cascade);

            // 27. Question - QuestionTestcase (One-to-Many, CASCADE)
            modelBuilder.Entity<QuestionTestcase>()
                .HasOne(qt => qt.Question)
                .WithMany(q => q.QuestionTestcases)
                .HasForeignKey(qt => qt.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            // 28. Testcase - QuestionTestcase (One-to-Many, CASCADE)
            modelBuilder.Entity<QuestionTestcase>()
                .HasOne(qt => qt.Testcase)
                .WithOne(tc => tc.QuestionTestcase)
                .HasForeignKey<QuestionTestcase>(qt => qt.TestcaseId)
                .OnDelete(DeleteBehavior.Cascade);

            // 29. User - Submission (One-to-Many, CASCADE)
            modelBuilder.Entity<Submission>()
                .HasOne(s => s.User)
                .WithMany(u => u.Submissions)
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            // 29. Practice - Submission (One-to-Many, SET NULL)
            modelBuilder.Entity<Submission>()
                .HasOne(s => s.CodeLanguage)
                .WithMany(sc => sc.Submissions)
                .HasForeignKey(s => s.CodeLanguageId)
                .OnDelete(DeleteBehavior.SetNull);


            // 30. Practice - Submission (One-to-Many, CASCADE)
            modelBuilder.Entity<Submission>()
                .HasOne(s => s.PracticeSubmission)
                .WithOne(p => p.Submission)
                .HasForeignKey<PracticeSubmission>(s => s.SubmissionId)
                .OnDelete(DeleteBehavior.Cascade);

            // 31. Practice - PracticeSubmission (One-to-Many, CASCADE)
            modelBuilder.Entity<Practice>()
                .HasMany(p => p.PracticeSubmissions)
                .WithOne(p => p.Practice)
                .HasForeignKey(s => s.PracticeId)
                .OnDelete(DeleteBehavior.Cascade);

            // 31. Question - Submission (One-to-Many, CASCADE)
            modelBuilder.Entity<Submission>()
                .HasOne(s => s.QuestionSubmissions)
                .WithOne(q => q.Submission)
                .HasForeignKey<QuestionSubmission>(s => s.SubmissionId)
                .OnDelete(DeleteBehavior.Cascade);

            // 31. Question - QuestionSubmission (One-to-Many, CASCADE)
            modelBuilder.Entity<Question>()
                .HasMany(p => p.QuestionSubmissions)
                .WithOne(p => p.Question)
                .HasForeignKey(s => s.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);


            // 32. Submission - SubmissionTag (One-to-Many, CASCADE)
            modelBuilder.Entity<SubmissionTag>()
                .HasOne(st => st.Submission)
                .WithMany(s => s.SubmissionTags)
                .HasForeignKey(st => st.SubmissionId)
                .OnDelete(DeleteBehavior.Cascade);

            // 33. Tag - SubmissionTag (One-to-Many, CASCADE)
            modelBuilder.Entity<SubmissionTag>()
                .HasOne(st => st.Tag)
                .WithMany(t => t.SubmissionTags)
                .HasForeignKey(st => st.TagId)
                .OnDelete(DeleteBehavior.Restrict);

            // 34. Practice - PracticeHint (One-to-Many, CASCADE)
            modelBuilder.Entity<PracticeHint>()
                .HasOne(ph => ph.Practice)
                .WithMany(p => p.PracticeHints)
                .HasForeignKey(ph => ph.PracticeId)
                .OnDelete(DeleteBehavior.Cascade);

            // 35. Hint - PracticeHint (One-to-Many, CASCADE)
            modelBuilder.Entity<PracticeHint>()
                .HasOne(ph => ph.Hint)
                .WithOne(h => h.PracticeHint)
                .HasForeignKey<PracticeHint>(ph => ph.HintId)
                .OnDelete(DeleteBehavior.Cascade);

            // 36. Question - QuestionHint (One-to-Many, CASCADE)
            modelBuilder.Entity<QuestionHint>()
                .HasOne(qh => qh.Question)
                .WithMany(q => q.QuestionHints)
                .HasForeignKey(qh => qh.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            // 37. Hint - QuestionHint (One-to-Many, CASCADE)
            modelBuilder.Entity<QuestionHint>()
                .HasOne(qh => qh.Hint)
                .WithOne(h => h.QuestionHint)
                .HasForeignKey<QuestionHint>(qh => qh.HintId)
                .OnDelete(DeleteBehavior.Cascade);

            // 38. User - Blog (One-to-Many as author, CASCADE)
            modelBuilder.Entity<Blog>()
                .HasOne(b => b.Author)
                .WithMany(u => u.Blogs)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<BlogTag>()
                .HasOne(bt => bt.Blog)
                .WithMany(b => b.BlogTags)
                .HasForeignKey(bt => bt.BlogId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BlogTag>()
                .HasOne(bt => bt.Tag)
                .WithMany(t => t.BlogTags)
                .HasForeignKey(bt => bt.TagId)
                .OnDelete(DeleteBehavior.Restrict);

            // 39. User - Comment (One-to-Many, CASCADE)
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.User)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // 40. Comment - Self-Reference (Parent-Child, CASCADE)
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.ParentComment)
                .WithMany(c => c.ChildComments)
                .HasForeignKey(c => c.ParentCommentId)
                .OnDelete(DeleteBehavior.Cascade);

            // 41. Blog - BlogComment (One-to-Many, CASCADE)
            modelBuilder.Entity<BlogComment>()
                .HasOne(bc => bc.Blog)
                .WithMany(b => b.Comments)
                .HasForeignKey(bc => bc.BlogId)
                .OnDelete(DeleteBehavior.Cascade);

            // 42. Comment - BlogComment (One-to-Many, CASCADE)
            modelBuilder.Entity<BlogComment>()
                .HasOne(bc => bc.Comment)
                .WithOne(c => c.BlogComment)
                .HasForeignKey<BlogComment>(bc => bc.CommentId)
                .OnDelete(DeleteBehavior.Cascade);

            // 43. Submission - SubmissionComment (One-to-Many, CASCADE)
            modelBuilder.Entity<SubmissionComment>()
                .HasOne(sc => sc.Submission)
                .WithMany(s => s.SubmissionComments)
                .HasForeignKey(sc => sc.SubmissionId)
                .OnDelete(DeleteBehavior.Cascade);

            // 44. Comment - SubmissionComment (One-to-Many, CASCADE)
            modelBuilder.Entity<SubmissionComment>()
                .HasOne(sc => sc.Comment)
                .WithOne(c => c.SubmissionComment)
                .HasForeignKey<SubmissionComment>(sc => sc.CommentId)
                .OnDelete(DeleteBehavior.Cascade);


            // 48. Blog - BlogInteraction (One-to-Many, CASCADE)
            modelBuilder.Entity<BlogInteraction>()
                .HasOne(bi => bi.Blog)
                .WithMany(b => b.Interactions)
                .HasForeignKey(bi => bi.BlogId)
                .OnDelete(DeleteBehavior.Cascade);


            // 50. Comment - CommentInteraction (One-to-Many, CASCADE)
            modelBuilder.Entity<CommentInteraction>()
                .HasOne(ci => ci.Comment)
                .WithMany(c => c.Interactions)
                .HasForeignKey(ci => ci.CommentId)
                .OnDelete(DeleteBehavior.Cascade);

            // 52. Submission - SubmissionInteraction (One-to-Many, CASCADE)
            modelBuilder.Entity<SubmissionInteraction>()
                .HasOne(si => si.Submission)
                .WithMany(s => s.Interactions)
                .HasForeignKey(si => si.SubmissionId)
                .OnDelete(DeleteBehavior.Cascade);


            // 54. User - Report (One-to-Many, CASCADE)
            modelBuilder.Entity<Report>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reports)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.SetNull);



            // 59. User - Payment (One-to-Many, CASCADE)
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.User)
                .WithMany(u => u.Payments)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // 60. Payment - PaymentCard (One-to-Many, CASCADE)
            modelBuilder.Entity<PaymentCard>()
                .HasOne(pc => pc.Payment)
                .WithMany(p => p.PaymentCards)
                .HasForeignKey(pc => pc.PaymentId)
                .OnDelete(DeleteBehavior.Cascade);

            // 61. Bank - PaymentCard (One-to-Many, RESTRICT)
            modelBuilder.Entity<PaymentCard>()
                .HasOne(pc => pc.Bank)
                .WithMany(b => b.PaymentCards)
                .HasForeignKey(pc => pc.BankCode)
                .OnDelete(DeleteBehavior.Restrict);

            // 62. Payment - PaymentQR (One-to-Many, CASCADE)
            modelBuilder.Entity<PaymentQR>()
                .HasOne(pq => pq.Payment)
                .WithMany(p => p.PaymentQRs)
                .HasForeignKey(pq => pq.PaymentId)
                .OnDelete(DeleteBehavior.Cascade);

            // 63. Bank - PaymentQR (One-to-Many, RESTRICT)
            modelBuilder.Entity<PaymentQR>()
                .HasOne(pq => pq.Bank)
                .WithMany(b => b.PaymentQRs)
                .HasForeignKey(pq => pq.BankCode)
                .OnDelete(DeleteBehavior.Restrict);

            // 64. Payment - PaymentLog (One-to-Many, CASCADE)
            modelBuilder.Entity<PaymentLog>()
                .HasOne(pl => pl.Payment)
                .WithMany(p => p.PaymentLogs)
                .HasForeignKey(pl => pl.PaymentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Submission>()
                .HasOne(s => s.Session)
                .WithMany(sess => sess.Submissions)
                .HasForeignKey(s => s.SessionId)
                .OnDelete(DeleteBehavior.SetNull);

            // Composite Keys for Junction Tables (already inferred, but explicit for clarity)
            modelBuilder.Entity<UserNotification>().HasKey(un => new { un.NotificationId, un.UserId });
            modelBuilder.Entity<GroupMember>().HasKey(gm => new { gm.GroupId, gm.UserId });
            modelBuilder.Entity<PracticeTag>().HasKey(pt => new { pt.PracticeId, pt.TagId });
            modelBuilder.Entity<SessionParticipant>().HasKey(sp => new { sp.SessionId, sp.UserId });
            modelBuilder.Entity<PracticeTestcase>().HasKey(ptc => new { ptc.PracticeId, ptc.TestcaseId });
            modelBuilder.Entity<QuestionTestcase>().HasKey(qtc => new { qtc.QuestionId, qtc.TestcaseId });
            modelBuilder.Entity<SubmissionTag>().HasKey(st => new { st.SubmissionId, st.TagId });
            modelBuilder.Entity<PracticeHint>().HasKey(ph => new { ph.PracticeId, ph.HintId });
            modelBuilder.Entity<QuestionHint>().HasKey(qh => new { qh.QuestionId, qh.HintId });
            modelBuilder.Entity<BlogComment>().HasKey(bc => new { bc.BlogId, bc.CommentId });
            modelBuilder.Entity<SubmissionComment>().HasKey(sc => new { sc.SubmissionId, sc.CommentId });
            modelBuilder.Entity<SubmissionInteraction>().HasKey(si => new { si.SubmissionId, si.UserId });
            modelBuilder.Entity<BlogTag>().HasKey(bi => new { bi.BlogId, bi.TagId });
            modelBuilder.Entity<QuestionTag>().HasKey(qt => new { qt.QuestionId, qt.TagId });
            modelBuilder.Entity<QuestionSubmission>().HasKey(qs => new { qs.QuestionId, qs.SubmissionId });
            modelBuilder.Entity<PracticeSubmission>().HasKey(ps => new { ps.PracticeId, ps.SubmissionId });
            modelBuilder.Entity<FavoritePractice>().HasKey(fp => new { fp.UserId, fp.PracticeId });
            modelBuilder.Entity<ExamComment>().HasKey(ec => new { ec.ExamId, ec.CommentId });
            modelBuilder.Entity<PracticeComment>().HasKey(pc => new { pc.PracticeId, pc.CommentId });
            modelBuilder.Entity<SessionParticipant>().HasKey(sp => new { sp.SessionId, sp.UserId });
            modelBuilder.Entity<SubmissionComment>().HasKey(pc => new { pc.SubmissionId, pc.CommentId });
            modelBuilder.Entity<SubmissionTag>().HasKey(bt => new { bt.SubmissionId, bt.TagId });
            modelBuilder.Entity<UserNotification>().HasKey(un => new { un.NotificationId, un.UserId });
            modelBuilder.Entity<AdminSetting>().HasKey(a => new { a.SettingKey, a.UserId });

            // Indexes (matching your SQL)
            modelBuilder.Entity<User>().HasIndex(u => u.RoleId);
            // modelBuilder.Entity<User>().HasIndex(u => u.ProfileId);
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<Notification>().HasIndex(n => n.Status);
            modelBuilder.Entity<Notification>().HasIndex(n => n.ExpiredAt);
            modelBuilder.Entity<UserNotification>().HasIndex(un => un.UserId);
            modelBuilder.Entity<UserNotification>().HasIndex(un => un.IsRead);
            modelBuilder.Entity<Group>().HasIndex(g => g.OwnId);
            modelBuilder.Entity<Group>().HasIndex(g => g.InviteCode).IsUnique();
            modelBuilder.Entity<GroupMember>().HasIndex(gm => gm.UserId);
            modelBuilder.Entity<Practice>().HasIndex(p => p.CreateBy);
            modelBuilder.Entity<Practice>().HasIndex(p => p.Level);
            modelBuilder.Entity<Practice>().HasIndex(p => new { p.CreateBy, p.Title }).IsUnique();
            modelBuilder.Entity<Tag>().HasIndex(t => t.TagName).IsUnique();
            modelBuilder.Entity<PracticeTag>().HasIndex(pt => pt.TagId);
            modelBuilder.Entity<Session>().HasIndex(s => s.HostUserId);
            modelBuilder.Entity<Session>().HasIndex(s => s.ExpireAt);
            modelBuilder.Entity<Session>().HasIndex(s => s.IsActive);
            modelBuilder.Entity<SessionParticipant>().HasIndex(sp => sp.UserId);
            modelBuilder.Entity<Exam>().HasIndex(e => e.GroupId);
            modelBuilder.Entity<Exam>().HasIndex(e => e.CreateBy);
            modelBuilder.Entity<Exam>().HasIndex(e => new { e.StartTime, e.EndTime });
            modelBuilder.Entity<Question>().HasIndex(q => q.ExamId);
            modelBuilder.Entity<Question>().HasIndex(q => q.Level);
            modelBuilder.Entity<ExamMember>().HasIndex(em => new { em.ExamId, em.UserId, em.JoinedAt });
            modelBuilder.Entity<Testcase>().HasIndex(tc => tc.IsHidden);
            modelBuilder.Entity<Testcase>().HasIndex(tc => tc.CreateAt);
            modelBuilder.Entity<QuestionTestcase>().HasIndex(qtc => qtc.QuestionId);
            modelBuilder.Entity<PracticeTestcase>().HasIndex(ptc => ptc.PracticeId);
            modelBuilder.Entity<Session>().HasIndex(ptc => ptc.InviteCode).IsUnique();
            modelBuilder.Entity<Submission>().HasIndex(s => s.UserId);
            modelBuilder.Entity<Submission>().HasIndex(s => s.SubmitTime);
            modelBuilder.Entity<Submission>().HasIndex(s => s.IsSolution);
            modelBuilder.Entity<SubmissionTag>().HasIndex(st => st.TagId);
            modelBuilder.Entity<PracticeHint>().HasIndex(ph => ph.PracticeId);
            modelBuilder.Entity<QuestionHint>().HasIndex(qh => qh.QuestionId);
            modelBuilder.Entity<Blog>().HasIndex(b => b.AuthorId);
            modelBuilder.Entity<Blog>().HasIndex(b => b.CreateAt);
            modelBuilder.Entity<Comment>().HasIndex(c => c.UserId);
            modelBuilder.Entity<Comment>().HasIndex(c => c.ParentCommentId);
            modelBuilder.Entity<Comment>().HasIndex(c => c.CreateAt);
            modelBuilder.Entity<BlogComment>().HasIndex(bc => bc.BlogId);
            modelBuilder.Entity<SubmissionComment>().HasIndex(sc => sc.SubmissionId);
            modelBuilder.Entity<BlogInteraction>().HasIndex(bi => bi.BlogId);
            modelBuilder.Entity<CommentInteraction>().HasIndex(ci => ci.CommentId);
            modelBuilder.Entity<SubmissionInteraction>().HasIndex(si => si.SubmissionId);
            modelBuilder.Entity<Report>().HasIndex(r => r.UserId);
            modelBuilder.Entity<Report>().HasIndex(r => r.CreateAt);
            modelBuilder.Entity<Payment>().HasIndex(p => p.UserId);
            modelBuilder.Entity<Payment>().HasIndex(p => p.Status);
            modelBuilder.Entity<Payment>().HasIndex(p => p.CreatedAt);
            modelBuilder.Entity<Payment>().HasIndex(p => p.CompletedAt);
            modelBuilder.Entity<Payment>().HasIndex(p => new { p.UserId, p.Status, p.CreatedAt });
            modelBuilder.Entity<PaymentCard>().HasIndex(pc => pc.PaymentId);
            modelBuilder.Entity<PaymentCard>().HasIndex(pc => pc.BankCode);
            modelBuilder.Entity<PaymentQR>().HasIndex(pq => pq.PaymentId);
            modelBuilder.Entity<PaymentQR>().HasIndex(pq => pq.BankCode);
            modelBuilder.Entity<PaymentQR>().HasIndex(pq => pq.ExpiredAt);
            modelBuilder.Entity<PaymentLog>().HasIndex(pl => pl.CreatedAt);
            modelBuilder.Entity<PaymentLog>().HasIndex(pl => pl.PaymentId);
            modelBuilder.Entity<PaymentLog>().HasIndex(pl => pl.Status);

            // Check Constraints (matching SQL)
            modelBuilder.Entity<Group>().HasCheckConstraint("CK_Group_MaxMember", "\"MaxMember\" > 0");
            modelBuilder.Entity<Practice>().HasCheckConstraint("CK_Practice_Score", "\"Score\" >= 0");
            modelBuilder.Entity<Exam>().HasCheckConstraint("CK_Exam_Duration", "\"Duration\" > 0");
            //modelBuilder.Entity<Exam>().HasCheckConstraint("CK_Exam_TotalScore", "\"TotalScore\" >= 0");
            //modelBuilder.Entity<Exam>().HasCheckConstraint("CK_Exam_PassScore", "\"PassScore\" >= 0 AND \"PassScore\" <= \"TotalScore\"");
            modelBuilder.Entity<Question>().HasCheckConstraint("CK_Question_Score", "\"Score\" >= 0");
            modelBuilder.Entity<Testcase>().HasCheckConstraint("CK_Testcase_ExecutionTimeLimit", "\"ExecutionTimeLimit\" > 0");
            modelBuilder.Entity<PaymentCard>().HasCheckConstraint("CK_PaymentCard_ExpiryMonth", "\"ExpiryMonth\" BETWEEN 1 AND 12");
            modelBuilder.Entity<PaymentCard>().HasCheckConstraint("CK_PaymentCard_ExpiryYear", "\"ExpiryYear\" >= EXTRACT(YEAR FROM CURRENT_DATE)");
            modelBuilder.Entity<Payment>().HasCheckConstraint("CK_Payment_Amount", "\"Amount\" > 0");

            // Unique Constraints
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<Group>().HasIndex(g => g.InviteCode).IsUnique();
            modelBuilder.Entity<Group>().HasIndex(g => new { g.OwnId, g.GroupName });
            modelBuilder.Entity<Tag>().HasIndex(t => t.TagName).IsUnique();
            modelBuilder.Entity<Payment>().HasIndex(p => p.ReferenceCode).IsUnique();

            // Partitioning for PaymentLog (PostgreSQL-specific; EF Core supports via extension, but manual for now)
            // You can use Npgsql extensions or raw SQL in migrations for partitions.
            // Example: modelBuilder.Entity<PaymentLog>().ToTable("PaymentLog", tb => tb.IsTemporal(ttb => ttb.HasPeriodStart("CreatedAt").HasPeriodEnd("SomeEndColumn")));
            // For range partitioning, handle in migration scripts.
        }

        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            var now = DateTime.Now;

            foreach (var entry in entries)
            {
                var propertyNames = entry.Properties.Select(p => p.Metadata.Name).ToList();

                bool hasCreateAt = propertyNames.Contains("CreateAt");
                bool hasUpdatedAt = propertyNames.Contains("UpdateAt");

                if (!hasCreateAt && !hasUpdatedAt)
                    continue; // không có trường nào thì bỏ qua

                if (entry.State == EntityState.Added)
                {
                    if (hasCreateAt)
                        entry.Property("CreateAt").CurrentValue = now;

                    if (hasUpdatedAt)
                        entry.Property("UpdateAt").CurrentValue = now;
                }
                else if (entry.State == EntityState.Modified)
                {
                    if (hasUpdatedAt)
                        entry.Property("UpdateAt").CurrentValue = now;
                }
            }
        }

        public class LogAttribute
        {
            public DateTime CreateAt { get; set; }
            public DateTime UpdatedAt { get; set; }
        }
    }
}