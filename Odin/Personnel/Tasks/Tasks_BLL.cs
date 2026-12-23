using Odin.Global_Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Odin.Personnel.Tasks
{
    public static class TaskState
    {
        public const int New = 1;
        public const int InProgress = 2;
        public const int OnApproval = 3;
        public const int Done = 4;
        public const int Cancelled = 5;
        public const int Overdue = 6;
    }

    public static class StageState
    {
        public const int New = 1;
        public const int InProgress = 2;
        public const int OnApproval = 3;
        public const int Approved = 4;
        public const int Returned = 5;
    }

    public class Tasks_BLL
    {
        public static int GetCurrentUserId()
        {
            object res = Helper.GetOneRecord("select top 1 id from bas_users where userlogin = current_user");
            return res == null || res == DBNull.Value ? 0 : Convert.ToInt32(res);
        }

        public static DataTable GetUsers()
        {
            return Helper.QueryDT("select u.id, " +
                                  "       isnull(nullif(u.shortname, ''), isnull(u.name, '') + ' ' + isnull(u.surname, '')) as username, " +
                                  "       isnull(u.userlogin, '') as userlogin, " +
                                  "       isnull(u.deptid, 0) as deptid, " +
                                  "       isnull(d.department, '') as department " +
                                  "from bas_users u " +
                                  "left join bas_departments d on d.id = u.deptid " +
                                  "order by u.surname, u.name");
        }

        public static DataTable GetDepartments()
        {
            return Helper.QueryDT("select id, department from bas_departments order by department");
        }

        public static DataTable GetPriorities()
        {
            return Helper.QueryDT("select id, name from TSK_PRIORITY order by sortorder");
        }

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

            return Helper.QuerySP("sp_TasksSelect", list.ToArray());
        }

        public static DataTable GetTask(int taskid, int userid)
        {
            return Helper.QuerySP("sp_TaskSelect",
                Param("@taskid", SqlDbType.Int, taskid),
                Param("@userid", SqlDbType.Int, userid));
        }

        public static DataTable GetCounters(int userid)
        {
            return Helper.QuerySP("sp_TaskCountersSelect", Param("@userid", SqlDbType.Int, userid));
        }

        public static DataTable GetStages(int taskid)
        {
            return Helper.QuerySP("sp_TaskStagesSelect", Param("@taskid", SqlDbType.Int, taskid));
        }

        public static DataTable GetAssignees(int taskid)
        {
            return Helper.QuerySP("sp_TaskAssigneesSelect", Param("@taskid", SqlDbType.Int, taskid));
        }

        public static DataTable GetComments(int taskid)
        {
            return Helper.QuerySP("sp_TaskCommentsSelect", Param("@taskid", SqlDbType.Int, taskid));
        }

        public int AddTask(string subject, string description, int priorityid, int controllerid,
                           DateTime? duedate, int authorid)
        {
            var p = new List<SqlParameter>
            {
                Param("@subject", SqlDbType.NVarChar, subject),
                Param("@description", SqlDbType.NVarChar, description),
                Param("@priorityid", SqlDbType.Int, priorityid),
                Param("@controllerid", SqlDbType.Int, controllerid),
                Param("@duedate", SqlDbType.DateTime, duedate),
                Param("@authorid", SqlDbType.Int, authorid),
                new SqlParameter("@id", SqlDbType.Int) { Direction = ParameterDirection.Output }
            };

            Helper.ExecuteSP("sp_TaskAdd", p.ToArray());

            return Convert.ToInt32(p[6].Value);
        }

        public void EditTask(int id, string subject, string description, int priorityid,
                             int controllerid, DateTime? duedate, int userid)
        {
            Helper.ExecuteSP("sp_TaskEdit",
                Param("@id", SqlDbType.Int, id),
                Param("@userid", SqlDbType.Int, userid),
                Param("@subject", SqlDbType.NVarChar, subject),
                Param("@description", SqlDbType.NVarChar, description),
                Param("@priorityid", SqlDbType.Int, priorityid),
                Param("@controllerid", SqlDbType.Int, controllerid),
                Param("@duedate", SqlDbType.DateTime, duedate),
                Param("@cancel", SqlDbType.Bit, 0));
        }

        public void CancelTask(int id, int userid)
        {
            Helper.ExecuteSP("sp_TaskEdit",
                Param("@id", SqlDbType.Int, id),
                Param("@userid", SqlDbType.Int, userid),
                Param("@cancel", SqlDbType.Bit, 1));
        }

        public void DeleteTask(int id, int userid)
        {
            Helper.ExecuteSP("sp_TaskDelete",
                Param("@id", SqlDbType.Int, id),
                Param("@userid", SqlDbType.Int, userid));
        }

        public void AddAssignee(int taskid, int userid, int by)
        {
            Helper.ExecuteSP("sp_TaskAssigneeAdd",
                Param("@taskid", SqlDbType.Int, taskid),
                Param("@userid", SqlDbType.Int, userid),
                Param("@by", SqlDbType.Int, by));
        }

        public void DeleteAssignee(int taskid, int userid, int by)
        {
            Helper.ExecuteSP("sp_TaskAssigneeDelete",
                Param("@taskid", SqlDbType.Int, taskid),
                Param("@userid", SqlDbType.Int, userid),
                Param("@by", SqlDbType.Int, by));
        }

        public void SyncAssignees(int taskid, IEnumerable<int> userids, int by)
        {
            var wanted = new List<int>(userids);
            var current = new List<int>();

            foreach (DataRow dr in GetAssignees(taskid).Rows)
                current.Add(Convert.ToInt32(dr["userid"]));

            foreach (int userid in wanted)
            {
                if (!current.Contains(userid))
                    AddAssignee(taskid, userid, by);
            }

            foreach (int userid in current)
            {
                if (!wanted.Contains(userid))
                    DeleteAssignee(taskid, userid, by);
            }
        }

        public int AddStage(int taskid, string name, int assigneeid, DateTime? duedate, int userid)
        {
            var p = new List<SqlParameter>
            {
                Param("@taskid", SqlDbType.Int, taskid),
                Param("@name", SqlDbType.NVarChar, name),
                Param("@assigneeid", SqlDbType.Int, assigneeid),
                Param("@duedate", SqlDbType.DateTime, duedate),
                Param("@userid", SqlDbType.Int, userid),
                new SqlParameter("@id", SqlDbType.Int) { Direction = ParameterDirection.Output }
            };

            Helper.ExecuteSP("sp_TaskStageAdd", p.ToArray());

            return Convert.ToInt32(p[5].Value);
        }

        public void SetStageStatus(int id, int statusid, string comment, int userid)
        {
            Helper.ExecuteSP("sp_TaskStageEdit",
                Param("@id", SqlDbType.Int, id),
                Param("@userid", SqlDbType.Int, userid),
                Param("@status", SqlDbType.TinyInt, statusid),
                Param("@comment", SqlDbType.NVarChar, comment));
        }

        public void DeleteStage(int id, int userid)
        {
            Helper.ExecuteSP("sp_TaskStageDelete",
                Param("@id", SqlDbType.Int, id),
                Param("@userid", SqlDbType.Int, userid));
        }

        public void AddComment(int taskid, int stageid, int userid, string comment)
        {
            Helper.ExecuteSP("sp_TaskCommentAdd",
                Param("@taskid", SqlDbType.Int, taskid),
                Param("@stageid", SqlDbType.Int, stageid),
                Param("@userid", SqlDbType.Int, userid),
                Param("@comment", SqlDbType.NVarChar, comment));
        }

        public void EditComment(int id, int userid, string comment)
        {
            Helper.ExecuteSP("sp_TaskCommentEdit",
                Param("@id", SqlDbType.Int, id),
                Param("@userid", SqlDbType.Int, userid),
                Param("@comment", SqlDbType.NVarChar, comment));
        }

        private static SqlParameter Param(string name, SqlDbType type, object value)
        {
            var p = new SqlParameter(name, type);
            p.Value = value ?? DBNull.Value;
            return p;
        }

        public static void ShowError(IWin32Window owner, Exception ex)
        {
            MessageBox.Show(owner, ex.Message, "Tasks", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
