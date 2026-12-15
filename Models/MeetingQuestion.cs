
using System;

namespace CAPS_AI_Web.Models
{
    public class MeetingQuestion
    {
        public long QuestionId { get; set; }

        public long MeetingId { get; set; }

        public long UserId { get; set; }

        public long? AgendaId { get; set; }

        public string QuestionText { get; set; } = string.Empty;

        public string? Category { get; set; }

        public string Priority { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public bool IsAnonymous { get; set; }

        public int? QueuePosition { get; set; }

        public DateTime SubmittedAt { get; set; }

        public DateTime? SpeakingStartedAt { get; set; }

        public DateTime? AnsweredAt { get; set; }

        public DateTime? WithdrawnAt { get; set; }

        public string? OrganizerNote { get; set; }

        // Used internally for withdrawal-token validation.
        // Never return this property in API responses.
        public string? WithdrawalTokenHash { get; set; }

        public DateTime UpdatedAt { get; set; }

        // Computed by SQL Server.
        public long? SpeakingDurationSeconds { get; set; }
    }
}
