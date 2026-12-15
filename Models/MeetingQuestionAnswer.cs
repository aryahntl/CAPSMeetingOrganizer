
using System;

namespace CAPS_AI_Web.Models
{
    public class MeetingQuestionAnswer
    {
        public long AnswerId { get; set; }

        public long QuestionId { get; set; }

        public long MeetingId { get; set; }

        public long? AnsweredByAttendeeId { get; set; }

        public string AnswerText { get; set; } = string.Empty;

        public bool IsOfficialAnswer { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
