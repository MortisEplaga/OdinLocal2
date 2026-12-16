using Odin.Global_Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Odin.Personnel.Tasks
{
    /// <summary>
    /// Статусы задачи (dbo.tsk_status)
    /// </summary>
    public static class TaskState
    {
        public const int All = 0;
        public const int New = 1;
        public const int InProgress = 2;
        public const int OnApproval = 3;
        public const int Done = 4;
        public const int Cancelled = 5;
        public const int Overdue = 6;
    }

    /// <summary>
    /// Статусы этапа задачи (dbo.tsk_stagestatus)
    /// </summary>
    public static class StageState
    {
        public const int New = 1;
        public const int InProgress = 2;
        public const int OnApproval = 3;
        public const int Approved = 4;
        public const int Returned = 5;
    }

    /// <summary>
    /// Доступ к данным модуля "Задачи" (объекты tsk_* / sp_Task*)
    /// </summary>
    public class Tasks_BLL
    {
        public string sConnStr = Properties.Settings.Default.OdinDBConnectionString;

        #region Users

        /// <summary>
        /// Id текущего пользователя по логину Windows.
        /// </summary>
        public static int GetCurrentUserId()
        {
            int id = 0;

            try
            {
                var p = new SqlParameter("@userlogin", SqlDbType.NVarChar, 100);
                p.Value = Environment.UserName;
                object res = Helper.GetOneRecord("select top 1 id from bas_users where userlogin = @userlogin", p);
                if (res != null && res != DBNull.Value)
                    id = Convert.ToInt32(res);
            }
            catch
            {
                id = 0;
            }

            if (id == 0)
            {
                try
                {
                    object res = Helper.GetOneRecord("select top 1 id from bas_users where userlogin = current_user");
                    if (res != null && res != DBNull.Value)
                        id = Convert.ToInt32(res);
                }
                catch
                {
                    id = 0;
                }
            }

            return id;
        }

        /// <summary>
        /// Список сотрудников для выбора исполнителей / контролёра.
        /// </summary>
        public static DataTable GetUsers()
        {
            string query = "select u.id, " +
                           "       isnull(nullif(u.shortname, ''), isnull(u.name, '') + ' ' + isnull(u.surname, '')) as username, " +
                           "       isnull(u.name, '') + ' ' + isnull(u.surname, '') as fullname, " +
                           "       isnull(u.userlogin, '') as userlogin " +
                           "from bas_users u " +
                           "order by u.surname, u.name";
            return Helper.QueryDT(query);
        }

        #endregion

        #region Lookups

        public static DataTable GetPriorities()
        {
            return Helper.QueryDT("select id, name, colour from tsk_priority order by sortorder");
        }

        public static DataTable GetStatuses()
        {
            return Helper.QueryDT("select id, code, name from tsk_status order by sortorder");
        }

        #endregion

        #region Lists

        /// <summary>
        /// Список задач. scope: my | byme | toapprove | all | overdue
        /// </summary>
        public static DataTable GetTasks(int userid, string scope, int state, string search, DateTime? datefrom, DateTime? datetill)
        {
            var list = new List<SqlParameter>
            {
                Param("@userid", SqlDbType.Int, userid),
                Param("@scope", SqlDbType.VarChar, scope),
                Param("@state", SqlDbType.Int, state),
                Param("@search", SqlDbType.NVarChar, string.IsNullOrEmpty(search) ? null : search),
                Param("@datefrom", SqlDbType.DateTime, datefrom),
                Param("@datetill", SqlDbType.DateTime, datetill)
            };

            return Helper.QuerySP("sp_TasksList", list.ToArray());
        }

        public static DataTable GetTask(int taskid)
        {
            return Helper.QuerySP("sp_TasksGet", Param("@taskid", SqlDbType.Int, taskid));
        }

        public static DataTable GetCounters(int userid)
        {
            return Helper.QuerySP("sp_TaskCounters", Param("@userid", SqlDbType.Int, userid));
        }

        public static DataTable GetStages(int taskid)
        {
            return Helper.QuerySP("sp_TaskStagesList", Param("@taskid", SqlDbType.Int, taskid));
        }

        public static DataTable GetAssignees(int taskid)
        {
            return Helper.QuerySP("sp_TaskAssigneesList", Param("@taskid", SqlDbType.Int, taskid));
        }

        public static DataTable GetFeed(int taskid)
        {
            return Helper.QuerySP("sp_TaskFeedList", Param("@taskid", SqlDbType.Int, taskid));
        }

        #endregion

        #region Task commands

        /// <summary>
        /// Создаёт (id = 0) или изменяет задачу. Возвращает id задачи.
        /// </summary>
        public int SaveTask(int id, string subject, string description, int priorityid,
                            int controllerid, DateTime? duedate, int userid)
        {
            var p = new List<SqlParameter>
            {
                new SqlParameter("@id", SqlDbType.Int) { Value = id, Direction = ParameterDirection.InputOutput },
                Param("@subject", SqlDbType.NVarChar, subject),
                Param("@description", SqlDbType.NVarChar, description),
                Param("@priorityid", SqlDbType.Int, priorityid),
                Param("@controllerid", SqlDbType.Int, controllerid),
                Param("@duedate", SqlDbType.DateTime, duedate),
                Param("@userid", SqlDbType.Int, userid)
            };

            Helper.ExecuteSP("sp_TasksSave", p.ToArray());

            int newid = id;
            try
            {
                if (p[0].Value != null && p[0].Value != DBNull.Value)
                    newid = Convert.ToInt32(p[0].Value);
            }
            catch
            {
                newid = id;
            }

            return newid;
        }

        public void DeleteTask(int id, int userid)
        {
            Helper.ExecuteSP("sp_TasksDelete",
                Param("@id", SqlDbType.Int, id),
                Param("@userid", SqlDbType.Int, userid));
        }

        public void TakeTask(int id, int userid)
        {
            Helper.ExecuteSP("sp_TasksTake",
                Param("@id", SqlDbType.Int, id),
                Param("@userid", SqlDbType.Int, userid));
        }

        public void CancelTask(int id, int userid, string comment)
        {
            Helper.ExecuteSP("sp_TasksCancel",
                Param("@id", SqlDbType.Int, id),
                Param("@userid", SqlDbType.Int, userid),
                Param("@comment", SqlDbType.NVarChar, comment));
        }

        #endregion

        #region Assignees

        public void AddAssignee(int taskid, int userid, int by)
        {
            Helper.ExecuteSP("sp_TaskAssigneeAdd",
                Param("@taskid", SqlDbType.Int, taskid),
                Param("@userid", SqlDbType.Int, userid),
                Param("@by", SqlDbType.Int, by));
        }

        public void RemoveAssignee(int taskid, int userid, int by)
        {
            Helper.ExecuteSP("sp_TaskAssigneeRemove",
                Param("@taskid", SqlDbType.Int, taskid),
                Param("@userid", SqlDbType.Int, userid),
                Param("@by", SqlDbType.Int, by));
        }

        /// <summary>
        /// Приводит список исполнителей задачи к переданному набору id.
        /// </summary>
        public void SyncAssignees(int taskid, IEnumerable<int> userids, int by)
        {
            var wanted = new List<int>(userids);
            var current = new List<int>();

            DataTable dt = GetAssignees(taskid);
            foreach (DataRow dr in dt.Rows)
                current.Add(Convert.ToInt32(dr["userid"]));

            foreach (int uid in wanted)
            {
                if (!current.Contains(uid))
                    AddAssignee(taskid, uid, by);
            }

            foreach (int uid in current)
            {
                if (!wanted.Contains(uid))
                    RemoveAssignee(taskid, uid, by);
            }
        }

        #endregion

        #region Stages

        /// <summary>
        /// Создаёт (id = 0) или изменяет этап. Возвращает id этапа.
        /// </summary>
        public int SaveStage(int id, int taskid, string name, string description,
                             int assigneeid, DateTime? duedate, int userid)
        {
            var p = new List<SqlParameter>
            {
                new SqlParameter("@id", SqlDbType.Int) { Value = id, Direction = ParameterDirection.InputOutput },
                Param("@taskid", SqlDbType.Int, taskid),
                Param("@name", SqlDbType.NVarChar, name),
                Param("@description", SqlDbType.NVarChar, description),
                Param("@assigneeid", SqlDbType.Int, assigneeid),
                Param("@duedate", SqlDbType.DateTime, duedate),
                Param("@userid", SqlDbType.Int, userid)
            };

            Helper.ExecuteSP("sp_TaskStageSave", p.ToArray());

            int newid = id;
            try
            {
                if (p[0].Value != null && p[0].Value != DBNull.Value)
                    newid = Convert.ToInt32(p[0].Value);
            }
            catch
            {
                newid = id;
            }

            return newid;
        }

        public void DeleteStage(int id, int userid)
        {
            Helper.ExecuteSP("sp_TaskStageDelete",
                Param("@id", SqlDbType.Int, id),
                Param("@userid", SqlDbType.Int, userid));
        }

        public void StartStage(int id, int userid)
        {
            Helper.ExecuteSP("sp_TaskStageStart",
                Param("@id", SqlDbType.Int, id),
                Param("@userid", SqlDbType.Int, userid));
        }

        public void SubmitStage(int id, int userid, string comment)
        {
            Helper.ExecuteSP("sp_TaskStageSubmit",
                Param("@id", SqlDbType.Int, id),
                Param("@userid", SqlDbType.Int, userid),
                Param("@comment", SqlDbType.NVarChar, comment));
        }

        public void ApproveStage(int id, int userid, string comment)
        {
            Helper.ExecuteSP("sp_TaskStageApprove",
                Param("@id", SqlDbType.Int, id),
                Param("@userid", SqlDbType.Int, userid),
                Param("@comment", SqlDbType.NVarChar, comment));
        }

        public void ReturnStage(int id, int userid, string comment)
        {
            Helper.ExecuteSP("sp_TaskStageReturn",
                Param("@id", SqlDbType.Int, id),
                Param("@userid", SqlDbType.Int, userid),
                Param("@comment", SqlDbType.NVarChar, comment));
        }

        #endregion

        #region Comments

        public void AddComment(int taskid, int stageid, int userid, string comment)
        {
            Helper.ExecuteSP("sp_TaskAddComment",
                Param("@taskid", SqlDbType.Int, taskid),
                Param("@stageid", SqlDbType.Int, stageid),
                Param("@userid", SqlDbType.Int, userid),
                Param("@comment", SqlDbType.NVarChar, comment));
        }

        #endregion

        #region Param helpers

        private static SqlParameter Param(string name, SqlDbType type, object value)
        {
            var p = new SqlParameter(name, type);
            p.Value = value ?? DBNull.Value;
            return p;
        }

        #endregion

        #region Dialogs

        /// <summary>
        /// Единый показ ошибок модуля (текст RAISERROR из процедур приходит в ex.Message).
        /// </summary>
        public static void ShowError(IWin32Window owner, Exception ex)
        {
            MessageBox.Show(owner, ex.Message, "Tasks", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        #endregion
    }
}
