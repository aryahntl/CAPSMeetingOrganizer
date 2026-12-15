
using System;

namespace CAPS_AI_Web.Models
{
    public class MeetingInvitation
    {
        #region Private Variables

        private long _InvitationId;
        private long _MeetingId;
        private string _Email;
        private string _GuestName;
        private string _InvitationTokenHash;
        private string _InvitationStatus;
        private long? _InvitedByAttendeeId;
        private DateTime _InvitedAt;
        private DateTime? _ExpiresAt;
        private DateTime? _AcceptedAt;
        private DateTime? _RevokedAt;

        #endregion

        #region Constructor

        public MeetingInvitation()
        {
            _InvitationId = 0;
            _MeetingId = 0;
            _Email = string.Empty;
            _GuestName = string.Empty;
            _InvitationTokenHash = string.Empty;
            _InvitationStatus = string.Empty;
        }

        #endregion

        #region Properties

        public long InvitationId
        {
            get { return _InvitationId; }
            set { _InvitationId = value; }
        }

        public long MeetingId
        {
            get { return _MeetingId; }
            set { _MeetingId = value; }
        }

        public string Email
        {
            get { return _Email; }
            set { _Email = value; }
        }

        public string GuestName
        {
            get { return _GuestName; }
            set { _GuestName = value; }
        }

        public string InvitationTokenHash
        {
            get { return _InvitationTokenHash; }
            set { _InvitationTokenHash = value; }
        }

        public string InvitationStatus
        {
            get { return _InvitationStatus; }
            set { _InvitationStatus = value; }
        }

        public long? InvitedByAttendeeId
        {
            get { return _InvitedByAttendeeId; }
            set { _InvitedByAttendeeId = value; }
        }

        public DateTime InvitedAt
        {
            get { return _InvitedAt; }
            set { _InvitedAt = value; }
        }

        public DateTime? ExpiresAt
        {
            get { return _ExpiresAt; }
            set { _ExpiresAt = value; }
        }

        public DateTime? AcceptedAt
        {
            get { return _AcceptedAt; }
            set { _AcceptedAt = value; }
        }

        public DateTime? RevokedAt
        {
            get { return _RevokedAt; }
            set { _RevokedAt = value; }
        }

        #endregion
    }
}
