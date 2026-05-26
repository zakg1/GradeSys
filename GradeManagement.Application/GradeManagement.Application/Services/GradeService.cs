using GradeManagement.Domain.Entities;
using GradeManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GradeManagement.Api.Services
{
    public class GradeService
    {
        private readonly GradesDbContext _context;

        public GradeService(GradesDbContext context)
        {
            _context = context;
        }

        public async Task<GradeEntry> EnterGradeAsync(string studentId, string courseId, int value, string instructorId)
        {
            if (value < 0 || value > 100)
                throw new Exception("Invalid grade value");

            var entry = new GradeEntry
            {
                EntryId = Guid.NewGuid().ToString(),
                StudentId = studentId,
                CourseId = courseId,
                Value = value,
                Status = "DRAFT",
                Timestamp = DateTime.UtcNow,
                EnteredBy = instructorId
            };

            _context.GradeEntries.Add(entry);

            _context.AuditLogs.Add(new AuditLog
            {
                LogId = Guid.NewGuid().ToString(),
                EntityType = "GradeEntry",
                EntityId = entry.EntryId,
                Action = "CREATE",
                Actor = instructorId,
                Timestamp = DateTime.UtcNow,
                Details = $"Grade {value} entered for student {studentId}"
            });

            await _context.SaveChangesAsync();
            return entry;
        }

        public async Task<bool> LockGradesAsync(string courseId, string instructorId)
        {
            var entries = await _context.GradeEntries
                .Where(e => e.CourseId == courseId)
                .ToListAsync();

            if (!entries.Any())
                throw new Exception("No grades found");

            foreach (var entry in entries)
                entry.Status = "LOCKED";

            var lockObj = new GradeLock
            {
                LockId = Guid.NewGuid().ToString(),
                CourseId = courseId,
                LockedBy = instructorId,
                LockedAt = DateTime.UtcNow,
                LockToken = Guid.NewGuid().ToString()
            };

            _context.GradeLocks.Add(lockObj);

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
