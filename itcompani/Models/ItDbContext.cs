using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace itcompani.Models;

public partial class ItDbContext : DbContext
{
    public ItDbContext()
    {
    }

    public ItDbContext(DbContextOptions<ItDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Post> Posts { get; set; }

    public virtual DbSet<Prioritet> Prioritets { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<ProjectStatus> ProjectStatuses { get; set; }

    public virtual DbSet<ProjectUser> ProjectUsers { get; set; }

    public virtual DbSet<RoleUser> RoleUsers { get; set; }

    public virtual DbSet<Tasc> Tascs { get; set; }

    public virtual DbSet<TascStatus> TascStatuses { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=it_db;Username=postgres;Password=1111");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Post>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_posts_id");

            entity.ToTable("posts");

            entity.HasIndex(e => e.PostName, "un_posts_post_name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PostName).HasColumnName("post_name");
        });

        modelBuilder.Entity<Prioritet>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_prioritets_id");

            entity.ToTable("prioritets");

            entity.HasIndex(e => e.PrioritetName, "un_prioritets_prioritet_name").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PrioritetName).HasColumnName("prioritet_name");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_projects_id");

            entity.ToTable("projects");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateStart).HasColumnName("date_start");
            entity.Property(e => e.IdMenedger).HasColumnName("id_menedger");
            entity.Property(e => e.IdProjectStatus).HasColumnName("id_project_status");
            entity.Property(e => e.ProjectName).HasColumnName("project_name");
            entity.Property(e => e.ProjectOpis).HasColumnName("project_opis");

            entity.HasOne(d => d.IdMenedgerNavigation).WithMany(p => p.Projects)
                .HasForeignKey(d => d.IdMenedger)
                .HasConstraintName("fk_projects_to_users");

            entity.HasOne(d => d.IdProjectStatusNavigation).WithMany(p => p.Projects)
                .HasForeignKey(d => d.IdProjectStatus)
                .HasConstraintName("fk_projects_to_project_statuses");
        });

        modelBuilder.Entity<ProjectStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_project_statuses_id");

            entity.ToTable("project_statuses");

            entity.HasIndex(e => e.ProjectStatus1, "un_project_status_project_statuses").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ProjectStatus1).HasColumnName("project_status");
        });

        modelBuilder.Entity<ProjectUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_project_users_id");

            entity.ToTable("project_users");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdProdjekt).HasColumnName("id_prodjekt");
            entity.Property(e => e.IdRoleUser).HasColumnName("id_role_user");
            entity.Property(e => e.IdUser).HasColumnName("id_user");

            entity.HasOne(d => d.IdProdjektNavigation).WithMany(p => p.ProjectUsers)
                .HasForeignKey(d => d.IdProdjekt)
                .HasConstraintName("fk_projects_users_to_projects");

            entity.HasOne(d => d.IdRoleUserNavigation).WithMany(p => p.ProjectUsers)
                .HasForeignKey(d => d.IdRoleUser)
                .HasConstraintName("fk_projects_users_to_role_users");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.ProjectUsers)
                .HasForeignKey(d => d.IdUser)
                .HasConstraintName("fk_projects_users_to_users");
        });

        modelBuilder.Entity<RoleUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_post_id");

            entity.ToTable("role_users");

            entity.HasIndex(e => e.RoleUser1, "un_role_user_role_users").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.RoleUser1).HasColumnName("role_user");
        });

        modelBuilder.Entity<Tasc>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_tascs_id");

            entity.ToTable("tascs");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DateCreate).HasColumnName("date_create");
            entity.Property(e => e.DateResult).HasColumnName("date_result");
            entity.Property(e => e.IdPrioritet).HasColumnName("id_prioritet");
            entity.Property(e => e.IdProjectUsers).HasColumnName("id_project_users");
            entity.Property(e => e.IdTascStatus).HasColumnName("id_tasc_status");
            entity.Property(e => e.TascName).HasColumnName("tasc_name");
            entity.Property(e => e.TascOpis).HasColumnName("tasc_opis");

            entity.HasOne(d => d.IdPrioritetNavigation).WithMany(p => p.Tascs)
                .HasForeignKey(d => d.IdPrioritet)
                .HasConstraintName("fk_tascs_to_prioritets");

            entity.HasOne(d => d.IdProjectUsersNavigation).WithMany(p => p.Tascs)
                .HasForeignKey(d => d.IdProjectUsers)
                .HasConstraintName("fk_tascs_toproject_users");

            entity.HasOne(d => d.IdTascStatusNavigation).WithMany(p => p.Tascs)
                .HasForeignKey(d => d.IdTascStatus)
                .HasConstraintName("fk_tascs_to_tasc_statuses");
        });

        modelBuilder.Entity<TascStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_tasc_statuses_id");

            entity.ToTable("tasc_statuses");

            entity.HasIndex(e => e.TascStatus1, "un_tasc_statuses_tasc_status").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.TascStatus1).HasColumnName("tasc_status");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_users_id");

            entity.ToTable("users");

            entity.HasIndex(e => e.Email, "un_users_email").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.IdPost).HasColumnName("id_post");
            entity.Property(e => e.Passvord).HasColumnName("passvord");
            entity.Property(e => e.UserName).HasColumnName("user_name");

            entity.HasOne(d => d.IdPostNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdPost)
                .HasConstraintName("fk_user_to_posts");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
