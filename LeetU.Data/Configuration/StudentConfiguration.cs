using LeetU.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LeetU.Data.Configuration
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.ToTable("Student");

            builder.HasIndex(e => e.Id, "IX_Student_Id")
                .IsUnique();

            builder.Property(e => e.DateOfBirth).HasDefaultValueSql("'01/01/1970'");

            builder.HasOne(d => d.Address)
                .WithMany(p => p.Students)
                .HasForeignKey(d => d.AddressId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        }
    }
}
