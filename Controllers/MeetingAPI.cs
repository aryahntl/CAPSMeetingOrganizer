
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using CAPS_AI_Web.Models;
using CAPS_AI_Web.DataAccessService;
using CAPS_AI_Web.Helper;

namespace CAPS_AI_Web.API
{
    public class MeetingAPI : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // Insert Meeting

        // Insert Meeting
        [HttpPost]
        [Route("MeetingInsert")]
        public IActionResult MeetingInsert([FromBody] Meeting meeting)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@OrganizationID", meeting.OrganizationID),
            new SqlParameter("@MeetingCode", meeting.MeetingCode),
            new SqlParameter("@Title", meeting.Title),
            new SqlParameter("@Description", (object?)meeting.Description ?? DBNull.Value),
            new SqlParameter("@MeetingType", meeting.MeetingType),
            new SqlParameter("@Status", meeting.Status),
            new SqlParameter("@ScheduledStartAt", meeting.ScheduledStartAt),

            new SqlParameter("@ScheduledEndAt", SqlDbType.DateTime2)
            {
                Value = (object?)meeting.ScheduledEndAt ?? DBNull.Value
            },

            new SqlParameter("@TimeZoneId", (object?)meeting.TimeZoneId ?? DBNull.Value),
            new SqlParameter("@CreatedByExternalUserId", meeting.CreatedByExternalUserId),
            new SqlParameter("@CreatedByName", (object?)meeting.CreatedByName ?? DBNull.Value),
            new SqlParameter("@CreatedByEmail", (object?)meeting.CreatedByEmail ?? DBNull.Value),
            new SqlParameter("@RequireModeration", meeting.RequireModeration),
            new SqlParameter("@AllowGuestAccess", meeting.AllowGuestAccess),
            new SqlParameter("@AllowQuestions", meeting.AllowQuestions),
            new SqlParameter("@AllowVoting", meeting.AllowVoting),

            // Meeting Lifecycle Fields
            new SqlParameter("@StartedAt", SqlDbType.DateTime2)
            {
                Value = (object?)meeting.StartedAt ?? DBNull.Value
            },

            new SqlParameter("@EndedAt", SqlDbType.DateTime2)
            {
                Value = (object?)meeting.EndedAt ?? DBNull.Value
            },

            new SqlParameter("@CancelledAt", SqlDbType.DateTime2)
            {
                Value = (object?)meeting.CancelledAt ?? DBNull.Value
            }
                };

                meeting.MeetingId = Convert.ToInt64(
                    DataAccess.ExecuteScalar(
                        CommandType.StoredProcedure,
                        "MeetingInsert",
                        parameters));

                return Ok(new { MeetingId = meeting.MeetingId });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        // Update Meeting
        [HttpPost]
        [Route("MeetingUpdate")]
        public IActionResult MeetingUpdate([FromBody] Meeting meeting)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MeetingId", meeting.MeetingId),
                    new SqlParameter("@OrganizationID", meeting.OrganizationID),
                    new SqlParameter("@MeetingCode", meeting.MeetingCode),
                    new SqlParameter("@Title", meeting.Title),
                    new SqlParameter("@Description", (object?)meeting.Description ?? DBNull.Value),
                    new SqlParameter("@MeetingType", meeting.MeetingType),
                    new SqlParameter("@Status", meeting.Status),
                    new SqlParameter("@ScheduledStartAt", meeting.ScheduledStartAt),
                    new SqlParameter("@ScheduledEndAt", meeting.ScheduledEndAt.HasValue
                        ? (object)meeting.ScheduledEndAt.Value : SqlDateTime.Null),
                    new SqlParameter("@TimeZoneId", (object?)meeting.TimeZoneId ?? DBNull.Value),
                    new SqlParameter("@CreatedByExternalUserId", meeting.CreatedByExternalUserId),
                    new SqlParameter("@CreatedByName", (object?)meeting.CreatedByName ?? DBNull.Value),
                    new SqlParameter("@CreatedByEmail", (object?)meeting.CreatedByEmail ?? DBNull.Value),
                    new SqlParameter("@RequireModeration", meeting.RequireModeration),
                    new SqlParameter("@AllowGuestAccess", meeting.AllowGuestAccess),
                    new SqlParameter("@AllowQuestions", meeting.AllowQuestions),
                    new SqlParameter("@AllowVoting", meeting.AllowVoting)
                };

                int rowsAffected = DataAccess.ExecuteNonQuery(
                    CommandType.StoredProcedure,
                    "MeetingUpdate",
                    parameters);

                return Ok(new { MeetingId = meeting.MeetingId, RowsAffected = rowsAffected });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Delete Meeting
        [HttpPost]
        [Route("MeetingDelete")]
        public IActionResult MeetingDelete(long meetingId)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MeetingId", meetingId)
                };

                object? result = DataAccess.ExecuteScalar(
                    CommandType.StoredProcedure,
                    "MeetingDelete",
                    parameters);

                long deletedMeetingId = result == null || result == DBNull.Value
                    ? 0
                    : Convert.ToInt64(result);

                return Ok(new { MeetingId = deletedMeetingId });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Select Meeting by ID
        [HttpPost]
        [Route("MeetingSelect")]
        public IActionResult MeetingSelect(long meetingId)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MeetingId", meetingId)
                };

                using (SqlDataReader dataReader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingSelect",
                    parameters))
                {
                    List<Meeting> MeetingList = new List<Meeting>();

                    while (dataReader.Read())
                    {
                        Meeting meeting = MakeMeeting(dataReader);
                        MeetingList.Add(meeting);
                    }

                    return Ok(new { MeetingList });
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Select All Meetings

        [HttpPost]
        [Route("MeetingSelectAll")]
        public IActionResult MeetingSelectAll(int organizationID)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@OrganizationID", organizationID)
                };

                using (SqlDataReader dataReader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingSelectAll",
                    parameters))
                {
                    List<Meeting> MeetingList = new List<Meeting>();

                    while (dataReader.Read())
                    {
                        Meeting meeting = MakeMeeting(dataReader);
                        MeetingList.Add(meeting);
                    }

                    return Ok(new { MeetingList });
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        [Route("MeetingSelectAllByMeetingCode")]
        public IActionResult MeetingSelectAllByMeetingCode(string meetingCode)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@MeetingCode", meetingCode)
            };

            using (SqlDataReader dataReader = DataAccess.ExecuteReader(
                CommandType.StoredProcedure,
                "MeetingSelectAllByMeetingCode",
                parameters))
            {
                List<Meeting> MeetingList = new List<Meeting>();

                while (dataReader.Read())
                {
                    Meeting meeting = MakeMeeting(dataReader);
                    MeetingList.Add(meeting);
                }

                return Ok(new { MeetingList });
            }
        }

        // Select Meetings by Organization
        [HttpPost]
        [Route("MeetingSelectAllByOrganizationID")]
        public IActionResult MeetingSelectAllByOrganizationID(int organizationID)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@OrganizationID", organizationID)
                };

                using (SqlDataReader dataReader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingSelectAllByOrganizationID",
                    parameters))
                {
                    List<Meeting> MeetingList = new List<Meeting>();

                    while (dataReader.Read())
                    {
                        Meeting meeting = MakeMeeting(dataReader);
                        MeetingList.Add(meeting);
                    }

                    return Ok(new { MeetingList });
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Select Meetings by Query
        [HttpPost]
        [Route("MeetingSelectAllByQuery")]
        public IActionResult MeetingSelectAllByQuery(string Query, string OrderByColumns)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@Query", Query ?? string.Empty),
                    new SqlParameter("@OrderByColumns", OrderByColumns ?? string.Empty)
                };

                using (SqlDataReader dataReader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingSelectAllByQuery",
                    parameters))
                {
                    List<Meeting> MeetingList = new List<Meeting>();

                    while (dataReader.Read())
                    {
                        Meeting meeting = MakeMeeting(dataReader);
                        MeetingList.Add(meeting);
                    }

                    return Ok(new { MeetingList });
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // Map SQL DataReader to Meeting Model
        public Meeting MakeMeeting(SqlDataReader dataReader)
        {
            Meeting meeting = new Meeting();

            meeting.MeetingId = DataAccess.GetInt64(dataReader, "MeetingId", 0);
            meeting.MeetingCode = DataAccess.GetString(dataReader, "MeetingCode", string.Empty);
            meeting.Title = DataAccess.GetString(dataReader, "Title", string.Empty);
            meeting.Description = DataAccess.GetString(dataReader, "Description", string.Empty);
            meeting.MeetingType = DataAccess.GetString(dataReader, "MeetingType", string.Empty);
            meeting.Status = DataAccess.GetString(dataReader, "Status", string.Empty);
            meeting.ScheduledStartAt = DataAccess.GetDateTime(dataReader, "ScheduledStartAt", DateTime.MinValue);
            meeting.ScheduledEndAt = DataAccess.GetNullableDateTime(dataReader, "ScheduledEndAt");
            meeting.TimeZoneId = DataAccess.GetString(dataReader, "TimeZoneId", string.Empty);
            meeting.CreatedByExternalUserId = DataAccess.GetString(dataReader, "CreatedByExternalUserId", string.Empty);
            meeting.CreatedByName = DataAccess.GetString(dataReader, "CreatedByName", string.Empty);
            meeting.CreatedByEmail = DataAccess.GetString(dataReader, "CreatedByEmail", string.Empty);
            meeting.RequireModeration = DataAccess.GetBoolean(dataReader, "RequireModeration", false);
            meeting.AllowGuestAccess = DataAccess.GetBoolean(dataReader, "AllowGuestAccess", false);
            meeting.AllowQuestions = DataAccess.GetBoolean(dataReader, "AllowQuestions", false);
            meeting.AllowVoting = DataAccess.GetBoolean(dataReader, "AllowVoting", false);
            meeting.StartedAt = DataAccess.GetNullableDateTime(dataReader, "StartedAt");
            meeting.EndedAt = DataAccess.GetNullableDateTime(dataReader, "EndedAt");
            meeting.CancelledAt = DataAccess.GetNullableDateTime(dataReader, "CancelledAt");
            meeting.CreatedAt = DataAccess.GetDateTime(dataReader, "CreatedAt", DateTime.MinValue);
            meeting.UpdatedAt = DataAccess.GetDateTime(dataReader, "UpdatedAt", DateTime.MinValue);
            meeting.OrganizationID = DataAccess.GetInt32(dataReader, "OrganizationID", 0);

            return meeting;
        }
    }
}
