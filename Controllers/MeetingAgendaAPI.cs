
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
    public class MeetingAgendaAPI : Controller
    {
        // INSERT
        [HttpPost]
        [Route("MeetingAgendaInsert")]
        public IActionResult MeetingAgendaInsert(
            [FromBody] MeetingAgenda model)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    DataAccess.Parameter("@MeetingId", model.MeetingId),
                    DataAccess.Parameter("@AgendaTitle", model.AgendaTitle),
                    DataAccess.Parameter("@Description", model.Description),
                    DataAccess.Parameter("@DisplayOrder", model.DisplayOrder),
                    DataAccess.Parameter("@Status", model.Status),
                    DataAccess.Parameter("@PresenterAttendeeId", model.PresenterAttendeeId),
                    DataAccess.Parameter("@CreatedAt", model.CreatedAt),
                    DataAccess.Parameter("@UpdatedAt", model.UpdatedAt)
                };

                object? result = DataAccess.ExecuteScalar(
                    CommandType.StoredProcedure,
                    "MeetingAgendaInsert",
                    parameters);

                long agendaId = Convert.ToInt64(result);

                return Ok(new
                {
                    agendaId = agendaId,
                    meetingId = model.MeetingId
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(
                    500,
                    $"Internal server error: {ex.Message}");
            }
        }

        // UPDATE
        [HttpPost]
        [Route("MeetingAgendaUpdate")]
        public IActionResult MeetingAgendaUpdate(
            [FromBody] MeetingAgenda model)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    DataAccess.Parameter("@AgendaId", model.AgendaId),
                    DataAccess.Parameter("@MeetingId", model.MeetingId),
                    DataAccess.Parameter("@AgendaTitle", model.AgendaTitle),
                    DataAccess.Parameter("@Description", model.Description),
                    DataAccess.Parameter("@DisplayOrder", model.DisplayOrder),
                    DataAccess.Parameter("@Status", model.Status),
                    DataAccess.Parameter("@PresenterAttendeeId", model.PresenterAttendeeId),
                    DataAccess.Parameter("@UpdatedAt", model.UpdatedAt)
                };

                object? result = DataAccess.ExecuteScalar(
                    CommandType.StoredProcedure,
                    "MeetingAgendaUpdate",
                    parameters);

                int rowsAffected = Convert.ToInt32(result);

                return Ok(new
                {
                    agendaId = model.AgendaId,
                    meetingId = model.MeetingId,
                    rowsAffected = rowsAffected
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(
                    500,
                    $"Internal server error: {ex.Message}");
            }
        }

        // DELETE
        [HttpPost]
        [Route("MeetingAgendaDelete")]
        public IActionResult MeetingAgendaDelete(long agendaId)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    DataAccess.Parameter("@AgendaId", agendaId)
                };

                object? result = DataAccess.ExecuteScalar(
                    CommandType.StoredProcedure,
                    "MeetingAgendaDelete",
                    parameters);

                long deletedId = Convert.ToInt64(result);

                return Ok(new
                {
                    agendaId = deletedId,
                    isDeleted = deletedId > 0,
                    message = deletedId > 0
                        ? "Agenda deleted successfully."
                        : "Agenda not found."
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(
                    500,
                    $"Internal server error: {ex.Message}");
            }
        }

        // SELECT BY ID
        [HttpPost]
        [Route("MeetingAgendaSelect")]
        public IActionResult MeetingAgendaSelect(long agendaId)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    DataAccess.Parameter("@AgendaId", agendaId)
                };

                List<MeetingAgenda> meetingAgendaList =
                    new List<MeetingAgenda>();

                using (SqlDataReader reader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingAgendaSelect",
                    parameters))
                {
                    while (reader.Read())
                    {
                        meetingAgendaList.Add(
                            MakeMeetingAgenda(reader));
                    }
                }

                return Ok(new
                {
                    meetingAgendaList = meetingAgendaList
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(
                    500,
                    $"Internal server error: {ex.Message}");
            }
        }

        // SELECT ALL BY ORGANIZATION
        [HttpPost]
        [Route("MeetingAgendaSelectAll")]
        public IActionResult MeetingAgendaSelectAll(int organizationID)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    DataAccess.Parameter("@OrganizationID", organizationID)
                };

                List<MeetingAgenda> meetingAgendaList =
                    new List<MeetingAgenda>();

                using (SqlDataReader reader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingAgendaSelectAll",
                    parameters))
                {
                    while (reader.Read())
                    {
                        meetingAgendaList.Add(
                            MakeMeetingAgenda(reader));
                    }
                }

                return Ok(new
                {
                    meetingAgendaList = meetingAgendaList
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(
                    500,
                    $"Internal server error: {ex.Message}");
            }
        }

        // SELECT ALL BY MEETING ID
        [HttpPost]
        [Route("MeetingAgendaSelectAllByMeetingID")]
        public IActionResult MeetingAgendaSelectAllByMeetingID(
            long meetingId)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    DataAccess.Parameter("@MeetingId", meetingId)
                };

                List<MeetingAgenda> meetingAgendaList =
                    new List<MeetingAgenda>();

                using (SqlDataReader reader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingAgendaSelectAllByMeetingID",
                    parameters))
                {
                    while (reader.Read())
                    {
                        meetingAgendaList.Add(
                            MakeMeetingAgenda(reader));
                    }
                }

                return Ok(new
                {
                    meetingAgendaList = meetingAgendaList
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(
                    500,
                    $"Internal server error: {ex.Message}");
            }
        }

        // MODEL MAPPING
        private MeetingAgenda MakeMeetingAgenda(
            SqlDataReader reader)
        {
            MeetingAgenda model = new MeetingAgenda();

            model.AgendaId = DataAccess.GetInt64(
                reader, "AgendaId");

            model.MeetingId = DataAccess.GetInt64(
                reader, "MeetingId");

            model.AgendaTitle = DataAccess.GetString(
                reader, "AgendaTitle");

            model.Description = DataAccess.IsDBNull(
                reader, "Description")
                ? null
                : DataAccess.GetString(reader, "Description");

            model.DisplayOrder = DataAccess.GetInt32(
                reader, "DisplayOrder");

            model.Status = DataAccess.GetString(
                reader, "Status");

            model.PresenterAttendeeId = DataAccess.GetNullableInt64(
                reader, "PresenterAttendeeId");

            model.CreatedAt = DataAccess.GetDateTime(
                reader, "CreatedAt", DateTime.MinValue);

            model.UpdatedAt = DataAccess.GetDateTime(
                reader, "UpdatedAt", DateTime.MinValue);

            return model;
        }
    }
}
