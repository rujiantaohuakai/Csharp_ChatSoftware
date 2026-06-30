using Microsoft.EntityFrameworkCore;
using ChatSoftware.Server.Models;

namespace ChatSoftware.Server.Data;

public class ChatDbContext : DbContext
{
    public ChatDbContext(DbContextOptions<ChatDbContext> options) : base(options)
    {
    }

    public DbSet<UserInfo> Users => Set<UserInfo>();
    public DbSet<FriendRelation> FriendRelations => Set<FriendRelation>();
    public DbSet<FriendRequest> FriendRequests => Set<FriendRequest>();
    public DbSet<GroupInfo> Groups => Set<GroupInfo>();
    public DbSet<GroupMember> GroupMembers => Set<GroupMember>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<FileRecord> FileRecords => Set<FileRecord>();
    public DbSet<OfflineMessage> OfflineMessages => Set<OfflineMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserInfo>(entity =>
        {
            entity.ToTable("Users");
            entity.HasKey(x => x.UserId);
            entity.HasIndex(x => x.Account).IsUnique();
            entity.Property(x => x.Account).HasMaxLength(50);
            entity.Property(x => x.PasswordHash).HasMaxLength(255);
            entity.Property(x => x.PasswordSalt).HasMaxLength(100);
            entity.Property(x => x.NickName).HasMaxLength(50);
            entity.Property(x => x.AvatarPath).HasMaxLength(255);
        });

        modelBuilder.Entity<FriendRelation>(entity =>
        {
            entity.ToTable("FriendRelations");
            entity.HasKey(x => x.RelationId);
            entity.HasIndex(x => new { x.UserId, x.FriendUserId }).IsUnique();
            entity.Property(x => x.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<FriendRequest>(entity =>
        {
            entity.ToTable("FriendRequests");
            entity.HasKey(x => x.RequestId);
            entity.HasIndex(x => new { x.SenderId, x.ReceiverId, x.Status });
            entity.Property(x => x.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<GroupInfo>(entity =>
        {
            entity.ToTable("Groups");
            entity.HasKey(x => x.GroupId);
            entity.Property(x => x.GroupName).HasMaxLength(100);
            entity.Property(x => x.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<GroupMember>(entity =>
        {
            entity.ToTable("GroupMembers");
            entity.HasKey(x => x.GroupMemberId);
            entity.HasIndex(x => new { x.GroupId, x.UserId }).IsUnique();
            entity.Property(x => x.Role).HasMaxLength(20);
        });

        modelBuilder.Entity<ChatMessage>(entity =>
        {
            entity.ToTable("ChatMessages");
            entity.HasKey(x => x.MessageId);
            entity.HasIndex(x => new { x.IsGroupMessage, x.TargetId, x.SendTime });
            entity.HasIndex(x => new { x.SenderId, x.SendTime });
            entity.Property(x => x.MessageType).HasMaxLength(20);
            entity.Property(x => x.Status).HasMaxLength(20);
        });

        modelBuilder.Entity<FileRecord>(entity =>
        {
            entity.ToTable("FileRecords");
            entity.HasKey(x => x.FileRecordId);
            entity.HasIndex(x => x.ChatMessageId).IsUnique();
            entity.Property(x => x.FileName).HasMaxLength(255);
            entity.Property(x => x.FileType).HasMaxLength(50);
            entity.Property(x => x.FilePath).HasMaxLength(500);
        });

        modelBuilder.Entity<OfflineMessage>(entity =>
        {
            entity.ToTable("OfflineMessages");
            entity.HasKey(x => x.OfflineMessageId);
            entity.HasIndex(x => new { x.ReceiverId, x.IsPushed });
        });
    }
}

