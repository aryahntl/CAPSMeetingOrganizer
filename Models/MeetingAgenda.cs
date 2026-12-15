
using System;

namespace CAPS_AI_Web.Models
{
    public class MeetingAgenda
    {
        public long AgendaId { get; set; }

        public long MeetingId { get; set; }

        public string AgendaTitle { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int DisplayOrder { get; set; }

        public string Status { get; set; } = string.Empty;

        public long? PresenterAttendeeId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
