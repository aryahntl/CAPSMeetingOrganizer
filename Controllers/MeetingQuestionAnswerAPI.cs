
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
    public class MeetingQuestionAnswerAPI : Controller
    {
        // INSERT
        [HttpPost]
        [Route("MeetingQuestionAnswerInsert")]
        public IActionResult MeetingQuestionAnswerInsert(
            [FromBody] MeetingQuestionAnswer model)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    DataAccess.Parameter("@QuestionId", model.QuestionId),
                    DataAccess.Parameter("@MeetingId", model.MeetingId),
                    DataAccess.Parameter("@AnsweredByAttendeeId", model.AnsweredByAttendeeId),
                    DataAccess.Parameter("@AnswerText", model.AnswerText),
                    DataAccess.Parameter("@IsOfficialAnswer", model.IsOfficialAnswer)
                };

                object? result = DataAccess.ExecuteScalar(
                    CommandType.StoredProcedure,
                    "MeetingQuestionAnswerInsert",
                    parameters);

                long answerId = Convert.ToInt64(result);

                return Ok(new
                {
                    answerId = answerId,
                    questionId = model.QuestionId,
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
        [Route("MeetingQuestionAnswerUpdate")]
        public IActionResult MeetingQuestionAnswerUpdate(
            [FromBody] MeetingQuestionAnswer model)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    DataAccess.Parameter("@AnswerId", model.AnswerId),
                    DataAccess.Parameter("@QuestionId", model.QuestionId),
                    DataAccess.Parameter("@MeetingId", model.MeetingId),
                    DataAccess.Parameter("@AnsweredByAttendeeId", model.AnsweredByAttendeeId),
                    DataAccess.Parameter("@AnswerText", model.AnswerText),
                    DataAccess.Parameter("@IsOfficialAnswer", model.IsOfficialAnswer)
                };

                object? result = DataAccess.ExecuteScalar(
                    CommandType.StoredProcedure,
                    "MeetingQuestionAnswerUpdate",
                    parameters);

                int rowsAffected = Convert.ToInt32(result);

                return Ok(new
                {
                    answerId = model.AnswerId,
                    questionId = model.QuestionId,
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
        [Route("MeetingQuestionAnswerDelete")]
        public IActionResult MeetingQuestionAnswerDelete(long answerId)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    DataAccess.Parameter("@AnswerId", answerId)
                };

                object? result = DataAccess.ExecuteScalar(
                    CommandType.StoredProcedure,
                    "MeetingQuestionAnswerDelete",
                    parameters);

                long deletedId = Convert.ToInt64(result);

                return Ok(new
                {
                    answerId = deletedId,
                    isDeleted = deletedId > 0,
                    message = deletedId > 0
                        ? "Question answer deleted successfully."
                        : "Question answer not found."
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
        [Route("MeetingQuestionAnswerSelect")]
        public IActionResult MeetingQuestionAnswerSelect(long answerId)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    DataAccess.Parameter("@AnswerId", answerId)
                };

                List<MeetingQuestionAnswer> meetingQuestionAnswerList =
                    new List<MeetingQuestionAnswer>();

                using (SqlDataReader reader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingQuestionAnswerSelect",
                    parameters))
                {
                    while (reader.Read())
                    {
                        meetingQuestionAnswerList.Add(
                            MakeMeetingQuestionAnswer(reader));
                    }
                }

                return Ok(new
                {
                    meetingQuestionAnswerList = meetingQuestionAnswerList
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
        [Route("MeetingQuestionAnswerSelectAll")]
        public IActionResult MeetingQuestionAnswerSelectAll(
            int organizationID)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    DataAccess.Parameter("@OrganizationID", organizationID)
                };

                List<MeetingQuestionAnswer> meetingQuestionAnswerList =
                    new List<MeetingQuestionAnswer>();

                using (SqlDataReader reader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingQuestionAnswerSelectAll",
                    parameters))
                {
                    while (reader.Read())
                    {
                        meetingQuestionAnswerList.Add(
                            MakeMeetingQuestionAnswer(reader));
                    }
                }

                return Ok(new
                {
                    meetingQuestionAnswerList = meetingQuestionAnswerList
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
        [Route("MeetingQuestionAnswerSelectAllByMeetingID")]
        public IActionResult MeetingQuestionAnswerSelectAllByMeetingID(
            long meetingId)
        {
            try
            {
                SqlParameter[] parameters =
                {
                    DataAccess.Parameter("@MeetingId", meetingId)
                };

                List<MeetingQuestionAnswer> meetingQuestionAnswerList =
                    new List<MeetingQuestionAnswer>();

                using (SqlDataReader reader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingQuestionAnswerSelectAllByMeetingID",
                    parameters))
                {
                    while (reader.Read())
                    {
                        meetingQuestionAnswerList.Add(
                            MakeMeetingQuestionAnswer(reader));
                    }
                }

                return Ok(new
                {
                    meetingQuestionAnswerList = meetingQuestionAnswerList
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

        // SELECT ALL BY QUERY
        [HttpPost]
        [Route("MeetingQuestionAnswerSelectAllByQuery")]
        public IActionResult MeetingQuestionAnswerSelectAllByQuery(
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

                List<MeetingQuestionAnswer> meetingQuestionAnswerList =
                    new List<MeetingQuestionAnswer>();

                using (SqlDataReader reader = DataAccess.ExecuteReader(
                    CommandType.StoredProcedure,
                    "MeetingQuestionAnswerSelectAllByQuery",
                    parameters))
                {
                    while (reader.Read())
                    {
                        meetingQuestionAnswerList.Add(
                            MakeMeetingQuestionAnswer(reader));
                    }
                }

                return Ok(new
                {
                    meetingQuestionAnswerList = meetingQuestionAnswerList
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
        private MeetingQuestionAnswer MakeMeetingQuestionAnswer(
            SqlDataReader reader)
        {
            MeetingQuestionAnswer model =
                new MeetingQuestionAnswer();

            model.AnswerId = DataAccess.GetInt64(
                reader, "AnswerId");

            model.QuestionId = DataAccess.GetInt64(
                reader, "QuestionId");

            model.MeetingId = DataAccess.GetInt64(
                reader, "MeetingId");

            model.AnsweredByAttendeeId =
                DataAccess.GetNullableInt64(
                    reader, "AnsweredByAttendeeId");

            model.AnswerText = DataAccess.GetString(
                reader, "AnswerText");

            model.IsOfficialAnswer = DataAccess.GetBoolean(
                reader, "IsOfficialAnswer");

            model.CreatedAt = DataAccess.GetDateTime(
                reader, "CreatedAt", DateTime.MinValue);

            model.UpdatedAt = DataAccess.GetDateTime(
                reader, "UpdatedAt", DateTime.MinValue);

            return model;
        }
    }
}
