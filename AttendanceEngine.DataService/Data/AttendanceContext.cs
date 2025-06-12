using System.Text.Json;
using AttendanceEngine.Entities.DbSet.Academic;
using AttendanceEngine.Entities.DbSet.Attendance;
using AttendanceEngine.Entities.DbSet.Device;
using AttendanceEngine.Entities.DbSet.Identity;
using AttendanceEngine.Entities.DbSet.Schedule;
using AttendanceEngine.Entities.DbSet.Users;
using Microsoft.EntityFrameworkCore;


namespace AttendanceEngine.DataService.Data;

public class AttendanceContext : DbContext
{

    public AttendanceContext(DbContextOptions<AttendanceContext> options) : base(options)
    {
        
    }
    // User
    public DbSet<User> Users { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Staff> Staffs { get; set; }
    
    public DbSet<Credentials> Credentials { get; set; }
    public DbSet<Identity> Identities { get; set; }
    
    public DbSet<Device> Devices { get; set; }
    public DbSet<Detection> Detections { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Attendance> Attendances { get; set; }
    public DbSet<Classroom> Classrooms { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.Navigation(u => u.Credentials)
                .AutoInclude();
            
            entity.HasKey(user => user.Username);
            entity.HasIndex(user => user.Username);
 
            entity.OwnsOne(user => user.Credentials);
            
            entity.HasDiscriminator<string>("Type")
                .HasValue<Staff>("Staff")
                .HasValue<Student>("Student");
        });

        modelBuilder.Entity<Student>()
            .HasOne(student => student.Advisor)
            .WithMany(advisor => advisor.AdvisedStudents);

        modelBuilder.Entity<Identity>()
            .Property(s => s.Embeddings)
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonSerializerOptions.Default),
                v => JsonSerializer.Deserialize<float[]>(v, JsonSerializerOptions.Default))
            .HasColumnType("jsonb");

        base.OnModelCreating(modelBuilder);
    }
}