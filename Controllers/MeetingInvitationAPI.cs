
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using CAPS_AI_Web.Models;
using CAPS_AI_Web.DataAccessService;
using CAPS_AI_Web.Helper;

namespace CAPS_AI_Web.API
{
    public class MeetingInvitationAPI : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // Insert Meeting Invitation
        [HttpPost]
        [Route("MeetingInvitationInsert")]
        public IActionResult MeetingInvitationInsert([FromBody] MeetingInvitation invitation)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MeetingId", invitation.MeetingId),
                    new SqlParameter("@Email", invitation.Email),
                    new SqlParameter("@GuestName", (object?)invitation.GuestName ?? DBNull.Value),
                    new SqlParameter("@InvitationTokenHash", invitation.InvitationTokenHash),
                    new SqlParameter("@InvitationStatus", invitation.InvitationStatus),
                    new SqlParameter("@InvitedByAttendeeId", invitation.InvitedByAttendeeId.HasValue
                        ? (object)invitation.InvitedByAttendeeId.Value : DBNull.Value),
                    new SqlParameter("@InvitedAt", invitation.InvitedAt),
                    new SqlParameter("@ExpiresAt", invitation.ExpiresAt.HasValue
                        ? (object)invitation.ExpiresAt.Value : DBNull.Value),
                    new SqlParameter("@AcceptedAt", invitation.AcceptedAt.HasValue
                        ? (object)invitation.AcceptedAt.Value : DBNull.Value),
                    new SqlParameter("@RevokedAt", invitation.RevokedAt.HasValue
                        ? (object)invitation.RevokedAt.Value : DBNull.Value)
                };

                object? result = DataAccess.ExecuteScalar(
                    CommandType.StoredProcedure,
                    "MeetingInvitationInsert",
                    parameters);

                invitation.InvitationId = result == null || result == DBNull.Value
                    ? 0
                    : Convert.ToInt64(result);

                return Ok(new
                {
                    InvitationId = invitation.InvitationId,
                    MeetingId = invitation.MeetingId
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Update Meeting Invitation
        [HttpPost]
        [Route("MeetingInvitationUpdate")]
        public IActionResult MeetingInvitationUpdate([FromBody] MeetingInvitation invitation)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@InvitationId", invitation.InvitationId),
                    new SqlParameter("@MeetingId", invitation.MeetingId),
                    new SqlParameter("@Email", invitation.Email),
                    new SqlParameter("@GuestName", (object?)invitation.GuestName ?? DBNull.Value),
                    new SqlParameter("@InvitationTokenHash", invitation.InvitationTokenHash),
                    new SqlParameter("@InvitationStatus", invitation.InvitationStatus),
                    new SqlParameter("@InvitedByAttendeeId", invitation.InvitedByAttendeeId.HasValue
                        ? (object)invitation.InvitedByAttendeeId.Value : DBNull.Value),
                    new SqlParameter("@InvitedAt", invitation.InvitedAt),
                    new SqlParameter("@ExpiresAt", invitation.ExpiresAt.HasValue
                        ? (object)invitation.ExpiresAt.Value : DBNull.Value),
                    new SqlParameter("@AcceptedAt", invitation.AcceptedAt.HasValue
                        ? (object)invitation.AcceptedAt.Value : DBNull.Value),
                    new SqlParameter("@RevokedAt", invitation.RevokedAt.HasValue
                        ? (object)invitation.RevokedAt.Value : DBNull.Value)
                };

                object? result = DataAccess.ExecuteScalar(
                    CommandType.StoredProcedure,
                    "MeetingInvitationUpdate",
                    parameters);

                int rowsAffected = result == null || result == DBNull.Value
                    ? 0
                    : Convert.ToInt32(result);

                return Ok(new
                {
                    InvitationId = invitation.InvitationId,
                    MeetingId = invitation.MeetingId,
                    RowsAffected = rowsAffected
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Delete Meeting Invitation
        [HttpPost]
        [Route("MeetingInvitationDelete")]
        public IActionResult MeetingInvitationDelete(long invitationId)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@InvitationId", invitationId)
                };

                object? result = DataAccess.ExecuteScalar(
                    CommandType.StoredProcedure,
                    "MeetingInvitationDelete",
                    parameters);

                long deletedInvitationId = result == null || result == DBNull.Value
                    ? 0
                    : Convert.ToInt64(result);

                return Ok(new
                {
                    InvitationId = invitationId,
                    IsDeleted = deletedInvitationId > 0,
                    Message = deletedInvitationId > 0
                        ? "Invitation deleted successfully."
                        : "Invitation record not found."
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Select Invitation by ID
        [HttpPost]
        [Route("MeetingInvitationSelect")]
        public IActionResult MeetingInvitationSelect(long invitationId)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@InvitationId", invitationId)
                };

                using (SqlDataReader dataReader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingInvitationSelect",
                    parameters))
                {
                    List<MeetingInvitation> MeetingInvitationList =
                        new List<MeetingInvitation>();

                    while (dataReader.Read())
                    {
                        MeetingInvitationList.Add(MakeMeetingInvitation(dataReader));
                    }

                    return Ok(new { MeetingInvitationList });
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Select All Invitations by Organization
        [HttpPost]
        [Route("MeetingInvitationSelectAll")]
        public IActionResult MeetingInvitationSelectAll(int organizationID)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@OrganizationID", organizationID)
                };

                using (SqlDataReader dataReader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingInvitationSelectAll",
                    parameters))
                {
                    List<MeetingInvitation> MeetingInvitationList =
                        new List<MeetingInvitation>();

                    while (dataReader.Read())
                    {
                        MeetingInvitationList.Add(MakeMeetingInvitation(dataReader));
                    }

                    return Ok(new { MeetingInvitationList });
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Select All Invitations by Meeting
        [HttpPost]
        [Route("MeetingInvitationSelectAllByMeetingId")]
        public IActionResult MeetingInvitationSelectAllByMeetingId(long meetingId)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MeetingId", meetingId)
                };

                using (SqlDataReader dataReader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingInvitationSelectAllByMeetingId",
                    parameters))
                {
                    List<MeetingInvitation> MeetingInvitationList =
                        new List<MeetingInvitation>();

                    while (dataReader.Read())
                    {
                        MeetingInvitationList.Add(MakeMeetingInvitation(dataReader));
                    }

                    return Ok(new { MeetingInvitationList });
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Select All Invitations by Query
        [HttpPost]
        [Route("MeetingInvitationSelectAllByQuery")]
        public IActionResult MeetingInvitationSelectAllByQuery(
            int organizationID,
            string Query,
            string OrderByColumns)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@OrganizationID", organizationID),
                    new SqlParameter("@Query", Query ?? string.Empty),
                    new SqlParameter("@OrderByColumns", OrderByColumns ?? "InvitedAt")
                };

                using (SqlDataReader dataReader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingInvitationSelectAllByQuery",
                    parameters))
                {
                    List<MeetingInvitation> MeetingInvitationList =
                        new List<MeetingInvitation>();

                    while (dataReader.Read())
                    {
                        MeetingInvitationList.Add(MakeMeetingInvitation(dataReader));
                    }

                    return Ok(new { MeetingInvitationList });
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Map DataReader to MeetingInvitation Model
        public MeetingInvitation MakeMeetingInvitation(SqlDataReader dataReader)
        {
            MeetingInvitation invitation = new MeetingInvitation();

            invitation.InvitationId = DataAccess.GetInt64(dataReader, "InvitationId", 0);
            invitation.MeetingId = DataAccess.GetInt64(dataReader, "MeetingId", 0);
            invitation.Email = DataAccess.GetString(dataReader, "Email", string.Empty);
            invitation.GuestName = DataAccess.GetString(dataReader, "GuestName", string.Empty);

            // InvitationTokenHash is intentionally not returned to clients.

            invitation.InvitationStatus = DataAccess.GetString(dataReader, "InvitationStatus", string.Empty);
            invitation.InvitedByAttendeeId = DataAccess.GetNullableInt64(dataReader, "InvitedByAttendeeId");
            invitation.InvitedAt = DataAccess.GetDateTime(dataReader, "InvitedAt", DateTime.MinValue);
            invitation.ExpiresAt = DataAccess.GetNullableDateTime(dataReader, "ExpiresAt");
            invitation.AcceptedAt = DataAccess.GetNullableDateTime(dataReader, "AcceptedAt");
            invitation.RevokedAt = DataAccess.GetNullableDateTime(dataReader, "RevokedAt");

            return invitation;
        }
    }
}
