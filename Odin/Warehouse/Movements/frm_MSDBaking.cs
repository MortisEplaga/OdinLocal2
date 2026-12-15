using ComponentFactory.Krypton.Docking;
using Odin.Global_Classes;
using Odin.Tools;
using System;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace Odin.Warehouse.Movements
{
    public partial class frm_MSDBaking : BaseForm
    {
        public frm_MSDBaking()
        {
            InitializeComponent();
            ED1 = new ExportData(this.gv_Comments, "MSDBaking.xls", this.Name);
        }

        #region Variables

        public string sConnStr = Properties.Settings.Default.OdinDBConnectionString;
        class_Global glob_Class = new class_Global();
        DAL_Functions DAL = new DAL_Functions();
        AdmMenu mMenu = new AdmMenu();
        ExportData ED1;
        Helper MyHelper = new Helper();

        public int RowIndexC = 0;
        public int ColumnIndexC = 0;
        public string ColumnNameC = "";
        public string CellValueC = "";
        public int ControlWidth = 250;

        public int IsActive
        {
            get
            {
                return chk_Active.CheckState == CheckState.Checked ? -1 : chk_Active.CheckState == CheckState.Unchecked ? 0 : 1;
            }
            set
            {
                chk_Active.CheckState = value == -1 ? CheckState.Checked : value == 0 ? CheckState.Unchecked : CheckState.Indeterminate;
            }
        }

        #endregion

        #region Methods

        public void ClearFilter()
        {
            txt_Label.Text = "0";
            cmb_Types1.TypeId = 0;
            cmb_Articles1.ArticleId = 0;
            txt_StartFrom.Value = null;
            txt_StartTill.Value = null;
            chk_Active.CheckState = CheckState.Checked;
        }

        private DataTable GetMSDBakingData()
        {
            var dt = new DataTable();
            int labelId = 0;
            int.TryParse(txt_Label.Text.Trim(), out labelId);

            using (var sqlConn = new SqlConnection(sConnStr))
            using (var sqlComm = new SqlCommand("sp_SelectMSDBaking", sqlConn))
            using (var da = new SqlDataAdapter(sqlComm))
            {
                sqlComm.CommandType = CommandType.StoredProcedure;
                sqlComm.Parameters.AddWithValue("@labelid", labelId);
                sqlComm.Parameters.AddWithValue("@artid", cmb_Articles1.ArticleId);
                sqlComm.Parameters.AddWithValue("@typeid", cmb_Types1.TypeId);
                sqlComm.Parameters.AddWithValue("@datefrom", txt_StartFrom.Value == null ? (object)DBNull.Value : Convert.ToDateTime(txt_StartFrom.Value));
                sqlComm.Parameters.AddWithValue("@datetill", txt_StartTill.Value == null ? (object)DBNull.Value : Convert.ToDateTime(txt_StartTill.Value));
                sqlComm.Parameters.AddWithValue("@active", IsActive);

                da.Fill(dt);
            }

            return dt;
        }
        private void DatePicker_DropDown(object sender, ComponentFactory.Krypton.Toolkit.DateTimePickerDropArgs e)
        {
            var dtp = sender as Odin.CustomControls.NullableDateTimePicker;
            if (dtp != null && dtp.Value == null)
            {
                dtp.Value = DateTime.Now;
            }
        }
        private void UpdateMSDBaking(int id, int days, int hours, decimal temperature, bool allowMovement)
        {
            using (var sqlConn = new SqlConnection(sConnStr))
            using (var sqlComm = new SqlCommand("sp_UpdateMSDBaking", sqlConn))
            {
                sqlComm.CommandType = CommandType.StoredProcedure;
                sqlComm.Parameters.AddWithValue("@id", id);
                sqlComm.Parameters.AddWithValue("@days", days);
                sqlComm.Parameters.AddWithValue("@hours", hours);
                sqlComm.Parameters.AddWithValue("@temperature", temperature);
                sqlComm.Parameters.AddWithValue("@editby", Environment.UserName);
                sqlComm.Parameters.AddWithValue("@allowmovement", allowMovement);

                sqlConn.Open();
                sqlComm.ExecuteNonQuery();
            }
        }

        public void bw_List(object sender, DoWorkEventArgs e)
        {
            var data = GetMSDBakingData();

            gv_Comments.ThreadSafeCall(delegate
            {
                gv_Comments.AutoGenerateColumns = false;
                bs_Comments.DataSource = data;
                gv_Comments.DataSource = bs_Comments;
                SetCellsColor();
            });

            bn_Comments.ThreadSafeCall(delegate
            {
                bn_Comments.BindingSource = bs_Comments;
            });
        }

        public void SetCellsColor()
        {
            foreach (DataGridViewRow row in this.gv_Comments.Rows)
            {
                var expVal = row.Cells["cn_expdate"].Value;
                Color rowColor = Color.White;

                if (expVal == null || expVal == DBNull.Value)
                {
                    rowColor = Color.Yellow; // Параметры ещё не заданы
                }
                else
                {
                    DateTime expDate = Convert.ToDateTime(expVal);
                    rowColor = expDate <= DateTime.Now
                        ? Color.FromArgb(192, 255, 192) // Завершено
                        : Color.LightSkyBlue;           // В процессе
                }

                foreach (DataGridViewCell cell in row.Cells)
                    if (cell.OwningColumn.Name != "Progress") cell.Style.BackColor = rowColor;
            }
        }

        public void LoadColumns(DataGridView grid)
        {
            DAL.UserLogin = System.Environment.UserName;

            using (SqlConnection sqlConn = new SqlConnection(sConnStr))
            using (SqlCommand sqlComm = new SqlCommand("sp_SelectUserGridViewColumn", sqlConn))
            {
                sqlComm.CommandType = CommandType.StoredProcedure;
                sqlComm.Parameters.AddWithValue("@userid", DAL.UserId);
                sqlComm.Parameters.AddWithValue("@formname", this.Name);
                sqlComm.Parameters.AddWithValue("@gridname", grid.Name);

                sqlConn.Open();
                using (SqlDataReader reader = sqlComm.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        foreach (DataGridViewColumn column in grid.Columns)
                        {
                            if (column.Name == reader["columnname"].ToString())
                            {
                                column.DisplayIndex = Convert.ToInt32(reader["columnorder"]);
                                column.HeaderText = reader["columntext"].ToString();
                                column.Visible = glob_Class.NumToBool(reader["columnvisibility"].ToString());
                                column.Width = Convert.ToInt32(reader["columnwidth"]);
                            }
                        }
                    }
                }
            }
        }

        private void EditCurrentRow()
        {
            if (gv_Comments.CurrentRow == null) return;

            int id = 0;
            int labelId = 0;
            try
            {
                id = Convert.ToInt32(gv_Comments.CurrentRow.Cells["cn_cid"].Value);
                labelId = Convert.ToInt32(gv_Comments.CurrentRow.Cells["cn_labelid"].Value);
            }
            catch { }

            if (id == 0) return;

            using (var frm = new frm_EditMSDBaking())
            {
                frm.HeaderText = "MSD Baking Parameters — Label: " + labelId;

                var createdVal = gv_Comments.CurrentRow.Cells["cn_createdat"].Value;
                var expVal = gv_Comments.CurrentRow.Cells["cn_expdate"].Value;
                var tempVal = gv_Comments.CurrentRow.Cells["cn_temperature"].Value;
                var allowVal = gv_Comments.CurrentRow.Cells["cn_allowmovement"].Value;

                if (createdVal != null && createdVal != DBNull.Value && expVal != null && expVal != DBNull.Value)
                {
                    TimeSpan diff = Convert.ToDateTime(expVal) - Convert.ToDateTime(createdVal);
                    if (diff.TotalHours > 0)
                    {
                        frm.Days = diff.Days;
                        frm.Hours = diff.Hours;
                    }
                }

                if (tempVal != null && tempVal != DBNull.Value)
                {
                    frm.Temperature = Convert.ToDecimal(tempVal);
                }

                if (allowVal != null && allowVal != DBNull.Value)
                {
                    frm.AllowMovement = Convert.ToBoolean(allowVal);
                }

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    UpdateMSDBaking(id, frm.Days, frm.Hours, frm.Temperature, frm.AllowMovement);

                    if (frm.SendEmail == -1)
                    {
                        string emailaddresses = DAL.EmailAddressesByType(27);
                        MyHelper.SendMessage(
                            emailaddresses,
                            "MSD Baking Parameters for Label: " + labelId,
                            string.Format("Label: {0}\nDays: {1}\nHours: {2}\nTemperature: {3} °C", labelId, frm.Days, frm.Hours, frm.Temperature)
                        );
                    }

                    RefreshGrid();
                }
            }
        }

        private void RefreshGrid()
        {
            DataGridViewColumn oldColumn = gv_Comments.SortedColumn;
            var dir = Helper.SaveDirection(gv_Comments);

            bwStart(bw_List);

            Helper.RestoreDirection(gv_Comments, oldColumn, dir);
            SetCellsColor();
        }

        #endregion

        #region Controls

        private void frm_LaunchPassportComments_Load(object sender, EventArgs e)
        {
            KryptonDockingWorkspace w = kryptonDockingManager1.ManageWorkspace(kryptonDockableWorkspace1);
            kryptonDockingManager1.ManageControl(kryptonSplitContainer1.Panel2, w);
            kryptonDockingManager1.ManageFloating(this);

            LoadColumns(gv_Comments);
            ClearFilter();
        }

        private void kryptonDockingManager1_DockspaceAdding(object sender, DockspaceEventArgs e)
        {
            e.DockspaceControl.Size = new Size(ControlWidth, kryptonDockableWorkspace1.Height);
        }
        private void gv_Comments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || gv_Comments.CurrentRow == null) return;

            var drv = gv_Comments.CurrentRow.DataBoundItem as DataRowView;
            if (drv == null) return;

            txt_Label.Text = drv["labelid"] != DBNull.Value ? drv["labelid"].ToString() : "0";
            cmb_Articles1.ArticleId = drv["artid"] != DBNull.Value ? Convert.ToInt32(drv["artid"]) : 0;
            cmb_Types1.TypeId = drv["typeid"] != DBNull.Value ? Convert.ToInt32(drv["typeid"]) : 0;
        }
        #region Context menu comments
        private void gv_Comments_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (gv_Comments.Columns[e.ColumnIndex].Name != "Progress") return;

            e.PaintBackground(e.CellBounds, true);

            int progress = 0;
            if (e.Value != null && e.Value != DBNull.Value)
                int.TryParse(e.Value.ToString(), out progress);

            progress = Math.Max(0, Math.Min(100, progress));

            Rectangle rect = new Rectangle(
                e.CellBounds.X + 4,
                e.CellBounds.Y + 4,
                e.CellBounds.Width - 8,
                e.CellBounds.Height - 8);

            using (var bgBrush = new SolidBrush(Color.FromArgb(230, 230, 230)))
            {
                e.Graphics.FillRectangle(bgBrush, rect);
            }

            if (progress > 0)
            {
                int fillWidth = (int)(rect.Width * (progress / 100.0));
                Rectangle fillRect = new Rectangle(rect.X, rect.Y, fillWidth, rect.Height);
                Color barColor = progress >= 100
                    ? Color.FromArgb(76, 175, 80)   
                    : Color.FromArgb(66, 165, 245); 

                using (var barBrush = new SolidBrush(barColor))
                {
                    e.Graphics.FillRectangle(barBrush, fillRect);
                }
            }

            using (var borderPen = new Pen(Color.FromArgb(180, 180, 180)))
            {
                e.Graphics.DrawRectangle(borderPen, rect);
            }

            string text = progress + "%";
            TextRenderer.DrawText(
                e.Graphics,
                text,
                e.CellStyle.Font,
                e.CellBounds,
                Color.Black,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            e.Handled = true;
        }
        private void mnu_LinesC_Opening(object sender, CancelEventArgs e)
        {
            try
            {
                Point mpoint = gv_Comments.PointToClient(DataGridView.MousePosition);
                DataGridView.HitTestInfo info = gv_Comments.HitTest(mpoint.X, mpoint.Y);

                RowIndexC = info.RowIndex;
                ColumnIndexC = info.ColumnIndex;

                gv_Comments.ClearSelection();
                gv_Comments.Rows[RowIndexC].Cells[ColumnIndexC].Selected = true;
                gv_Comments.CurrentCell = gv_Comments.Rows[RowIndexC].Cells[ColumnIndexC];

                CellValueC = Convert.ToString(gv_Comments.Rows[RowIndexC].Cells[ColumnIndexC].Value);
                ColumnNameC = gv_Comments.Columns[ColumnIndexC].DataPropertyName.ToString();
            }
            catch
            {
                RowIndexC = 0;
                ColumnIndexC = 0;
            }
        }

        private void mni_FilterForC_TextChanged(object sender, EventArgs e)
        {
            try
            {
                bs_Comments.Filter = "Convert(" + ColumnNameC + " , 'System.String') like '%" + mni_FilterForC.Text + "%'";
            }
            catch { }
        }

        private void mni_SearchC_Click(object sender, EventArgs e)
        {
            frm_Find frm = new frm_Find();
            frm.grid = gv_Comments;
            frm.ColumnNumber = gv_Comments.CurrentCell.ColumnIndex;
            frm.ColumnText = gv_Comments.Columns[frm.ColumnNumber].HeaderText;
            frm.ShowDialog();
        }

        private void mni_FilterByC_Click(object sender, EventArgs e)
        {
            try
            {
                bs_Comments.Filter = String.IsNullOrEmpty(bs_Comments.Filter)
                    ? String.IsNullOrEmpty(CellValueC)
                        ? "(" + ColumnNameC + " is null OR Convert(" + ColumnNameC + ", 'System.String') = '')"
                        : "Convert(" + ColumnNameC + " , 'System.String') = '" + glob_Class.NES(CellValueC) + "'"
                    : String.IsNullOrEmpty(CellValueC)
                        ? bs_Comments.Filter + " AND (" + ColumnNameC + " is null OR Convert(" + ColumnNameC + ", 'System.String') = '')"
                        : bs_Comments.Filter + " AND Convert(" + ColumnNameC + " , 'System.String') = '" + glob_Class.NES(CellValueC) + "'";
            }
            catch { }
        }

        private void mni_FilterExcludingSelC_Click(object sender, EventArgs e)
        {
            try
            {
                bs_Comments.Filter = String.IsNullOrEmpty(bs_Comments.Filter)
                    ? "Convert(" + ColumnNameC + " , 'System.String') <> '" + CellValueC + "'"
                    : bs_Comments.Filter + " AND " + ColumnNameC + " <> '" + CellValueC + "'";
            }
            catch { }
        }

        private void mni_RemoveFilterC_Click(object sender, EventArgs e)
        {
            try
            {
                bs_Comments.RemoveFilter();
            }
            catch { }
        }

        private void mni_CopyC_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(CellValueC ?? "");
        }

        private void mni_AdminC_Click(object sender, EventArgs e)
        {
            frm_GridViewAdm frm = new frm_GridViewAdm();
            frm.HeaderText = "Select view for MSD baking list";
            frm.grid = this.gv_Comments;
            frm.formname = this.Name;
            DAL.UserLogin = System.Environment.UserName;
            frm.UserId = DAL.UserId;
            frm.FillData(frm.grid);

            if (frm.ShowDialog() == DialogResult.OK)
            {
                mMenu.CommitUserColumn(frm.UserId, frm.formname, frm.grid.Name, frm.gvList);
                LoadColumns(gv_Comments);
            }
        }

        private void btn_ExcelC_Click(object sender, EventArgs e)
        {
            ED1.DgvIntoExcel();
        }

        #endregion

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            ClearFilter();
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void btn_FloorLifeCalc_Click(object sender, EventArgs e)
        {
            using (var frm = new frm_FloorLifeCalc())
            {
                frm.ShowDialog(this);
            }
        }

        private void btn_EditCom_Click(object sender, EventArgs e)
        {
            EditCurrentRow();
        }

        private void gv_Comments_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            SetCellsColor();
        }

        private void gv_Comments_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            EditCurrentRow();
        }

        #endregion
    }
}