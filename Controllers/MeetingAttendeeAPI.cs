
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
    public class MeetingAttendeeAPI : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // Insert Meeting Attendee

        [HttpPost]
        [Route("MeetingAttendeeInsert")]
        public IActionResult MeetingAttendeeInsert([FromBody] MeetingAttendee attendee)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@MeetingId", attendee.MeetingId),
            new SqlParameter("@ParticipantType", attendee.ParticipantType),
            new SqlParameter("@ExternalUserId", (object?)attendee.ExternalUserId ?? DBNull.Value),
            new SqlParameter("@Name", attendee.Name),
            new SqlParameter("@Email", (object?)attendee.Email ?? DBNull.Value),
            new SqlParameter("@Organization", (object?)attendee.Organization ?? DBNull.Value),
            new SqlParameter("@Role", attendee.Role),
            new SqlParameter("@JoinedAt", attendee.JoinedAt),
            new SqlParameter("@LastSeenAt", attendee.LastSeenAt.HasValue
                ? (object)attendee.LastSeenAt.Value : DBNull.Value),
            new SqlParameter("@LeftAt", attendee.LeftAt.HasValue
                ? (object)attendee.LeftAt.Value : DBNull.Value),
            new SqlParameter("@SessionTokenHash", (object?)attendee.SessionTokenHash ?? DBNull.Value),
            new SqlParameter("@SessionTokenExpiresAt", attendee.SessionTokenExpiresAt.HasValue
                ? (object)attendee.SessionTokenExpiresAt.Value : DBNull.Value)
                };

                long insertedUserId = Convert.ToInt64(
                    DataAccess.ExecuteScalar(
                        CommandType.StoredProcedure,
                        "MeetingAttendeeInsert",
                        parameters));

                return Ok(new
                {
                    UserId = insertedUserId,
                    MeetingId = attendee.MeetingId
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        // Update Meeting Attendee

        [HttpPost]
        [Route("MeetingAttendeeUpdate")]
        public IActionResult MeetingAttendeeUpdate([FromBody] MeetingAttendee attendee)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@UserId", attendee.UserId),
            new SqlParameter("@MeetingId", attendee.MeetingId),
            new SqlParameter("@ParticipantType", attendee.ParticipantType),
            new SqlParameter("@ExternalUserId", (object?)attendee.ExternalUserId ?? DBNull.Value),
            new SqlParameter("@Name", attendee.Name),
            new SqlParameter("@Email", (object?)attendee.Email ?? DBNull.Value),
            new SqlParameter("@Organization", (object?)attendee.Organization ?? DBNull.Value),
            new SqlParameter("@Role", attendee.Role),
            new SqlParameter("@JoinedAt", attendee.JoinedAt),
            new SqlParameter("@LastSeenAt", attendee.LastSeenAt.HasValue
                ? (object)attendee.LastSeenAt.Value : DBNull.Value),
            new SqlParameter("@LeftAt", attendee.LeftAt.HasValue
                ? (object)attendee.LeftAt.Value : DBNull.Value),
            new SqlParameter("@SessionTokenHash", (object?)attendee.SessionTokenHash ?? DBNull.Value),
            new SqlParameter("@SessionTokenExpiresAt", attendee.SessionTokenExpiresAt.HasValue
                ? (object)attendee.SessionTokenExpiresAt.Value : DBNull.Value)
                };

                object? result = DataAccess.ExecuteScalar(
                    CommandType.StoredProcedure,
                    "MeetingAttendeeUpdate",
                    parameters);

                int rowsAffected = result == null || result == DBNull.Value
                    ? 0
                    : Convert.ToInt32(result);

                return Ok(new
                {
                    UserId = attendee.UserId,
                    MeetingId = attendee.MeetingId,
                    RowsAffected = rowsAffected
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Delete Meeting Attendee

        [HttpPost]
        [Route("MeetingAttendeeDelete")]
        public IActionResult MeetingAttendeeDelete(long userId, long meetingId)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@UserId", userId),
            new SqlParameter("@MeetingId", meetingId)
                };

                object? result = DataAccess.ExecuteScalar(
                    CommandType.StoredProcedure,
                    "MeetingAttendeeDelete",
                    parameters);

                long deletedUserId = result == null || result == DBNull.Value
                    ? 0
                    : Convert.ToInt64(result);

                if (deletedUserId == 0)
                {
                    return Ok(new
                    {
                        UserId = userId,
                        MeetingId = meetingId,
                        IsDeleted = false,
                        Message = "Attendee record not found."
                    });
                }

                return Ok(new
                {
                    UserId = deletedUserId,
                    MeetingId = meetingId,
                    IsDeleted = true,
                    Message = "Attendee deleted successfully."
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        // Select Attendee
        [HttpPost]
        [Route("MeetingAttendeeSelect")]
        public IActionResult MeetingAttendeeSelect(long userId, long meetingId)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@MeetingId", meetingId)
                };

                using (SqlDataReader dataReader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingAttendeeSelect",
                    parameters))
                {
                    List<MeetingAttendee> MeetingAttendeeList = new List<MeetingAttendee>();

                    while (dataReader.Read())
                    {
                        MeetingAttendeeList.Add(MakeMeetingAttendee(dataReader));
                    }

                    return Ok(new { MeetingAttendeeList });
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Select All Attendees by Organization
        [HttpPost]
        [Route("MeetingAttendeeSelectAll")]
        public IActionResult MeetingAttendeeSelectAll(int organizationID)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@OrganizationID", organizationID)
                };

                using (SqlDataReader dataReader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingAttendeeSelectAll",
                    parameters))
                {
                    List<MeetingAttendee> MeetingAttendeeList = new List<MeetingAttendee>();

                    while (dataReader.Read())
                    {
                        MeetingAttendeeList.Add(MakeMeetingAttendee(dataReader));
                    }

                    return Ok(new { MeetingAttendeeList });
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Select All Attendees by Meeting
        [HttpPost]
        [Route("MeetingAttendeeSelectAllByMeetingId")]
        public IActionResult MeetingAttendeeSelectAllByMeetingId(long meetingId)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MeetingId", meetingId)
                };

                using (SqlDataReader dataReader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingAttendeeSelectAllByMeetingId",
                    parameters))
                {
                    List<MeetingAttendee> MeetingAttendeeList = new List<MeetingAttendee>();

                    while (dataReader.Read())
                    {
                        MeetingAttendeeList.Add(MakeMeetingAttendee(dataReader));
                    }

                    return Ok(new { MeetingAttendeeList });
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Select All Attendees by Query
        [HttpPost]
        [Route("MeetingAttendeeSelectAllByQuery")]
        public IActionResult MeetingAttendeeSelectAllByQuery(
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
            new SqlParameter("@OrderByColumns", OrderByColumns ?? "CreatedAt")
                };

                using (SqlDataReader dataReader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingAttendeeSelectAllByQuery",
                    parameters))
                {
                    List<MeetingAttendee> MeetingAttendeeList = new List<MeetingAttendee>();

                    while (dataReader.Read())
                    {
                        MeetingAttendeeList.Add(MakeMeetingAttendee(dataReader));
                    }

                    return Ok(new { MeetingAttendeeList });
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Map DataReader to MeetingAttendee Model
        public MeetingAttendee MakeMeetingAttendee(SqlDataReader dataReader)
        {
            MeetingAttendee attendee = new MeetingAttendee();

            attendee.UserId = DataAccess.GetInt64(dataReader, "UserId", 0);
            attendee.MeetingId = DataAccess.GetInt64(dataReader, "MeetingId", 0);
            attendee.ParticipantType = DataAccess.GetString(dataReader, "ParticipantType", string.Empty);
            attendee.ExternalUserId = DataAccess.GetString(dataReader, "ExternalUserId", string.Empty);
            attendee.Name = DataAccess.GetString(dataReader, "Name", string.Empty);
            attendee.Email = DataAccess.GetString(dataReader, "Email", string.Empty);
            attendee.Organization = DataAccess.GetString(dataReader, "Organization", string.Empty);
            attendee.Role = DataAccess.GetString(dataReader, "Role", string.Empty);
            attendee.JoinedAt = DataAccess.GetDateTime(dataReader, "JoinedAt", DateTime.MinValue);
            attendee.LastSeenAt = DataAccess.GetNullableDateTime(dataReader, "LastSeenAt");
            attendee.LeftAt = DataAccess.GetNullableDateTime(dataReader, "LeftAt");
            attendee.SessionTokenHash = DataAccess.GetString(dataReader, "SessionTokenHash", string.Empty);
            attendee.SessionTokenExpiresAt = DataAccess.GetNullableDateTime(dataReader, "SessionTokenExpiresAt");
            attendee.CreatedAt = DataAccess.GetDateTime(dataReader, "CreatedAt", DateTime.MinValue);

            return attendee;
        }
    }
}
