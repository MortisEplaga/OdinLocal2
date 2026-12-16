using ComponentFactory.Krypton.Toolkit;
using Odin.Global_Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Odin.Personnel.Tasks
{
    /// <summary>
    /// Создание / редактирование задачи: реквизиты, исполнители, этапы.
    /// </summary>
    public partial class frm_TaskEdit : KryptonForm
    {
        public frm_TaskEdit()
        {
            InitializeComponent();
            InitStageTable();
            InitGrids();
        }

        public frm_TaskEdit(int taskid, int userid)
            : this()
        {
            _TaskId = taskid;
            _UserId = userid;
        }

        #region Variables

        Tasks_BLL BLL = new Tasks_BLL();

        int _TaskId = 0;
        int _UserId = 0;

        DataTable _Users = null;
        DataTable _Stages = null;
        DataTable _UsersForCombo = null;

        #endregion

        #region Initialization

        private void InitStageTable()
        {
            _Stages = new DataTable("Stages");
            _Stages.Columns.Add("id", typeof(int));
            _Stages.Columns.Add("seq", typeof(int));
            _Stages.Columns.Add("name", typeof(string));
            _Stages.Columns.Add("assigneeid", typeof(int));
            _Stages.Columns.Add("assignee", typeof(string));
            _Stages.Columns.Add("duedate", typeof(DateTime));
            _Stages.Columns.Add("statusid", typeof(int));
            _Stages.Columns.Add("status", typeof(string));
        }

        private void InitGrids()
        {
            // сотрудники
            gv_Users.AutoGenerateColumns = false;
            gv_Users.Columns.Clear();

            var chk = new DataGridViewCheckBoxColumn();
            chk.Name = "chk_Sel";
            chk.DataPropertyName = "selected";
            chk.HeaderText = string.Empty;
            chk.Width = 30;
            chk.ReadOnly = false;
            gv_Users.Columns.Add(chk);

            var colUser = new DataGridViewTextBoxColumn();
            colUser.Name = "cn_UserName";
            colUser.DataPropertyName = "username";
            colUser.HeaderText = "Employee";
            colUser.Width = 210;
            colUser.ReadOnly = true;
            gv_Users.Columns.Add(colUser);

            // этапы
            gv_Stages.AutoGenerateColumns = false;
            gv_Stages.Columns.Clear();
            gv_Stages.DataSource = _Stages;

            AddStageColumn("cn_seq", "seq", "#", 30, true);
            AddStageColumn("cn_name", "name", "Stage", 200, true);
            AddStageColumn("cn_assignee", "assignee", "Assignee", 150, true);
            AddStageColumn("cn_due", "duedate", "Due", 80, true, "dd.MM.yyyy");
            AddStageColumn("cn_status", "status", "Status", 90, true);
            AddStageColumn("cn_id", "id", "id", 30, false);
            AddStageColumn("cn_statusid", "statusid", "statusid", 30, false);
            AddStageColumn("cn_assigneeid", "assigneeid", "assigneeid", 30, false);
        }

        private void AddStageColumn(string name, string prop, string header, int width, bool visible, string format = "")
        {
            var col = new DataGridViewTextBoxColumn();
            col.Name = name;
            col.DataPropertyName = prop;
            col.HeaderText = header;
            col.Width = width;
            col.Visible = visible;
            col.ReadOnly = true;
            if (!string.IsNullOrEmpty(format))
                col.DefaultCellStyle.Format = format;
            gv_Stages.Columns.Add(col);
        }

        private void InitCombos()
        {
            DataTable priorities = Tasks_BLL.GetPriorities();
            cmb_Priority.DataSource = priorities;
            cmb_Priority.DisplayMember = "name";
            cmb_Priority.ValueMember = "id";

            _Users = Tasks_BLL.GetUsers();
            if (!_Users.Columns.Contains("selected"))
            {
                _Users.Columns.Add("selected", typeof(bool));
                _Users.Columns["selected"].DefaultValue = false;
            }
            foreach (DataRow dr in _Users.Rows)
                dr["selected"] = false;

            gv_Users.EditMode = DataGridViewEditMode.EditOnEnter;
            gv_Users.DataSource = _Users;

            _UsersForCombo = Tasks_BLL.GetUsers();
            DataRow blank = _UsersForCombo.NewRow();
            blank["id"] = 0;
            blank["username"] = string.Empty;
            blank["fullname"] = string.Empty;
            blank["userlogin"] = string.Empty;
            _UsersForCombo.Rows.InsertAt(blank, 0);

            cmb_Controller.DataSource = _UsersForCombo;
            cmb_Controller.DisplayMember = "username";
            cmb_Controller.ValueMember = "id";

            DataTable stageUsers = Tasks_BLL.GetUsers();
            DataRow blank2 = stageUsers.NewRow();
            blank2["id"] = 0;
            blank2["username"] = string.Empty;
            blank2["fullname"] = string.Empty;
            blank2["userlogin"] = string.Empty;
            stageUsers.Rows.InsertAt(blank2, 0);

            cmb_StageAssignee.DataSource = stageUsers;
            cmb_StageAssignee.DisplayMember = "username";
            cmb_StageAssignee.ValueMember = "id";
        }

        #endregion

        #region Methods

        private static int ToInt(object value)
        {
            if (value == null || value == DBNull.Value)
                return 0;

            try
            {
                return Convert.ToInt32(value);
            }
            catch
            {
                return 0;
            }
        }

        private string UserNameById(int userid)
        {
            if (userid == 0 || _UsersForCombo == null)
                return string.Empty;

            foreach (DataRow dr in _UsersForCombo.Rows)
            {
                if (ToInt(dr["id"]) == userid)
                    return dr["username"].ToString();
            }

            return string.Empty;
        }

        private List<int> SelectedUserIds()
        {
            var res = new List<int>();

            if (_Users == null)
                return res;

            foreach (DataRow dr in _Users.Rows)
            {
                bool selected = false;
                try
                {
                    selected = Convert.ToBoolean(dr["selected"]);
                }
                catch
                {
                    selected = false;
                }

                if (selected)
                    res.Add(ToInt(dr["id"]));
            }

            return res;
        }

        private void SetCheckedUsers(IEnumerable<int> ids)
        {
            var list = new List<int>(ids);

            foreach (DataRow dr in _Users.Rows)
                dr["selected"] = list.Contains(ToInt(dr["id"]));

            UpdateAssigneesLabel();
        }

        private void UpdateAssigneesLabel()
        {
            int cnt = SelectedUserIds().Count;
            lbl_Assignees.Values.Text = "Assignees (checked: " + cnt.ToString() + ")";
        }

        private void LoadTask()
        {
            DataTable data = Tasks_BLL.GetTask(_TaskId);
            if (data.Rows.Count == 0)
            {
                MessageBox.Show(this, "Task not found.", "Tasks", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            DataRow dr = data.Rows[0];

            this.Text = "Task " + dr["taskno"] + " - " + dr["subject"];
            txt_Subject.Text = dr["subject"].ToString();
            txt_Description.Text = dr["description"] == DBNull.Value ? string.Empty : dr["description"].ToString();
            cmb_Priority.SelectedValue = ToInt(dr["priorityid"]);

            int controllerid = ToInt(dr["controllerid"]);
            cmb_Controller.SelectedValue = controllerid;

            dt_Due.Value = dr["duedate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["duedate"]);

            // исполнители
            var ids = new List<int>();
            DataTable assignees = Tasks_BLL.GetAssignees(_TaskId);
            foreach (DataRow ar in assignees.Rows)
                ids.Add(ToInt(ar["userid"]));
            SetCheckedUsers(ids);

            // этапы
            DataTable stages = Tasks_BLL.GetStages(_TaskId);
            _Stages.Clear();
            foreach (DataRow sr in stages.Rows)
            {
                DataRow row = _Stages.NewRow();
                row["id"] = ToInt(sr["id"]);
                row["seq"] = ToInt(sr["seq"]);
                row["name"] = sr["name"].ToString();
                row["assigneeid"] = ToInt(sr["assigneeid"]);
                row["assignee"] = sr["assignee"].ToString();
                row["duedate"] = sr["duedate"] == DBNull.Value ? (object)DBNull.Value : sr["duedate"];
                row["statusid"] = ToInt(sr["statusid"]);
                row["status"] = sr["status"].ToString();
                _Stages.Rows.Add(row);
            }

            lbl_Info.Values.Text = "Status: " + dr["status"] + "   |   Created: " +
                                   Convert.ToDateTime(dr["createdate"]).ToString("dd.MM.yyyy") +
                                   "   |   Author: " + dr["author"];
        }

        private void SavePendingStages(int taskid)
        {
            foreach (DataRow dr in _Stages.Rows)
            {
                if (ToInt(dr["id"]) != 0)
                    continue;

                DateTime? duedate = dr["duedate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["duedate"]);

                int stageid = BLL.SaveStage(0, taskid, dr["name"].ToString(), null,
                                            ToInt(dr["assigneeid"]), duedate, _UserId);
                dr["id"] = stageid;
                dr["statusid"] = StageState.New;
                dr["status"] = "New";
            }
        }

        #endregion

        #region Controls

        private void frm_TaskEdit_Load(object sender, EventArgs e)
        {
            if (_UserId == 0)
                _UserId = Tasks_BLL.GetCurrentUserId();

            if (_UserId == 0)
            {
                MessageBox.Show(this,
                    "Cannot identify the current user: login '" + Environment.UserName +
                    "' was not found in bas_users.", "Tasks", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            try
            {
                InitCombos();

                if (_TaskId != 0)
                {
                    LoadTask();
                }
                else
                {
                    this.Text = "New task";
                    cmb_Priority.SelectedValue = 2;
                    lbl_Info.Values.Text = "Check the assignees, add at least one stage - the task is closed through its stages.";
                    UpdateAssigneesLabel();
                }
            }
            catch (Exception ex)
            {
                Tasks_BLL.ShowError(this, ex);
            }
        }

        private void txt_UserFilter_TextChanged(object sender, EventArgs e)
        {
            if (_Users == null)
                return;

            string filter = txt_UserFilter.Text.Trim().Replace("'", "''");

            if (filter.Length == 0)
                _Users.DefaultView.RowFilter = string.Empty;
            else
                _Users.DefaultView.RowFilter = "username like '%" + filter + "%' or userlogin like '%" + filter + "%'";
        }

        private void gv_Users_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gv_Users.IsCurrentCellDirty)
                gv_Users.CommitEdit(DataGridViewDataErrorContexts.Commit);

            UpdateAssigneesLabel();
        }

        private void btn_AddStage_Click(object sender, EventArgs e)
        {
            string name = txt_StageName.Text.Trim();

            if (name.Length == 0)
            {
                MessageBox.Show(this, "Enter the stage name.", "Tasks", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_StageName.Focus();
                return;
            }

            int assigneeid = ToInt(cmb_StageAssignee.SelectedValue);

            DataRow dr = _Stages.NewRow();
            dr["id"] = 0;
            dr["seq"] = _Stages.Rows.Count + 1;
            dr["name"] = name;
            dr["assigneeid"] = assigneeid;
            dr["assignee"] = UserNameById(assigneeid);
            dr["duedate"] = dt_StageDue.Value == null ? (object)DBNull.Value : dt_StageDue.Value.Value;
            dr["statusid"] = StageState.New;
            dr["status"] = "New";
            _Stages.Rows.Add(dr);

            txt_StageName.Text = string.Empty;
            dt_StageDue.Value = null;
            txt_StageName.Focus();
        }

        private void btn_DelStage_Click(object sender, EventArgs e)
        {
            if (gv_Stages.CurrentRow == null)
                return;

            DataRowView drv = gv_Stages.CurrentRow.DataBoundItem as DataRowView;
            if (drv == null)
                return;

            int stageid = ToInt(drv["id"]);
            int statusid = ToInt(drv["statusid"]);

            if (statusid != StageState.New && statusid != StageState.Returned)
            {
                MessageBox.Show(this, "Only stages that are not started yet can be removed.",
                                "Tasks", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (stageid != 0)
            {
                DialogResult res = MessageBox.Show(this, "Remove stage '" + drv["name"] + "'?", "Tasks",
                                                   MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res != DialogResult.Yes)
                    return;

                try
                {
                    BLL.DeleteStage(stageid, _UserId);
                }
                catch (Exception ex)
                {
                    Tasks_BLL.ShowError(this, ex);
                    return;
                }
            }

            _Stages.Rows.Remove(drv.Row);
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            string subject = txt_Subject.Text.Trim();

            if (subject.Length == 0)
            {
                MessageBox.Show(this, "The task subject is required.", "Tasks",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_Subject.Focus();
                return;
            }

            var users = SelectedUserIds();
            if (users.Count == 0)
            {
                MessageBox.Show(this, "Check at least one assignee.", "Tasks",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_Stages.Rows.Count == 0)
            {
                MessageBox.Show(this, "Add at least one stage - the task is closed through its stages.", "Tasks",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int priorityid = ToInt(cmb_Priority.SelectedValue);
            if (priorityid == 0)
                priorityid = 2;

            int controllerid = ToInt(cmb_Controller.SelectedValue);

            try
            {
                int id = BLL.SaveTask(_TaskId, subject, txt_Description.Text, priorityid, controllerid,
                                      dt_Due.Value, _UserId);

                if (id == 0)
                {
                    MessageBox.Show(this, "The task was not saved. Check the database objects (db/tasks_module.sql).",
                                    "Tasks", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _TaskId = id;

                BLL.SyncAssignees(id, users, _UserId);
                SavePendingStages(id);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                Tasks_BLL.ShowError(this, ex);
            }
        }

        #endregion
    }
}
