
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
    public class MeetingQuestionAPI : Controller
    {
        // INSERT

        [HttpPost]
        [Route("MeetingQuestionInsert")]
        public IActionResult MeetingQuestionInsert(
            [FromBody] MeetingQuestion model)
        {
            try
            {
                if (model == null)
                    return BadRequest("Invalid request.");

                if (string.IsNullOrWhiteSpace(model.QuestionText))
                    return BadRequest("Question text is required.");

                SqlParameter[] parameters =
                {
            DataAccess.Parameter("@MeetingId", model.MeetingId),
            DataAccess.Parameter("@UserId", model.UserId),
            DataAccess.Parameter("@AgendaId", model.AgendaId),
            DataAccess.Parameter("@QuestionText", model.QuestionText),
            DataAccess.Parameter("@Category", model.Category),
            DataAccess.Parameter("@Priority", model.Priority),
            DataAccess.Parameter("@Status", model.Status),
            DataAccess.Parameter("@IsAnonymous", model.IsAnonymous),
            DataAccess.Parameter("@QueuePosition", model.QueuePosition),

            // Generate submission time on the server
            new SqlParameter("@SubmittedAt", SqlDbType.DateTime2)
            {
                Scale = 3,
                Value = DateTime.UtcNow
            },

            DataAccess.Parameter("@WithdrawalTokenHash", model.WithdrawalTokenHash)
        };

                object? result = DataAccess.ExecuteScalar(
                    CommandType.StoredProcedure,
                    "MeetingQuestionInsert",
                    parameters);

                long questionId = Convert.ToInt64(result);

                return Ok(new
                {
                    questionId = questionId,
                    meetingId = model.MeetingId,
                    submittedAt = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);

                return StatusCode(500,
                    $"Internal server error: {ex.Message}");
            }
        }


        // UPDATE
        [HttpPost]
        [Route("MeetingQuestionUpdate")]
        public IActionResult MeetingQuestionUpdate(
            [FromBody] MeetingQuestion model)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    DataAccess.Parameter("@QuestionId", model.QuestionId),
                    DataAccess.Parameter("@MeetingId", model.MeetingId),
                    DataAccess.Parameter("@UserId", model.UserId),
                    DataAccess.Parameter("@AgendaId", model.AgendaId),
                    DataAccess.Parameter("@QuestionText", model.QuestionText),
                    DataAccess.Parameter("@Category", model.Category),
                    DataAccess.Parameter("@Priority", model.Priority),
                    DataAccess.Parameter("@Status", model.Status),
                    DataAccess.Parameter("@IsAnonymous", model.IsAnonymous),
                    DataAccess.Parameter("@QueuePosition", model.QueuePosition),
                    DataAccess.Parameter("@SpeakingStartedAt", model.SpeakingStartedAt),
                    DataAccess.Parameter("@AnsweredAt", model.AnsweredAt),
                    DataAccess.Parameter("@WithdrawnAt", model.WithdrawnAt),
                    DataAccess.Parameter("@OrganizerNote", model.OrganizerNote)
                };

                object? result = DataAccess.ExecuteScalar(
                    CommandType.StoredProcedure,
                    "MeetingQuestionUpdate",
                    parameters);

                int rowsAffected = Convert.ToInt32(result);

                return Ok(new
                {
                    questionId = model.QuestionId,
                    meetingId = model.MeetingId,
                    rowsAffected = rowsAffected
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500,
                    $"Internal server error: {ex.Message}");
            }
        }

        // DELETE
        [HttpPost]
        [Route("MeetingQuestionDelete")]
        public IActionResult MeetingQuestionDelete(long questionId)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    DataAccess.Parameter("@QuestionId", questionId)
                };

                object? result = DataAccess.ExecuteScalar(
                    CommandType.StoredProcedure,
                    "MeetingQuestionDelete",
                    parameters);

                long deletedId = Convert.ToInt64(result);

                return Ok(new
                {
                    questionId = deletedId,
                    isDeleted = deletedId > 0,
                    message = deletedId > 0
                        ? "Question deleted successfully."
                        : "Question not found."
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500,
                    $"Internal server error: {ex.Message}");
            }
        }

        // SELECT BY ID
        [HttpPost]
        [Route("MeetingQuestionSelect")]
        public IActionResult MeetingQuestionSelect(long questionId)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    DataAccess.Parameter("@QuestionId", questionId)
                };

                List<MeetingQuestion> meetingQuestionList =
                    new List<MeetingQuestion>();

                using (SqlDataReader reader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingQuestionSelect",
                    parameters))
                {
                    while (reader.Read())
                    {
                        meetingQuestionList.Add(
                            MakeMeetingQuestion(reader));
                    }
                }

                return Ok(new
                {
                    meetingQuestionList = meetingQuestionList
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500,
                    $"Internal server error: {ex.Message}");
            }
        }

        // SELECT ALL BY ORGANIZATION
        [HttpPost]
        [Route("MeetingQuestionSelectAll")]
        public IActionResult MeetingQuestionSelectAll(int organizationID)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    DataAccess.Parameter("@OrganizationID", organizationID)
                };

                List<MeetingQuestion> meetingQuestionList =
                    new List<MeetingQuestion>();

                using (SqlDataReader reader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingQuestionSelectAll",
                    parameters))
                {
                    while (reader.Read())
                    {
                        meetingQuestionList.Add(
                            MakeMeetingQuestion(reader));
                    }
                }

                return Ok(new
                {
                    meetingQuestionList = meetingQuestionList
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500,
                    $"Internal server error: {ex.Message}");
            }
        }

        // SELECT ALL BY MEETING ID
        [HttpPost]
        [Route("MeetingQuestionSelectAllByMeetingID")]
        public IActionResult MeetingQuestionSelectAllByMeetingID(
            long meetingId)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    DataAccess.Parameter("@MeetingId", meetingId)
                };

                List<MeetingQuestion> meetingQuestionList =
                    new List<MeetingQuestion>();

                using (SqlDataReader reader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingQuestionSelectAllByMeetingID",
                    parameters))
                {
                    while (reader.Read())
                    {
                        meetingQuestionList.Add(
                            MakeMeetingQuestion(reader));
                    }
                }

                return Ok(new
                {
                    meetingQuestionList = meetingQuestionList
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500,
                    $"Internal server error: {ex.Message}");
            }
        }

        // SELECT ALL BY QUERY
        [HttpPost]
        [Route("MeetingQuestionSelectAllByQuery")]
        public IActionResult MeetingQuestionSelectAllByQuery(
            int organizationID,
            string? Query,
            string? OrderByColumns)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    DataAccess.Parameter("@OrganizationID", organizationID),
                    DataAccess.Parameter("@Query", Query),
                    DataAccess.Parameter("@OrderByColumns", OrderByColumns)
                };

                List<MeetingQuestion> meetingQuestionList =
                    new List<MeetingQuestion>();

                using (SqlDataReader reader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingQuestionSelectAllByQuery",
                    parameters))
                {
                    while (reader.Read())
                    {
                        meetingQuestionList.Add(
                            MakeMeetingQuestion(reader));
                    }
                }

                return Ok(new
                {
                    meetingQuestionList = meetingQuestionList
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                return StatusCode(500,
                    $"Internal server error: {ex.Message}");
            }
        }

        // MODEL MAPPING
        private MeetingQuestion MakeMeetingQuestion(
            SqlDataReader reader)
        {
            MeetingQuestion model = new MeetingQuestion();

            model.QuestionId = DataAccess.GetInt64(reader, "QuestionId");
            model.MeetingId = DataAccess.GetInt64(reader, "MeetingId");
            model.UserId = DataAccess.GetInt64(reader, "UserId");
            model.AgendaId = DataAccess.GetNullableInt64(reader, "AgendaId");

            model.QuestionText = DataAccess.GetString(reader, "QuestionText");
            model.Category = DataAccess.IsDBNull(reader, "Category")
                ? null
                : DataAccess.GetString(reader, "Category");

            model.Priority = DataAccess.GetString(reader, "Priority");
            model.Status = DataAccess.GetString(reader, "Status");
            model.IsAnonymous = DataAccess.GetBoolean(reader, "IsAnonymous");
            model.QueuePosition = DataAccess.GetNullableInt32(reader, "QueuePosition");

            model.SubmittedAt = DataAccess.GetDateTime(
                reader, "SubmittedAt", DateTime.MinValue);

            model.SpeakingStartedAt = DataAccess.GetNullableDateTime(
                reader, "SpeakingStartedAt");

            model.AnsweredAt = DataAccess.GetNullableDateTime(
                reader, "AnsweredAt");

            model.WithdrawnAt = DataAccess.GetNullableDateTime(
                reader, "WithdrawnAt");

            model.OrganizerNote = DataAccess.IsDBNull(reader, "OrganizerNote")
                ? null
                : DataAccess.GetString(reader, "OrganizerNote");

            model.UpdatedAt = DataAccess.GetDateTime(
                reader, "UpdatedAt", DateTime.MinValue);

            model.SpeakingDurationSeconds = DataAccess.GetNullableInt64(
                reader, "SpeakingDurationSeconds");

            // WithdrawalTokenHash is deliberately not returned.

            return model;
        }
    }
}
