using ComponentFactory.Krypton.Toolkit;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace Odin.Personnel.Tasks
{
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
            gv_Users.AutoGenerateColumns = false;
            gv_Users.Columns.Clear();

            var chk = new DataGridViewCheckBoxColumn();
            chk.Name = "chk_Sel";
            chk.DataPropertyName = "selected";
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
            cmb_Priority.DataSource = Tasks_BLL.GetPriorities();
            cmb_Priority.DisplayMember = "name";
            cmb_Priority.ValueMember = "id";

            _Users = Tasks_BLL.GetUsers();
            _Users.Columns.Add("selected", typeof(bool));

            foreach (DataRow dr in _Users.Rows)
                dr["selected"] = false;

            gv_Users.EditMode = DataGridViewEditMode.EditOnEnter;
            gv_Users.DataSource = _Users;

            cmb_Controller.DataSource = UsersForCombo();
            cmb_Controller.DisplayMember = "username";
            cmb_Controller.ValueMember = "id";

            DataTable depts = Tasks_BLL.GetDepartments();
            DataRow none = depts.NewRow();
            none["id"] = 0;
            none["department"] = "(department)";
            depts.Rows.InsertAt(none, 0);

            cmb_Dept.DisplayMember = "department";
            cmb_Dept.ValueMember = "id";
            cmb_Dept.DataSource = depts;

            RefreshStageAssignees();
        }

        private void RefreshStageAssignees()
        {
            int previd = cmb_StageAssignee.SelectedValue == null ? 0 : ToInt(cmb_StageAssignee.SelectedValue);

            var users = new DataTable();
            users.Columns.Add("id", typeof(int));
            users.Columns.Add("username", typeof(string));

            DataRow none = users.NewRow();
            none["id"] = 0;
            none["username"] = string.Empty;
            users.Rows.Add(none);

            foreach (DataRow dr in _Users.Rows)
            {
                if (!Convert.ToBoolean(dr["selected"]))
                    continue;

                DataRow row = users.NewRow();
                row["id"] = dr["id"];
                row["username"] = dr["username"];
                users.Rows.Add(row);
            }

            cmb_StageAssignee.DisplayMember = "username";
            cmb_StageAssignee.ValueMember = "id";
            cmb_StageAssignee.DataSource = users;
            cmb_StageAssignee.SelectedValue = previd;

            if (cmb_StageAssignee.SelectedValue == null)
                cmb_StageAssignee.SelectedIndex = 0;
        }

        private void CheckDepartmentUsers()
        {
            int deptid = cmb_Dept.SelectedValue == null ? 0 : ToInt(cmb_Dept.SelectedValue);

            if (deptid == 0)
                return;

            foreach (DataRow dr in _Users.Rows)
            {
                if (ToInt(dr["deptid"]) == deptid)
                    dr["selected"] = true;
            }

            UpdateAssigneesLabel();
            RefreshStageAssignees();
        }

        private static DataTable UsersForCombo()
        {
            DataTable users = Tasks_BLL.GetUsers();
            DataRow blank = users.NewRow();
            blank["id"] = 0;
            blank["username"] = string.Empty;
            blank["userlogin"] = string.Empty;
            users.Rows.InsertAt(blank, 0);
            return users;
        }

        #endregion

        #region Methods

        private static int ToInt(object value)
        {
            return value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
        }

        private string UserNameById(int userid)
        {
            if (userid == 0 || _Users == null)
                return string.Empty;

            foreach (DataRow dr in _Users.Rows)
            {
                if (ToInt(dr["id"]) == userid)
                    return dr["username"].ToString();
            }

            return string.Empty;
        }

        private List<int> SelectedUserIds()
        {
            var res = new List<int>();

            foreach (DataRow dr in _Users.Rows)
            {
                if (Convert.ToBoolean(dr["selected"]))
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
            RefreshStageAssignees();
        }

        private void UpdateAssigneesLabel()
        {
            lbl_Assignees.Values.Text = "Assignees (checked: " + SelectedUserIds().Count + ")";
        }

        private void LoadTask()
        {
            DataRow dr = Tasks_BLL.GetTask(_TaskId, _UserId).Rows[0];

            this.Text = "Task " + dr["taskno"] + " - " + dr["subject"];
            txt_Subject.Text = dr["subject"].ToString();
            txt_Description.Text = dr["description"].ToString();
            cmb_Priority.SelectedValue = ToInt(dr["priorityid"]);
            cmb_Controller.SelectedValue = ToInt(dr["controllerid"]);
            dt_Due.Value = dr["duedate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["duedate"]);

            var ids = new List<int>();
            foreach (DataRow ar in Tasks_BLL.GetAssignees(_TaskId).Rows)
                ids.Add(ToInt(ar["userid"]));
            SetCheckedUsers(ids);

            _Stages.Clear();
            foreach (DataRow sr in Tasks_BLL.GetStages(_TaskId).Rows)
                AddStageRow(ToInt(sr["id"]), ToInt(sr["seq"]), sr["name"].ToString(), ToInt(sr["assigneeid"]),
                            sr["duedate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(sr["duedate"]),
                            ToInt(sr["statusid"]), sr["status"].ToString());

            lbl_Info.Values.Text = dr["status"] + ", created " +
                                   Convert.ToDateTime(dr["createdate"]).ToString("dd.MM.yyyy") +
                                   ", author " + dr["author"];
        }

        private void AddStageRow(int id, int seq, string name, int assigneeid, DateTime? duedate, int statusid, string status)
        {
            DataRow dr = _Stages.NewRow();
            dr["id"] = id;
            dr["seq"] = seq;
            dr["name"] = name;
            dr["assigneeid"] = assigneeid;
            dr["assignee"] = UserNameById(assigneeid);
            dr["duedate"] = duedate == null ? (object)DBNull.Value : duedate.Value;
            dr["statusid"] = statusid;
            dr["status"] = status;
            _Stages.Rows.Add(dr);
        }

        private void SavePendingStages(int taskid)
        {
            foreach (DataRow dr in _Stages.Rows)
            {
                if (ToInt(dr["id"]) != 0)
                    continue;

                DateTime? duedate = dr["duedate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(dr["duedate"]);

                dr["id"] = BLL.AddStage(taskid, dr["name"].ToString(), ToInt(dr["assigneeid"]), duedate, _UserId);
                dr["statusid"] = StageState.New;
                dr["status"] = "New";
            }
        }

        #endregion

        #region Controls

        private void frm_TaskEdit_Load(object sender, EventArgs e)
        {
            InitCombos();

            if (_TaskId != 0)
            {
                LoadTask();
                return;
            }

            this.Text = "New task";
            cmb_Priority.SelectedValue = 2;
            UpdateAssigneesLabel();
            lbl_Info.Values.Text = "Check the assignees and add at least one stage.";
        }

        private void txt_UserFilter_TextChanged(object sender, EventArgs e)
        {
            string filter = txt_UserFilter.Text.Trim().Replace("'", "''");

            _Users.DefaultView.RowFilter = filter.Length == 0
                ? string.Empty
                : "username like '%" + filter + "%' or userlogin like '%" + filter + "%'";
        }

        private void gv_Users_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gv_Users.IsCurrentCellDirty)
                gv_Users.CommitEdit(DataGridViewDataErrorContexts.Commit);

            UpdateAssigneesLabel();
            RefreshStageAssignees();
        }

        private void cmb_Dept_SelectedIndexChanged(object sender, EventArgs e)
        {
            CheckDepartmentUsers();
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

            if (assigneeid == 0)
            {
                MessageBox.Show(this, "Choose the stage assignee.", "Tasks", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmb_StageAssignee.Focus();
                return;
            }

            AddStageRow(0, _Stages.Rows.Count + 1, name, assigneeid, dt_StageDue.Value,
                        StageState.New, "New");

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
                if (MessageBox.Show(this, "Remove stage '" + drv["name"] + "'?", "Tasks",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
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
                MessageBox.Show(this, "Add at least one stage.", "Tasks",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int controllerid = ToInt(cmb_Controller.SelectedValue);

            if (controllerid == 0)
            {
                MessageBox.Show(this, "Choose who approves the task.", "Tasks",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmb_Controller.Focus();
                return;
            }

            int priorityid = ToInt(cmb_Priority.SelectedValue);

            try
            {
                if (_TaskId == 0)
                    _TaskId = BLL.AddTask(subject, txt_Description.Text, priorityid, controllerid, dt_Due.Value, _UserId);
                else
                    BLL.EditTask(_TaskId, subject, txt_Description.Text, priorityid, controllerid, dt_Due.Value, _UserId);

                BLL.SyncAssignees(_TaskId, users, _UserId);
                SavePendingStages(_TaskId);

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
