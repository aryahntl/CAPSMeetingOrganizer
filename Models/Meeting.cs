
using System;

namespace CAPS_AI_Web.Models
{
    public class Meeting
    {
        #region Private Variables

        private long _MeetingId;
        private string _MeetingCode;
        private string _Title;
        private string _Description;
        private string _MeetingType;
        private string _Status;
        private DateTime _ScheduledStartAt;
        private DateTime? _ScheduledEndAt;
        private string _TimeZoneId;
        private string _CreatedByExternalUserId;
        private string _CreatedByName;
        private string _CreatedByEmail;
        private bool _RequireModeration;
        private bool _AllowGuestAccess;
        private bool _AllowQuestions;
        private bool _AllowVoting;
        private DateTime? _StartedAt;
        private DateTime? _EndedAt;
        private DateTime? _CancelledAt;
        private DateTime _CreatedAt;
        private DateTime _UpdatedAt;
        private int _OrganizationID;

        #endregion

        #region Constructor

        public Meeting()
        {
            _MeetingId = 0;
            _MeetingCode = string.Empty;
            _Title = string.Empty;
            _Description = string.Empty;
            _MeetingType = string.Empty;
            _Status = string.Empty;
            _ScheduledStartAt = DateTime.MinValue;
            _TimeZoneId = string.Empty;
            _CreatedByExternalUserId = string.Empty;
            _CreatedByName = string.Empty;
            _CreatedByEmail = string.Empty;
        }

        #endregion

        #region Properties

        public long MeetingId
        {
            get { return _MeetingId; }
            set { _MeetingId = value; }
        }

        public string MeetingCode
        {
            get { return _MeetingCode; }
            set { _MeetingCode = value; }
        }

        public string Title
        {
            get { return _Title; }
            set { _Title = value; }
        }

        public string Description
        {
            get { return _Description; }
            set { _Description = value; }
        }

        public string MeetingType
        {
            get { return _MeetingType; }
            set { _MeetingType = value; }
        }

        public string Status
        {
            get { return _Status; }
            set { _Status = value; }
        }

        public DateTime ScheduledStartAt
        {
            get { return _ScheduledStartAt; }
            set { _ScheduledStartAt = value; }
        }

        public DateTime? ScheduledEndAt
        {
            get { return _ScheduledEndAt; }
            set { _ScheduledEndAt = value; }
        }

        public string TimeZoneId
        {
            get { return _TimeZoneId; }
            set { _TimeZoneId = value; }
        }

        public string CreatedByExternalUserId
        {
            get { return _CreatedByExternalUserId; }
            set { _CreatedByExternalUserId = value; }
        }

        public string CreatedByName
        {
            get { return _CreatedByName; }
            set { _CreatedByName = value; }
        }

        public string CreatedByEmail
        {
            get { return _CreatedByEmail; }
            set { _CreatedByEmail = value; }
        }

        public bool RequireModeration
        {
            get { return _RequireModeration; }
            set { _RequireModeration = value; }
        }

        public bool AllowGuestAccess
        {
            get { return _AllowGuestAccess; }
            set { _AllowGuestAccess = value; }
        }

        public bool AllowQuestions
        {
            get { return _AllowQuestions; }
            set { _AllowQuestions = value; }
        }

        public bool AllowVoting
        {
            get { return _AllowVoting; }
            set { _AllowVoting = value; }
        }

        public DateTime? StartedAt
        {
            get { return _StartedAt; }
            set { _StartedAt = value; }
        }

        public DateTime? EndedAt
        {
            get { return _EndedAt; }
            set { _EndedAt = value; }
        }

        public DateTime? CancelledAt
        {
            get { return _CancelledAt; }
            set { _CancelledAt = value; }
        }

        public DateTime CreatedAt
        {
            get { return _CreatedAt; }
            set { _CreatedAt = value; }
        }

        public DateTime UpdatedAt
        {
            get { return _UpdatedAt; }
            set { _UpdatedAt = value; }
        }

        public int OrganizationID
        {
            get { return _OrganizationID; }
            set { _OrganizationID = value; }
        }

        #endregion
    }
}
