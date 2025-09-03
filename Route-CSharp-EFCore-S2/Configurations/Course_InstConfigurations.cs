using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Route_CSharp_EFCore_S2.Models;

namespace Route_CSharp_EFCore_S2.Configurations
{
    public class Course_InstConfigurations : IEntityTypeConfiguration<Course_Inst>
    {
        public void Configure(EntityTypeBuilder<Course_Inst> builder)
        {
            builder.HasKey(ci => new { ci.Crs_Id, ci.Ins_Id });

            builder.HasOne(ci => ci.Course)
                   .WithMany(c => c.Course_Insts)
                   .HasForeignKey(ci => ci.Crs_Id);

            builder.HasOne(ci => ci.Course)
                   .WithMany(c => c.Course_Insts)
                   .HasForeignKey(ci => ci.Crs_Id);

            builder.HasOne(ci => ci.Instructor)
                   .WithMany(i => i.Course_Insts)
                   .HasForeignKey(ci => ci.Ins_Id);
        }
    }
}
