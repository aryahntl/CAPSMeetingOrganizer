
using System;

namespace CAPS_AI_Web.Models
{
    public class MeetingAttendee
    {
        #region Private Variables

        private long _UserId;
        private long _MeetingId;
        private string _ParticipantType;
        private string _ExternalUserId;
        private string _Name;
        private string _Email;
        private string _Organization;
        private string _Role;
        private DateTime _JoinedAt;
        private DateTime? _LastSeenAt;
        private DateTime? _LeftAt;
        private string _SessionTokenHash;
        private DateTime? _SessionTokenExpiresAt;
        private DateTime _CreatedAt;

        #endregion

        #region Constructor

        public MeetingAttendee()
        {
            _UserId = 0;
            _MeetingId = 0;
            _ParticipantType = string.Empty;
            _ExternalUserId = string.Empty;
            _Name = string.Empty;
            _Email = string.Empty;
            _Organization = string.Empty;
            _Role = string.Empty;
            _SessionTokenHash = string.Empty;
        }

        #endregion

        #region Properties

        public long UserId
        {
            get { return _UserId; }
            set { _UserId = value; }
        }

        public long MeetingId
        {
            get { return _MeetingId; }
            set { _MeetingId = value; }
        }

        public string ParticipantType
        {
            get { return _ParticipantType; }
            set { _ParticipantType = value; }
        }

        public string ExternalUserId
        {
            get { return _ExternalUserId; }
            set { _ExternalUserId = value; }
        }

        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        public string Email
        {
            get { return _Email; }
            set { _Email = value; }
        }

        public string Organization
        {
            get { return _Organization; }
            set { _Organization = value; }
        }

        public string Role
        {
            get { return _Role; }
            set { _Role = value; }
        }

        public DateTime JoinedAt
        {
            get { return _JoinedAt; }
            set { _JoinedAt = value; }
        }

        public DateTime? LastSeenAt
        {
            get { return _LastSeenAt; }
            set { _LastSeenAt = value; }
        }

        public DateTime? LeftAt
        {
            get { return _LeftAt; }
            set { _LeftAt = value; }
        }

        public string SessionTokenHash
        {
            get { return _SessionTokenHash; }
            set { _SessionTokenHash = value; }
        }

        public DateTime? SessionTokenExpiresAt
        {
            get { return _SessionTokenExpiresAt; }
            set { _SessionTokenExpiresAt = value; }
        }

        public DateTime CreatedAt
        {
            get { return _CreatedAt; }
            set { _CreatedAt = value; }
        }

        #endregion
    }
}
