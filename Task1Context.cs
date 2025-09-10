using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CompanyEFCore;

public partial class Task1Context : DbContext
{
    public Task1Context()
    {
    }

    public Task1Context(DbContextOptions<Task1Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Dependent> Dependents { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<WorksOn> WorksOns { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=Task1;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Dnum).HasName("PK__Departme__24BF7757B3D9B663");

            entity.ToTable("Department");

            entity.HasIndex(e => e.Dname, "UQ__Departme__48779E0B07F71F17").IsUnique();

            entity.HasIndex(e => e.MgrSsn, "UQ__Departme__949D63EFC6842042").IsUnique();

            entity.Property(e => e.Dnum).HasColumnName("DNUM");
            entity.Property(e => e.Dname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DName");
            entity.Property(e => e.MgrSsn)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("MgrSSN");
        });

        modelBuilder.Entity<Dependent>(entity =>
        {
            entity.HasKey(e => new { e.Essn, e.DependentName }).HasName("PK__Dependen__7A25DCCF010B2081");

            entity.ToTable("Dependent");

            entity.Property(e => e.Essn)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ESSN");
            entity.Property(e => e.DependentName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Dependent_Name");
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasOne(d => d.EssnNavigation).WithMany(p => p.Dependents)
                .HasForeignKey(d => d.Essn)
                .HasConstraintName("FK__Dependent__ESSN__45F365D3");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Ssn).HasName("PK__Employee__CA1E8E3DD1BF691A");

            entity.ToTable("Employee");

            entity.Property(e => e.Ssn)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("SSN");
            entity.Property(e => e.Dno).HasColumnName("DNO");
            entity.Property(e => e.Fname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FName");
            entity.Property(e => e.Gender)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Lname)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("LName");
            entity.Property(e => e.SupervisorSsn)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("SupervisorSSN");

            entity.HasOne(d => d.DnoNavigation).WithMany(p => p.Employees)
                .HasForeignKey(d => d.Dno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Employee__DNO__3B75D760");

            entity.HasOne(d => d.SupervisorSsnNavigation).WithMany(p => p.InverseSupervisorSsnNavigation)
                .HasForeignKey(d => d.SupervisorSsn)
                .HasConstraintName("FK__Employee__Superv__3C69FB99");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Pnumber).HasName("PK__Project__DDE0878D2D1146CE");

            entity.ToTable("Project");

            entity.Property(e => e.Pnumber).HasColumnName("PNumber");
            entity.Property(e => e.Dnum).HasColumnName("DNUM");
            entity.Property(e => e.Location)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Pname)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PName");

            entity.HasOne(d => d.DnumNavigation).WithMany(p => p.Projects)
                .HasForeignKey(d => d.Dnum)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Project__DNUM__3F466844");
        });

        modelBuilder.Entity<WorksOn>(entity =>
        {
            entity.HasKey(e => new { e.Essn, e.Pnumber }).HasName("PK__Works_On__EED09794C7A01533");

            entity.ToTable("Works_On");

            entity.Property(e => e.Essn)
                .HasMaxLength(9)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ESSN");
            entity.Property(e => e.Pnumber).HasColumnName("PNumber");
            entity.Property(e => e.Hours).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.EssnNavigation).WithMany(p => p.WorksOns)
                .HasForeignKey(d => d.Essn)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Works_On__ESSN__4222D4EF");

            entity.HasOne(d => d.PnumberNavigation).WithMany(p => p.WorksOns)
                .HasForeignKey(d => d.Pnumber)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Works_On__PNumbe__4316F928");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
