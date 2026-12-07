using EFF_Core_session_2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFF_Core_session_2.Configrations
{
    public class EventConfigrations : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.ToTable("Event");

            builder.Property(E => E.title)
                .HasColumnName("Title")
                .HasColumnType("varchar(50");
                

            builder.Property(E => E.detailed_description)
                .HasColumnName("Description")
                .HasColumnType("varchar(100)");
                

            builder.Property(p => p.startDate)
                .HasColumnName("startDate")
                .HasColumnType("Date");

            builder.Property(E => E.endDate)
                .HasColumnName("endDate")
                .HasColumnType("Date")
                .IsRequired(false);


            builder.Property(M => M.numOfattendees)
                .HasColumnName("numberOfAttendees")
                .HasColumnType("int");


            builder.HasOne(o => o.organizer)
                .WithMany(o => o.events)
                .HasForeignKey(o => o.organizerId);
            



                
        }
    }
}
