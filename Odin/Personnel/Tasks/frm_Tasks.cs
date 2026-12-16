using Odin.Global_Classes;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Odin.Personnel.Tasks
{
    /// <summary>
    /// Вкладка "Задачи": список задач с фильтрами, создание, открытие карточки.
    /// </summary>
    public partial class frm_Tasks : BaseForm
    {
        public frm_Tasks()
        {
            InitializeComponent();
            InitGrid();
            InitFilters();
        }

        #region Variables

        Tasks_BLL BLL = new Tasks_BLL();

        int _UserId = 0;
        bool _Loading = true;

        #endregion

        #region Initialization

        private void InitFilters()
        {
            cmb_Scope.Items.Clear();
            cmb_Scope.Items.Add("My tasks");
            cmb_Scope.Items.Add("Tasks I set");
            cmb_Scope.Items.Add("Waiting for my approval");
            cmb_Scope.Items.Add("Overdue");
            cmb_Scope.Items.Add("All tasks");
            cmb_Scope.SelectedIndex = 0;

            cmb_State.Items.Clear();
            cmb_State.Items.Add("All");
            cmb_State.Items.Add("New");
            cmb_State.Items.Add("In progress");
            cmb_State.Items.Add("On approval");
            cmb_State.Items.Add("Done");
            cmb_State.Items.Add("Cancelled");
            cmb_State.Items.Add("Overdue");
            cmb_State.SelectedIndex = 0;

            lbl_Hint.Values.Text = "Double-click a task to open it. A task is closed only after all of its stages are approved.";
        }

        private void InitGrid()
        {
            gv_List.AutoGenerateColumns = false;
            gv_List.Columns.Clear();

            AddColumn("cn_id", "id", "id", 40, false);
            AddColumn("cn_taskno", "taskno", "No.", 70, true);
            AddColumn("cn_subject", "subject", "Subject", 300, true);
            AddColumn("cn_status", "status", "Status", 100, true);
            AddColumn("cn_statusid", "statusid", "statusid", 40, false);
            AddColumn("cn_priority", "priority", "Priority", 80, true);
            AddColumn("cn_progress", "progress", "Progress", 70, true, "0'%'");
            AddColumn("cn_stages", "stagescnt", "Stages", 60, true);
            AddColumn("cn_assignees", "assignees", "Assignees", 190, true);
            AddColumn("cn_controller", "controller", "Approves", 130, true);
            AddColumn("cn_author", "author", "Author", 130, true);
            AddColumn("cn_created", "createdate", "Created", 82, true, "dd.MM.yyyy");
            AddColumn("cn_due", "duedate", "Due", 82, true, "dd.MM.yyyy");
            AddColumn("cn_overdue", "isoverdue", "overdue", 40, false);
            AddColumn("cn_iamassignee", "iamassignee", "iamassignee", 40, false);
            AddColumn("cn_control", "icontrol", "icontrol", 40, false);
        }

        private void AddColumn(string name, string prop, string header, int width, bool visible, string format = "")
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
            gv_List.Columns.Add(col);
        }

        #endregion

        #region Methods

        private string Scope
        {
            get
            {
                switch (cmb_Scope.SelectedIndex)
                {
                    case 1: return "byme";
                    case 2: return "toapprove";
                    case 3: return "overdue";
                    case 4: return "all";
                    default: return "my";
                }
            }
        }

        private int FilterState
        {
            get
            {
                // 0 = All, 1..5 = статусы задачи, 6 = Overdue
                return cmb_State.SelectedIndex < 0 ? 0 : cmb_State.SelectedIndex;
            }
        }

        public void FillList()
        {
            if (_UserId == 0)
                return;

            try
            {
                DataTable data = Tasks_BLL.GetTasks(_UserId, Scope, FilterState, txt_Search.Text.Trim(),
                                                    dt_From.Value, dt_Till.Value);

                gv_List.DataSource = data;
                SetCellsColor();
                FillCounters();
                UpdateButtons();
            }
            catch (SqlException ex)
            {
                Tasks_BLL.ShowError(this, ex);
            }
            catch (Exception ex)
            {
                Tasks_BLL.ShowError(this, ex);
            }
        }

        private void FillCounters()
        {
            try
            {
                DataTable data = Tasks_BLL.GetCounters(_UserId);
                if (data.Rows.Count == 0)
                {
                    lbl_Counters.Values.Text = string.Empty;
                    return;
                }

                DataRow dr = data.Rows[0];

                lbl_Counters.Values.Text = "Assigned to me: " + Convert.ToInt32(dr["myopen"]) +
                                           "   |   Set by me: " + Convert.ToInt32(dr["bymeopen"]) +
                                           "   |   Waiting my approval: " + Convert.ToInt32(dr["toapprove"]) +
                                           "   |   Overdue: " + Convert.ToInt32(dr["overdue"]);
            }
            catch
            {
                lbl_Counters.Values.Text = string.Empty;
            }
        }

        private void SetCellsColor()
        {
            foreach (DataGridViewRow row in gv_List.Rows)
            {
                int statusid = ToInt(row.Cells["cn_statusid"].Value);
                int overdue = ToInt(row.Cells["cn_overdue"].Value);

                row.DefaultCellStyle.BackColor = Color.White;
                row.DefaultCellStyle.ForeColor = Color.Black;

                if (statusid == TaskState.Done)
                {
                    row.DefaultCellStyle.BackColor = Color.Gainsboro;
                    row.DefaultCellStyle.ForeColor = Color.DimGray;
                }
                else if (statusid == TaskState.Cancelled)
                {
                    row.DefaultCellStyle.BackColor = Color.Gainsboro;
                    row.DefaultCellStyle.ForeColor = Color.Gray;
                }
                else if (overdue == 1)
                {
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
                }
                else if (statusid == TaskState.OnApproval)
                {
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                }
            }
        }

        private void UpdateButtons()
        {
            bool hasrow = gv_List.CurrentRow != null && gv_List.CurrentRow.Index >= 0;
            btn_Open.Enabled = hasrow;
            btn_Delete.Enabled = hasrow && (ToInt(gv_List.CurrentRow.Cells["cn_control"].Value) == 1);
        }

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

        public int SelectedTaskId
        {
            get
            {
                if (gv_List.CurrentRow == null)
                    return 0;

                return ToInt(gv_List.CurrentRow.Cells["cn_id"].Value);
            }
        }

        private void OpenSelected()
        {
            int id = SelectedTaskId;
            if (id == 0)
                return;

            using (var frm = new frm_TaskCard(id, _UserId))
            {
                frm.ShowDialog(this);
            }

            FillList();
        }

        #endregion

        #region Controls

        private void frm_Tasks_Load(object sender, EventArgs e)
        {
            _UserId = Tasks_BLL.GetCurrentUserId();

            if (_UserId == 0)
            {
                MessageBox.Show(this,
                    "Cannot identify the current user: login '" + Environment.UserName +
                    "' was not found in bas_users.", "Tasks", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            _Loading = false;
            FillList();
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            FillList();
        }

        private void btn_Find_Click(object sender, EventArgs e)
        {
            FillList();
        }

        private void txt_Search_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                FillList();
            }
        }

        private void cmb_Scope_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_Loading)
                FillList();
        }

        private void cmb_State_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_Loading)
                FillList();
        }

        private void gv_List_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void gv_List_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                OpenSelected();
        }

        private void btn_Open_Click(object sender, EventArgs e)
        {
            OpenSelected();
        }

        private void btn_New_Click(object sender, EventArgs e)
        {
            using (var frm = new frm_TaskEdit(0, _UserId))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                    FillList();
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            int id = SelectedTaskId;
            if (id == 0)
                return;

            string no = string.Empty;
            try
            {
                no = gv_List.CurrentRow.Cells["cn_taskno"].Value.ToString();
            }
            catch
            {
                no = id.ToString();
            }

            DialogResult res = MessageBox.Show(this, "Delete task " + no + "?", "Tasks",
                                               MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res != DialogResult.Yes)
                return;

            try
            {
                BLL.DeleteTask(id, _UserId);
                FillList();
            }
            catch (Exception ex)
            {
                Tasks_BLL.ShowError(this, ex);
            }
        }

        #endregion
    }
}
