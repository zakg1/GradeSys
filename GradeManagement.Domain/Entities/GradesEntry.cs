namespace GradeManagement.Domain.Entities;
using System;
using System.Collections.Generic;


    public class GradeEntry
    {
        public string EntryId { get; set; } = null!;
        public string StudentId { get; set; } = null!;
        public string CourseId { get; set; } = null!;
        public int Value { get; set; }
        public string Status { get; set; } = "DRAFT"; // DRAFT / PENDING_APPROVAL / LOCKED
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string EnteredBy { get; set; } = null!;

        public Student Student { get; set; } = null!;
        public Course Course { get; set; } = null!;
    }

