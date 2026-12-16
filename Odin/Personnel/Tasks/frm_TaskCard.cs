using ComponentFactory.Krypton.Toolkit;
using Odin.Global_Classes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Odin.Personnel.Tasks
{
    /// <summary>
    /// Карточка задачи: этапы с подтверждением, лента комментариев и событий.
    /// </summary>
    public partial class frm_TaskCard : KryptonForm
    {
        public frm_TaskCard()
        {
            InitializeComponent();
            InitGrids();
        }

        public frm_TaskCard(int taskid, int userid)
            : this()
        {
            _TaskId = taskid;
            _UserId = userid;
        }

        #region Variables

        Tasks_BLL BLL = new Tasks_BLL();

        int _TaskId = 0;
        int _UserId = 0;
        int _AuthorId = 0;
        int _ControllerId = 0;
        int _TaskStatusId = 0;

        bool _IamAssignee = false;
        bool _IamStageAssignee = false;

        bool CanManage
        {
            get { return _UserId != 0 && (_AuthorId == _UserId || _ControllerId == _UserId); }
        }

        bool TaskOpen
        {
            get { return _TaskStatusId != TaskState.Done && _TaskStatusId != TaskState.Cancelled; }
        }

        #endregion

        #region Initialization

        private void InitGrids()
        {
            gv_Stages.AutoGenerateColumns = false;
            gv_Stages.Columns.Clear();
            AddColumn(gv_Stages, "cn_st_seq", "seq", "#", 30, true, "");
            AddColumn(gv_Stages, "cn_st_name", "name", "Stage", 220, true, "");
            AddColumn(gv_Stages, "cn_st_assignee", "assignee", "Assignee", 150, true, "");
            AddColumn(gv_Stages, "cn_st_due", "duedate", "Due", 80, true, "dd.MM.yyyy");
            AddColumn(gv_Stages, "cn_st_status", "status", "Status", 95, true, "");
            AddColumn(gv_Stages, "cn_st_approvedby", "approvedby_name", "Approved by", 130, true, "");
            AddColumn(gv_Stages, "cn_st_approveddate", "approveddate", "Approved on", 95, true, "dd.MM.yyyy");
            AddColumn(gv_Stages, "cn_st_comment", "comment", "Note", 250, true, "");
            AddColumn(gv_Stages, "cn_st_id", "id", "id", 30, false, "");
            AddColumn(gv_Stages, "cn_st_statusid", "statusid", "statusid", 30, false, "");
            AddColumn(gv_Stages, "cn_st_assigneeid", "assigneeid", "assigneeid", 30, false, "");

            gv_Feed.AutoGenerateColumns = false;
            gv_Feed.Columns.Clear();
            AddColumn(gv_Feed, "cn_fd_date", "createdate", "Date", 115, true, "dd.MM.yyyy HH:mm");
            AddColumn(gv_Feed, "cn_fd_user", "username", "User", 140, true, "");
            AddColumn(gv_Feed, "cn_fd_stage", "stagename", "Stage", 130, true, "");
            AddColumn(gv_Feed, "cn_fd_message", "message", "Comment / event", 620, true, "");
            AddColumn(gv_Feed, "cn_fd_kind", "kind", "kind", 30, false, "");
        }

        private static void AddColumn(DataGridView grid, string name, string prop, string header,
                                      int width, bool visible, string format)
        {
            var col = new DataGridViewTextBoxColumn();
            col.Name = name;
            col.DataPropertyName = prop;
            col.HeaderText = header;
            col.Width = width;
            col.Visible = visible;
            col.ReadOnly = true;
            col.SortMode = DataGridViewColumnSortMode.Automatic;
            if (!string.IsNullOrEmpty(format))
                col.DefaultCellStyle.Format = format;
            grid.Columns.Add(col);
        }

        private void LoadStageAssignees()
        {
            DataTable users = Tasks_BLL.GetUsers();
            DataRow blank = users.NewRow();
            blank["id"] = 0;
            blank["username"] = string.Empty;
            blank["fullname"] = string.Empty;
            blank["userlogin"] = string.Empty;
            users.Rows.InsertAt(blank, 0);

            cmb_StageAssignee.DataSource = users;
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

        private void FillAll()
        {
            try
            {
                FillHeader();
                FillStages();
                FillFeed();
                UpdateButtons();
            }
            catch (Exception ex)
            {
                Tasks_BLL.ShowError(this, ex);
            }
        }

        private void FillHeader()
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

            _AuthorId = ToInt(dr["authorid"]);
            _ControllerId = ToInt(dr["controllerid"]);
            _TaskStatusId = ToInt(dr["statusid"]);

            this.Text = "Task " + dr["taskno"];

            lbl_Number.Values.Text = dr["taskno"].ToString();
            lbl_Status.Values.Text = "Status: " + dr["status"];
            lbl_Priority.Values.Text = "Priority: " + dr["priority"];

            string due = dr["duedate"] == DBNull.Value
                ? "not set"
                : Convert.ToDateTime(dr["duedate"]).ToString("dd.MM.yyyy");

            if (ToInt(dr["isoverdue"]) == 1)
                due = due + "  (OVERDUE)";

            lbl_Due.Values.Text = "Due: " + due;
            txt_Subject.Text = dr["subject"].ToString();

            lbl_Author.Values.Text = "Author: " + dr["author"];
            lbl_Controller.Values.Text = "Approves: " +
                (dr["controllerid"] == DBNull.Value ? "-" : dr["controller"].ToString());
            lbl_Assignees.Values.Text = "Assignees: " + dr["assignees"];

            // кто я в этой задаче
            _IamAssignee = false;
            _IamStageAssignee = false;

            DataTable assignees = Tasks_BLL.GetAssignees(_TaskId);
            foreach (DataRow ar in assignees.Rows)
            {
                if (ToInt(ar["userid"]) == _UserId)
                    _IamAssignee = true;
            }

            DataTable stages = Tasks_BLL.GetStages(_TaskId);
            foreach (DataRow sr in stages.Rows)
            {
                if (ToInt(sr["assigneeid"]) == _UserId)
                    _IamStageAssignee = true;
            }

            lbl_Hint.Values.Text = CanManage
                ? "You are the author or the approver: you can approve or return stages."
                : (_IamAssignee || _IamStageAssignee
                    ? "You are an assignee: start the stage, do the work and submit it for approval."
                    : "You can comment on this task.");
        }

        private void FillStages()
        {
            gv_Stages.DataSource = Tasks_BLL.GetStages(_TaskId);
            SetStageColors();
        }

        private void SetStageColors()
        {
            foreach (DataGridViewRow row in gv_Stages.Rows)
            {
                int statusid = ToInt(row.Cells["cn_st_statusid"].Value);

                row.DefaultCellStyle.BackColor = Color.White;
                row.DefaultCellStyle.ForeColor = Color.Black;

                switch (statusid)
                {
                    case StageState.InProgress:
                        row.DefaultCellStyle.BackColor = Color.AliceBlue;
                        break;
                    case StageState.OnApproval:
                        row.DefaultCellStyle.BackColor = Color.LightYellow;
                        break;
                    case StageState.Approved:
                        row.DefaultCellStyle.BackColor = Color.Honeydew;
                        row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                        break;
                    case StageState.Returned:
                        row.DefaultCellStyle.BackColor = Color.MistyRose;
                        break;
                }
            }
        }

        private void FillFeed()
        {
            gv_Feed.DataSource = Tasks_BLL.GetFeed(_TaskId);
            SetFeedColors();
        }

        private void SetFeedColors()
        {
            foreach (DataGridViewRow row in gv_Feed.Rows)
            {
                if (row.Cells["cn_fd_kind"].Value != null &&
                    row.Cells["cn_fd_kind"].Value.ToString() == "event")
                {
                    row.DefaultCellStyle.ForeColor = Color.DimGray;
                }
                else
                {
                    row.DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }

        private int SelectedStageId()
        {
            if (gv_Stages.CurrentRow == null)
                return 0;

            return ToInt(gv_Stages.CurrentRow.Cells["cn_st_id"].Value);
        }

        private int SelectedStageStatusId()
        {
            if (gv_Stages.CurrentRow == null)
                return 0;

            return ToInt(gv_Stages.CurrentRow.Cells["cn_st_statusid"].Value);
        }

        private int SelectedStageAssigneeId()
        {
            if (gv_Stages.CurrentRow == null)
                return 0;

            return ToInt(gv_Stages.CurrentRow.Cells["cn_st_assigneeid"].Value);
        }

        private void UpdateButtons()
        {
            int st = SelectedStageStatusId();
            int stageassignee = SelectedStageAssigneeId();
            bool stageMenu = CanManage && TaskOpen;
            bool isStageAssignee = stageassignee != 0 && stageassignee == _UserId;

            btn_Start.Enabled = TaskOpen && (st == StageState.New || st == StageState.Returned) &&
                                (isStageAssignee || CanManage);
            btn_Submit.Enabled = TaskOpen && st == StageState.InProgress && (isStageAssignee || CanManage);
            btn_Approve.Enabled = TaskOpen && st == StageState.OnApproval && CanManage;
            btn_Return.Enabled = TaskOpen && (st == StageState.OnApproval || st == StageState.Approved) && CanManage;

            txt_StageName.Enabled = stageMenu;
            cmb_StageAssignee.Enabled = stageMenu;
            dt_StageDue.Enabled = stageMenu;
            btn_AddStage.Enabled = stageMenu;
            btn_DelStage.Enabled = stageMenu && (st == StageState.New || st == StageState.Returned);

            btn_Take.Enabled = TaskOpen && (_IamAssignee || _IamStageAssignee || CanManage);
            btn_CancelTask.Enabled = CanManage && TaskOpen;
            btn_Edit.Enabled = CanManage && TaskOpen;
        }

        /// <summary>
        /// Запрос комментария. Возвращает null, если пользователь отказался.
        /// </summary>
        private string AskComment(string caption, string prompt, bool required)
        {
            while (true)
            {
                string text = string.Empty;
                DialogResult res = Helper.InputBox(caption, prompt, ref text);

                if (res != DialogResult.OK)
                    return null;

                text = (text ?? string.Empty).Trim();

                if (text.Length == 0 && required)
                {
                    MessageBox.Show(this, "Please write a comment.", "Tasks",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    continue;
                }

                return text;
            }
        }

        #endregion

        #region Controls

        private void frm_TaskCard_Load(object sender, EventArgs e)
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
                LoadStageAssignees();
                FillAll();
            }
            catch (Exception ex)
            {
                Tasks_BLL.ShowError(this, ex);
            }
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            FillAll();
        }

        private void gv_Stages_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void btn_Start_Click(object sender, EventArgs e)
        {
            int id = SelectedStageId();
            if (id == 0)
                return;

            try
            {
                BLL.StartStage(id, _UserId);
                FillAll();
            }
            catch (Exception ex)
            {
                Tasks_BLL.ShowError(this, ex);
            }
        }

        private void btn_Submit_Click(object sender, EventArgs e)
        {
            int id = SelectedStageId();
            if (id == 0)
                return;

            string comment = AskComment("Submit stage", "Comment for the approver (optional):", false);
            if (comment == null)
                return;

            try
            {
                BLL.SubmitStage(id, _UserId, comment);
                FillAll();
            }
            catch (Exception ex)
            {
                Tasks_BLL.ShowError(this, ex);
            }
        }

        private void btn_Approve_Click(object sender, EventArgs e)
        {
            int id = SelectedStageId();
            if (id == 0)
                return;

            string comment = AskComment("Approve stage", "Comment (optional):", false);
            if (comment == null)
                return;

            try
            {
                BLL.ApproveStage(id, _UserId, comment);
                FillAll();
            }
            catch (Exception ex)
            {
                Tasks_BLL.ShowError(this, ex);
            }
        }

        private void btn_Return_Click(object sender, EventArgs e)
        {
            int id = SelectedStageId();
            if (id == 0)
                return;

            string comment = AskComment("Return stage", "What has to be corrected?", true);
            if (string.IsNullOrEmpty(comment))
                return;

            try
            {
                BLL.ReturnStage(id, _UserId, comment);
                FillAll();
            }
            catch (Exception ex)
            {
                Tasks_BLL.ShowError(this, ex);
            }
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
            DateTime? duedate = dt_StageDue.Value;

            try
            {
                BLL.SaveStage(0, _TaskId, name, null, assigneeid, duedate, _UserId);
                txt_StageName.Text = string.Empty;
                dt_StageDue.Value = null;
                FillAll();
            }
            catch (Exception ex)
            {
                Tasks_BLL.ShowError(this, ex);
            }
        }

        private void btn_DelStage_Click(object sender, EventArgs e)
        {
            int id = SelectedStageId();
            if (id == 0)
                return;

            if (MessageBox.Show(this, "Remove the selected stage?", "Tasks",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                BLL.DeleteStage(id, _UserId);
                FillAll();
            }
            catch (Exception ex)
            {
                Tasks_BLL.ShowError(this, ex);
            }
        }

        private void btn_AddComment_Click(object sender, EventArgs e)
        {
            string text = txt_Comment.Text.Trim();

            if (text.Length == 0)
            {
                MessageBox.Show(this, "Write a comment first.", "Tasks",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_Comment.Focus();
                return;
            }

            try
            {
                BLL.AddComment(_TaskId, 0, _UserId, text);
                txt_Comment.Text = string.Empty;
                FillFeed();
            }
            catch (Exception ex)
            {
                Tasks_BLL.ShowError(this, ex);
            }
        }

        private void btn_Take_Click(object sender, EventArgs e)
        {
            try
            {
                BLL.TakeTask(_TaskId, _UserId);
                FillAll();
            }
            catch (Exception ex)
            {
                Tasks_BLL.ShowError(this, ex);
            }
        }

        private void btn_CancelTask_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(this, "Cancel this task?", "Tasks",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string comment = AskComment("Cancel task", "Reason (optional):", false);
            if (comment == null)
                return;

            try
            {
                BLL.CancelTask(_TaskId, _UserId, comment);
                FillAll();
            }
            catch (Exception ex)
            {
                Tasks_BLL.ShowError(this, ex);
            }
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            using (var frm = new frm_TaskEdit(_TaskId, _UserId))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                    FillAll();
            }
        }

        #endregion
    }
}
