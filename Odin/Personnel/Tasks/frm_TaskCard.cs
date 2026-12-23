using ComponentFactory.Krypton.Toolkit;
using Odin.Global_Classes;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Odin.Personnel.Tasks
{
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
        int _StatusId = 0;

        bool IsAuthor
        {
            get { return _AuthorId == _UserId; }
        }

        bool IsController
        {
            get { return _ControllerId == _UserId; }
        }

        bool TaskOpen
        {
            get { return _StatusId != TaskState.Done && _StatusId != TaskState.Cancelled; }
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

            gv_Comments.AutoGenerateColumns = false;
            gv_Comments.Columns.Clear();
            AddColumn(gv_Comments, "cn_cm_date", "createdate", "Date", 115, true, "dd.MM.yyyy HH:mm");
            AddColumn(gv_Comments, "cn_cm_user", "username", "User", 140, true, "");
            AddColumn(gv_Comments, "cn_cm_stage", "stagename", "Stage", 130, true, "");
            AddColumn(gv_Comments, "cn_cm_text", "comment", "Comment", 620, true, "");
            AddColumn(gv_Comments, "cn_cm_id", "id", "id", 30, false, "");
            AddColumn(gv_Comments, "cn_cm_userid", "userid", "userid", 30, false, "");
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
            DataTable users = Tasks_BLL.GetAssignees(_TaskId);
            DataRow blank = users.NewRow();
            blank["userid"] = 0;
            blank["username"] = string.Empty;
            blank["userlogin"] = string.Empty;
            users.Rows.InsertAt(blank, 0);

            cmb_StageAssignee.DisplayMember = "username";
            cmb_StageAssignee.ValueMember = "userid";
            cmb_StageAssignee.DataSource = users;
        }

        #endregion

        #region Methods

        private static int ToInt(object value)
        {
            return value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
        }

        private void FillAll()
        {
            try
            {
                FillHeader();
                LoadStageAssignees();
                FillStages();
                FillComments();
            }
            catch (Exception ex)
            {
                Tasks_BLL.ShowError(this, ex);
            }
        }

        private void FillHeader()
        {
            DataRow dr = Tasks_BLL.GetTask(_TaskId, _UserId).Rows[0];

            _AuthorId = ToInt(dr["authorid"]);
            _ControllerId = ToInt(dr["controllerid"]);
            _StatusId = ToInt(dr["statusid"]);

            this.Text = "Task " + dr["taskno"];
            lbl_Number.Values.Text = dr["taskno"].ToString();
            lbl_Status.Values.Text = "Status: " + dr["status"];
            lbl_Priority.Values.Text = "Priority: " + dr["priority"];
            lbl_Due.Values.Text = "Due: " + (dr["duedate"] == DBNull.Value
                ? "not set"
                : Convert.ToDateTime(dr["duedate"]).ToString("dd.MM.yyyy")) +
                (ToInt(dr["isoverdue"]) == 1 ? "  (overdue)" : "");
            txt_Subject.Text = dr["subject"].ToString();
            txt_Description.Text = dr["description"].ToString();
            lbl_Author.Values.Text = "Author: " + dr["author"];
            lbl_Controller.Values.Text = "Approves: " + dr["controller"];
            lbl_Assignees.Values.Text = "Assignees: " + dr["assignees"];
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
                row.DefaultCellStyle.BackColor = Color.White;
                row.DefaultCellStyle.ForeColor = Color.Black;

                switch (ToInt(row.Cells["cn_st_statusid"].Value))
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

        private void FillComments()
        {
            gv_Comments.DataSource = Tasks_BLL.GetComments(_TaskId);
            UpdateCommentButtons();
        }

        private void UpdateCommentButtons()
        {
            btn_EditComment.Enabled = gv_Comments.CurrentRow != null &&
                                      ToInt(gv_Comments.CurrentRow.Cells["cn_cm_userid"].Value) == _UserId;
        }

        private int SelectedStageId()
        {
            return gv_Stages.CurrentRow == null ? 0 : ToInt(gv_Stages.CurrentRow.Cells["cn_st_id"].Value);
        }

        private int SelectedStageStatusId()
        {
            return gv_Stages.CurrentRow == null ? 0 : ToInt(gv_Stages.CurrentRow.Cells["cn_st_statusid"].Value);
        }

        private int SelectedStageAssigneeId()
        {
            return gv_Stages.CurrentRow == null ? 0 : ToInt(gv_Stages.CurrentRow.Cells["cn_st_assigneeid"].Value);
        }

        private void UpdateButtons()
        {
            int stageid = SelectedStageStatusId();
            bool assignee = _UserId != 0 && SelectedStageAssigneeId() == _UserId;
            bool author = IsAuthor && TaskOpen;
            bool controller = IsController && TaskOpen;

            btn_Start.Enabled = TaskOpen && assignee && (stageid == StageState.New || stageid == StageState.Returned);
            btn_Submit.Enabled = TaskOpen && assignee && stageid == StageState.InProgress;
            btn_Approve.Enabled = controller && stageid == StageState.OnApproval;
            btn_Return.Enabled = controller && (stageid == StageState.OnApproval || stageid == StageState.Approved);

            txt_StageName.Enabled = author;
            cmb_StageAssignee.Enabled = author;
            dt_StageDue.Enabled = author;
            btn_AddStage.Enabled = author;
            btn_DelStage.Enabled = author && (stageid == StageState.New || stageid == StageState.Returned);

            btn_CancelTask.Enabled = author;
            btn_Edit.Enabled = author;
        }

        private string AskComment(string caption, string prompt, bool required)
        {
            while (true)
            {
                string text = string.Empty;

                if (Helper.InputBox(caption, prompt, ref text) != DialogResult.OK)
                    return null;

                text = text.Trim();

                if (text.Length > 0 || !required)
                    return text;
            }
        }

        private void SetStatus(int statusid, string comment)
        {
            int id = SelectedStageId();

            if (id == 0)
                return;

            BLL.SetStageStatus(id, statusid, comment, _UserId);
            FillAll();
            UpdateButtons();
        }

        #endregion

        #region Controls

        private void frm_TaskCard_Load(object sender, EventArgs e)
        {
            FillAll();
            UpdateButtons();
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            FillAll();
            UpdateButtons();
        }

        private void gv_Stages_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void btn_Start_Click(object sender, EventArgs e)
        {
            try
            {
                SetStatus(StageState.InProgress, null);
            }
            catch (Exception ex)
            {
                Tasks_BLL.ShowError(this, ex);
            }
        }

        private void btn_Submit_Click(object sender, EventArgs e)
        {
            string comment = AskComment("Submit stage", "Comment for the approver (optional):", false);

            if (comment == null)
                return;

            try
            {
                SetStatus(StageState.OnApproval, comment);
            }
            catch (Exception ex)
            {
                Tasks_BLL.ShowError(this, ex);
            }
        }

        private void btn_Approve_Click(object sender, EventArgs e)
        {
            string comment = AskComment("Approve stage", "Comment (optional):", false);

            if (comment == null)
                return;

            try
            {
                SetStatus(StageState.Approved, comment);
            }
            catch (Exception ex)
            {
                Tasks_BLL.ShowError(this, ex);
            }
        }

        private void btn_Return_Click(object sender, EventArgs e)
        {
            string comment = AskComment("Return stage", "What has to be corrected?", true);

            if (string.IsNullOrEmpty(comment))
                return;

            try
            {
                SetStatus(StageState.Returned, comment);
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

            if (assigneeid == 0)
            {
                MessageBox.Show(this, "Choose the stage assignee.", "Tasks", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmb_StageAssignee.Focus();
                return;
            }

            try
            {
                BLL.AddStage(_TaskId, name, assigneeid, dt_StageDue.Value, _UserId);
                txt_StageName.Text = string.Empty;
                dt_StageDue.Value = null;
                FillAll();
                UpdateButtons();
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
                UpdateButtons();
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
                MessageBox.Show(this, "Write a comment first.", "Tasks", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_Comment.Focus();
                return;
            }

            try
            {
                BLL.AddComment(_TaskId, 0, _UserId, text);
                txt_Comment.Text = string.Empty;
                FillComments();
            }
            catch (Exception ex)
            {
                Tasks_BLL.ShowError(this, ex);
            }
        }

        private void gv_Comments_SelectionChanged(object sender, EventArgs e)
        {
            UpdateCommentButtons();
        }

        private void btn_EditComment_Click(object sender, EventArgs e)
        {
            if (gv_Comments.CurrentRow == null)
                return;

            int id = ToInt(gv_Comments.CurrentRow.Cells["cn_cm_id"].Value);
            string text = gv_Comments.CurrentRow.Cells["cn_cm_text"].Value.ToString();

            if (Helper.InputBox("Edit comment", "Comment:", ref text) != DialogResult.OK)
                return;

            text = text.Trim();

            if (text.Length == 0)
                return;

            try
            {
                BLL.EditComment(id, _UserId, text);
                FillComments();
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

            try
            {
                BLL.CancelTask(_TaskId, _UserId);
                FillAll();
                UpdateButtons();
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
                {
                    FillAll();
                    UpdateButtons();
                }
            }
        }

        #endregion
    }
}
