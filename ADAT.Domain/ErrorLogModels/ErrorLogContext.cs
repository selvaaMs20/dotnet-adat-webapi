using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ADATAuditProcessApp.ErrorLogModels;

public partial class ErrorLogContext : DbContext
{
    public ErrorLogContext()
    {
    }

    public ErrorLogContext(DbContextOptions<ErrorLogContext> options)
        : base(options)
    {
    }

    
    public virtual DbSet<ErrorLog> ErrorLogs { get; set; }

    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=adatdb.database.windows.net,1433;Initial Catalog=ADATDBDev;Persist Security Info=False;User ID=adatadmin;Password=Athen@2023;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
       
        
        modelBuilder.Entity<ErrorLog>(entity =>
        {
            entity.Property(e => e.ErrorMessage).HasMaxLength(2000);
            entity.Property(e => e.LogTime).HasColumnType("datetime");
            entity.Property(e => e.LogTraceId).HasMaxLength(50);
        });

       
        

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
