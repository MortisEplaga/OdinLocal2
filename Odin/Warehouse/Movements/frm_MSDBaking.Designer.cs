namespace Odin.Warehouse.Movements
{
    partial class frm_MSDBaking
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        public Main _frm_Main;
        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_MSDBaking));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.kryptonManager1 = new ComponentFactory.Krypton.Toolkit.KryptonManager(this.components);
            this.imageListSmall = new System.Windows.Forms.ImageList(this.components);
            this.miniToolStrip = new System.Windows.Forms.BindingNavigator(this.components);
            this.kryptonDockableWorkspace1 = new ComponentFactory.Krypton.Docking.KryptonDockableWorkspace();
            this.kryptonSplitContainer2 = new ComponentFactory.Krypton.Toolkit.KryptonSplitContainer();
            this.kryptonLabel5 = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.txt_Label = new Owf.Controls.NumericTetxBox();
            this.txt_StartTill = new Odin.CustomControls.NullableDateTimePicker();
            this.buttonSpecAny3 = new ComponentFactory.Krypton.Toolkit.ButtonSpecAny();
            this.txt_StartFrom = new Odin.CustomControls.NullableDateTimePicker();
            this.buttonSpecAny5 = new ComponentFactory.Krypton.Toolkit.ButtonSpecAny();
            this.chk_Active = new ComponentFactory.Krypton.Toolkit.KryptonCheckBox();
            this.kryptonLabel11 = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel8 = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel7 = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel4 = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.cmb_Types1 = new Odin.CMB_Components.Types.cmb_Types();
            this.kryptonLabel3 = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.cmb_Articles1 = new Odin.CMB_Components.Articles.cmb_Articles();
            this.kryptonHeader1 = new ComponentFactory.Krypton.Toolkit.KryptonHeader();
            this.btn_Refresh = new ComponentFactory.Krypton.Toolkit.ButtonSpecAny();
            this.btn_Clear = new ComponentFactory.Krypton.Toolkit.ButtonSpecAny();
            this.gv_Comments = new ComponentFactory.Krypton.Toolkit.KryptonDataGridView();
            this.cn_cid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cn_labelid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cn_article = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cn_artid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cn_typeid = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cn_typename = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cn_secname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cn_qty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cn_createdat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cn_expdate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Progress = new AdvancedDataGridView.DataGridViewProgressColumn();
            this.cn_temperature = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cn_editby = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cn_allowmovement = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.mnu_CLines = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mni_FilterForC = new System.Windows.Forms.ToolStripTextBox();
            this.mni_SearchC = new System.Windows.Forms.ToolStripMenuItem();
            this.mni_FilterByC = new System.Windows.Forms.ToolStripMenuItem();
            this.mni_FilterExcludingSelC = new System.Windows.Forms.ToolStripMenuItem();
            this.mni_RemoveFilterC = new System.Windows.Forms.ToolStripMenuItem();
            this.cmn_CopyC = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.mni_AdminC = new System.Windows.Forms.ToolStripMenuItem();
            this.bn_Comments = new System.Windows.Forms.BindingNavigator(this.components);
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripTextBox1 = new System.Windows.Forms.ToolStripTextBox();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton4 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.btn_EditCom = new System.Windows.Forms.ToolStripButton();
            this.btn_ExcelC = new System.Windows.Forms.ToolStripButton();
            this.btn_DeleteCom = new System.Windows.Forms.ToolStripButton();
            this.kryptonSplitContainer1 = new ComponentFactory.Krypton.Toolkit.KryptonSplitContainer();
            this.bs_Comments = new Odin.Global_Classes.SyncBindingSource();
            this.kryptonDockingManager1 = new ComponentFactory.Krypton.Docking.KryptonDockingManager();
            this.btn_FloorLifeCalc = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)(this.miniToolStrip)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonDockableWorkspace1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonSplitContainer2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonSplitContainer2.Panel1)).BeginInit();
            this.kryptonSplitContainer2.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonSplitContainer2.Panel2)).BeginInit();
            this.kryptonSplitContainer2.Panel2.SuspendLayout();
            this.kryptonSplitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_Comments)).BeginInit();
            this.mnu_CLines.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bn_Comments)).BeginInit();
            this.bn_Comments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonSplitContainer1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonSplitContainer1.Panel1)).BeginInit();
            this.kryptonSplitContainer1.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonSplitContainer1.Panel2)).BeginInit();
            this.kryptonSplitContainer1.Panel2.SuspendLayout();
            this.kryptonSplitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bs_Comments)).BeginInit();
            this.SuspendLayout();
            // 
            // kryptonManager1
            // 
            this.kryptonManager1.GlobalPaletteMode = ComponentFactory.Krypton.Toolkit.PaletteModeManager.Office2010Silver;
            // 
            // imageListSmall
            // 
            this.imageListSmall.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListSmall.ImageStream")));
            this.imageListSmall.TransparentColor = System.Drawing.Color.Transparent;
            this.imageListSmall.Images.SetKeyName(0, "document_plain.png");
            this.imageListSmall.Images.SetKeyName(1, "preferences.png");
            this.imageListSmall.Images.SetKeyName(2, "information2.png");
            // 
            // miniToolStrip
            // 
            this.miniToolStrip.AddNewItem = null;
            this.miniToolStrip.AutoSize = false;
            this.miniToolStrip.CanOverflow = false;
            this.miniToolStrip.CountItem = null;
            this.miniToolStrip.DeleteItem = null;
            this.miniToolStrip.Dock = System.Windows.Forms.DockStyle.None;
            this.miniToolStrip.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.miniToolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.miniToolStrip.Location = new System.Drawing.Point(0, 0);
            this.miniToolStrip.MoveFirstItem = null;
            this.miniToolStrip.MoveLastItem = null;
            this.miniToolStrip.MoveNextItem = null;
            this.miniToolStrip.MovePreviousItem = null;
            this.miniToolStrip.Name = "miniToolStrip";
            this.miniToolStrip.PositionItem = null;
            this.miniToolStrip.Size = new System.Drawing.Size(1369, 25);
            this.miniToolStrip.TabIndex = 4;
            // 
            // kryptonDockableWorkspace1
            // 
            this.kryptonDockableWorkspace1.AutoHiddenHost = false;
            this.kryptonDockableWorkspace1.CompactFlags = ((ComponentFactory.Krypton.Workspace.CompactFlags)(((ComponentFactory.Krypton.Workspace.CompactFlags.RemoveEmptyCells | ComponentFactory.Krypton.Workspace.CompactFlags.RemoveEmptySequences) 
            | ComponentFactory.Krypton.Workspace.CompactFlags.PromoteLeafs)));
            this.kryptonDockableWorkspace1.ContainerBackStyle = ComponentFactory.Krypton.Toolkit.PaletteBackStyle.TabHighProfile;
            this.kryptonDockableWorkspace1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonDockableWorkspace1.Location = new System.Drawing.Point(0, 0);
            this.kryptonDockableWorkspace1.Name = "kryptonDockableWorkspace1";
            // 
            // 
            // 
            this.kryptonDockableWorkspace1.Root.UniqueName = "3603EBC349EA4AA52F8724469FC85DA3";
            this.kryptonDockableWorkspace1.Root.WorkspaceControl = this.kryptonDockableWorkspace1;
            this.kryptonDockableWorkspace1.ShowMaximizeButton = false;
            this.kryptonDockableWorkspace1.Size = new System.Drawing.Size(1242, 65);
            this.kryptonDockableWorkspace1.TabIndex = 5;
            this.kryptonDockableWorkspace1.TabStop = true;
            // 
            // kryptonSplitContainer2
            // 
            this.kryptonSplitContainer2.Cursor = System.Windows.Forms.Cursors.Default;
            this.kryptonSplitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonSplitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.kryptonSplitContainer2.Location = new System.Drawing.Point(0, 0);
            this.kryptonSplitContainer2.Name = "kryptonSplitContainer2";
            // 
            // kryptonSplitContainer2.Panel1
            // 
            this.kryptonSplitContainer2.Panel1.Controls.Add(this.btn_FloorLifeCalc);
            this.kryptonSplitContainer2.Panel1.Controls.Add(this.kryptonLabel5);
            this.kryptonSplitContainer2.Panel1.Controls.Add(this.txt_Label);
            this.kryptonSplitContainer2.Panel1.Controls.Add(this.txt_StartTill);
            this.kryptonSplitContainer2.Panel1.Controls.Add(this.txt_StartFrom);
            this.kryptonSplitContainer2.Panel1.Controls.Add(this.chk_Active);
            this.kryptonSplitContainer2.Panel1.Controls.Add(this.kryptonLabel11);
            this.kryptonSplitContainer2.Panel1.Controls.Add(this.kryptonLabel8);
            this.kryptonSplitContainer2.Panel1.Controls.Add(this.kryptonLabel7);
            this.kryptonSplitContainer2.Panel1.Controls.Add(this.kryptonLabel4);
            this.kryptonSplitContainer2.Panel1.Controls.Add(this.cmb_Types1);
            this.kryptonSplitContainer2.Panel1.Controls.Add(this.kryptonLabel3);
            this.kryptonSplitContainer2.Panel1.Controls.Add(this.cmb_Articles1);
            this.kryptonSplitContainer2.Panel1.Controls.Add(this.kryptonHeader1);
            // 
            // kryptonSplitContainer2.Panel2
            // 
            this.kryptonSplitContainer2.Panel2.Controls.Add(this.gv_Comments);
            this.kryptonSplitContainer2.Panel2.Controls.Add(this.bn_Comments);
            this.kryptonSplitContainer2.SeparatorStyle = ComponentFactory.Krypton.Toolkit.SeparatorStyle.HighProfile;
            this.kryptonSplitContainer2.Size = new System.Drawing.Size(1242, 538);
            this.kryptonSplitContainer2.SplitterDistance = 313;
            this.kryptonSplitContainer2.TabIndex = 0;
            // 
            // kryptonLabel5
            // 
            this.kryptonLabel5.Location = new System.Drawing.Point(13, 57);
            this.kryptonLabel5.Name = "kryptonLabel5";
            this.kryptonLabel5.Size = new System.Drawing.Size(42, 20);
            this.kryptonLabel5.TabIndex = 237;
            this.kryptonLabel5.Values.Text = "Label:";
            // 
            // txt_Label
            // 
            this.txt_Label.AllowDecimalSeparator = false;
            this.txt_Label.AllowSpace = false;
            this.txt_Label.Location = new System.Drawing.Point(96, 57);
            this.txt_Label.Name = "txt_Label";
            this.txt_Label.Size = new System.Drawing.Size(100, 23);
            this.txt_Label.TabIndex = 236;
            this.txt_Label.Text = "0";
            // 
            // txt_StartTill
            // 
            this.txt_StartTill.ButtonSpecs.AddRange(new ComponentFactory.Krypton.Toolkit.ButtonSpecAny[] {
            this.buttonSpecAny3});
            this.txt_StartTill.CalendarShowWeekNumbers = true;
            this.txt_StartTill.CustomFormat = null;
            this.txt_StartTill.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txt_StartTill.Location = new System.Drawing.Point(199, 190);
            this.txt_StartTill.Name = "txt_StartTill";
            this.txt_StartTill.NullValue = " ";
            this.txt_StartTill.Size = new System.Drawing.Size(105, 21);
            this.txt_StartTill.TabIndex = 235;
            // 
            // buttonSpecAny3
            // 
            this.buttonSpecAny3.Type = ComponentFactory.Krypton.Toolkit.PaletteButtonSpecStyle.Context;
            this.buttonSpecAny3.UniqueName = "E61697DA9D484B901DB9E49E0F0EE20E";
            // 
            // txt_StartFrom
            // 
            this.txt_StartFrom.ButtonSpecs.AddRange(new ComponentFactory.Krypton.Toolkit.ButtonSpecAny[] {
            this.buttonSpecAny5});
            this.txt_StartFrom.CalendarShowWeekNumbers = true;
            this.txt_StartFrom.CustomFormat = null;
            this.txt_StartFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txt_StartFrom.Location = new System.Drawing.Point(63, 190);
            this.txt_StartFrom.Name = "txt_StartFrom";
            this.txt_StartFrom.NullValue = " ";
            this.txt_StartFrom.Size = new System.Drawing.Size(105, 21);
            this.txt_StartFrom.TabIndex = 234;
            // 
            // buttonSpecAny5
            // 
            this.buttonSpecAny5.Type = ComponentFactory.Krypton.Toolkit.PaletteButtonSpecStyle.Context;
            this.buttonSpecAny5.UniqueName = "E61697DA9D484B901DB9E49E0F0EE20E";
            // 
            // chk_Active
            // 
            this.chk_Active.Checked = true;
            this.chk_Active.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chk_Active.Location = new System.Drawing.Point(202, 60);
            this.chk_Active.Name = "chk_Active";
            this.chk_Active.Size = new System.Drawing.Size(57, 20);
            this.chk_Active.TabIndex = 233;
            this.chk_Active.ThreeState = true;
            this.chk_Active.Values.Text = "Active";
            // 
            // kryptonLabel11
            // 
            this.kryptonLabel11.Location = new System.Drawing.Point(170, 189);
            this.kryptonLabel11.Name = "kryptonLabel11";
            this.kryptonLabel11.Size = new System.Drawing.Size(26, 20);
            this.kryptonLabel11.TabIndex = 226;
            this.kryptonLabel11.Values.Text = "till:";
            // 
            // kryptonLabel8
            // 
            this.kryptonLabel8.Location = new System.Drawing.Point(16, 190);
            this.kryptonLabel8.Name = "kryptonLabel8";
            this.kryptonLabel8.Size = new System.Drawing.Size(41, 20);
            this.kryptonLabel8.TabIndex = 225;
            this.kryptonLabel8.Values.Text = "From:";
            // 
            // kryptonLabel7
            // 
            this.kryptonLabel7.Location = new System.Drawing.Point(15, 164);
            this.kryptonLabel7.Name = "kryptonLabel7";
            this.kryptonLabel7.Size = new System.Drawing.Size(117, 20);
            this.kryptonLabel7.TabIndex = 223;
            this.kryptonLabel7.Values.Text = "Start of production:";
            // 
            // kryptonLabel4
            // 
            this.kryptonLabel4.Location = new System.Drawing.Point(16, 138);
            this.kryptonLabel4.Name = "kryptonLabel4";
            this.kryptonLabel4.Size = new System.Drawing.Size(39, 20);
            this.kryptonLabel4.TabIndex = 220;
            this.kryptonLabel4.Values.Text = "Type:";
            // 
            // cmb_Types1
            // 
            this.cmb_Types1.Location = new System.Drawing.Point(66, 138);
            this.cmb_Types1.Name = "cmb_Types1";
            this.cmb_Types1.Path = "";
            this.cmb_Types1.SelectedNode = null;
            this.cmb_Types1.Size = new System.Drawing.Size(233, 20);
            this.cmb_Types1.TabIndex = 218;
            this.cmb_Types1.Type = "";
            this.cmb_Types1.TypeId = 0;
            this.cmb_Types1.TypeIDs = ((System.Collections.Generic.List<int>)(resources.GetObject("cmb_Types1.TypeIDs")));
            this.cmb_Types1.TypeLat = "";
            // 
            // kryptonLabel3
            // 
            this.kryptonLabel3.Location = new System.Drawing.Point(13, 83);
            this.kryptonLabel3.Name = "kryptonLabel3";
            this.kryptonLabel3.Size = new System.Drawing.Size(48, 20);
            this.kryptonLabel3.TabIndex = 217;
            this.kryptonLabel3.Values.Text = "Article:";
            // 
            // cmb_Articles1
            // 
            this.cmb_Articles1.Article = "";
            this.cmb_Articles1.ArticleId = 0;
            this.cmb_Articles1.ArticleIdRec = 0;
            this.cmb_Articles1.ArtType = null;
            this.cmb_Articles1.BOMState = 0;
            this.cmb_Articles1.CertState = "";
            this.cmb_Articles1.Comments = null;
            this.cmb_Articles1.CustCode = null;
            this.cmb_Articles1.CustCodeId = 0;
            this.cmb_Articles1.Department = null;
            this.cmb_Articles1.DeptId = 0;
            this.cmb_Articles1.Description = null;
            this.cmb_Articles1.IsActive = -1;
            this.cmb_Articles1.IsPF = 0;
            this.cmb_Articles1.Location = new System.Drawing.Point(15, 106);
            this.cmb_Articles1.Manufacturer = "";
            this.cmb_Articles1.Margin = new System.Windows.Forms.Padding(0);
            this.cmb_Articles1.Name = "cmb_Articles1";
            this.cmb_Articles1.Project = null;
            this.cmb_Articles1.ProjectId = 0;
            this.cmb_Articles1.QtyAvail = 0D;
            this.cmb_Articles1.QtyConsStock = 0D;
            this.cmb_Articles1.RMId = 0;
            this.cmb_Articles1.SecName = null;
            this.cmb_Articles1.Size = new System.Drawing.Size(284, 20);
            this.cmb_Articles1.SMTType = 0;
            this.cmb_Articles1.SpoilConst = 0D;
            this.cmb_Articles1.Stage = "";
            this.cmb_Articles1.StageID = 0;
            this.cmb_Articles1.TabIndex = 216;
            this.cmb_Articles1.TypeId = 0;
            this.cmb_Articles1.Unit = null;
            this.cmb_Articles1.UnitId = 0;
            this.cmb_Articles1.Weight = 0D;
            // 
            // kryptonHeader1
            // 
            this.kryptonHeader1.ButtonSpecs.AddRange(new ComponentFactory.Krypton.Toolkit.ButtonSpecAny[] {
            this.btn_Refresh,
            this.btn_Clear});
            this.kryptonHeader1.Dock = System.Windows.Forms.DockStyle.Top;
            this.kryptonHeader1.Location = new System.Drawing.Point(0, 0);
            this.kryptonHeader1.Name = "kryptonHeader1";
            this.kryptonHeader1.Size = new System.Drawing.Size(313, 42);
            this.kryptonHeader1.TabIndex = 2;
            this.kryptonHeader1.Values.Description = "";
            this.kryptonHeader1.Values.Heading = "Filter";
            this.kryptonHeader1.Values.Image = global::Odin.Global_Resourses.Filter;
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.Image = global::Odin.Global_Resourses.reload_4545;
            this.btn_Refresh.UniqueName = "B6748632D5384B24EEB0EB4621A7108D";
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // btn_Clear
            // 
            this.btn_Clear.Image = global::Odin.Global_Resourses.clear;
            this.btn_Clear.UniqueName = "3502D2542D5C42F0078623FF0A695273";
            this.btn_Clear.Click += new System.EventHandler(this.btn_Clear_Click);
            // 
            // gv_Comments
            // 
            this.gv_Comments.AllowUserToAddRows = false;
            this.gv_Comments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gv_Comments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.cn_cid,
            this.cn_labelid,
            this.cn_article,
            this.cn_artid,
            this.cn_typeid,
            this.cn_typename,
            this.cn_secname,
            this.cn_qty,
            this.cn_createdat,
            this.cn_expdate,
            this.Progress,
            this.cn_temperature,
            this.cn_editby,
            this.cn_allowmovement});
            this.gv_Comments.ContextMenuStrip = this.mnu_CLines;
            this.gv_Comments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gv_Comments.Location = new System.Drawing.Point(0, 0);
            this.gv_Comments.Name = "gv_Comments";
            this.gv_Comments.RowHeadersWidth = 25;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gv_Comments.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.gv_Comments.Size = new System.Drawing.Size(924, 513);
            this.gv_Comments.TabIndex = 6;
            this.gv_Comments.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gv_Comments_CellDoubleClick);
            this.gv_Comments.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.gv_Comments_ColumnHeaderMouseClick);
            // 
            // cn_cid
            // 
            this.cn_cid.DataPropertyName = "id";
            this.cn_cid.HeaderText = "id";
            this.cn_cid.Name = "cn_cid";
            this.cn_cid.Visible = false;
            // 
            // cn_labelid
            // 
            this.cn_labelid.DataPropertyName = "labelid";
            this.cn_labelid.FillWeight = 350F;
            this.cn_labelid.HeaderText = "Label";
            this.cn_labelid.Name = "cn_labelid";
            this.cn_labelid.Width = 350;
            // 
            // cn_article
            // 
            this.cn_article.DataPropertyName = "article";
            this.cn_article.HeaderText = "Article";
            this.cn_article.Name = "cn_article";
            // 
            // cn_artid
            // 
            this.cn_artid.DataPropertyName = "artid";
            this.cn_artid.HeaderText = "Artid";
            this.cn_artid.Name = "cn_artid";
            // 
            // cn_typeid
            // 
            this.cn_typeid.DataPropertyName = "typeid";
            this.cn_typeid.HeaderText = "Type id";
            this.cn_typeid.Name = "cn_typeid";
            // 
            // cn_typename
            // 
            this.cn_typename.DataPropertyName = "typename";
            this.cn_typename.HeaderText = "Type";
            this.cn_typename.Name = "cn_typename";
            // 
            // cn_secname
            // 
            this.cn_secname.DataPropertyName = "secname";
            this.cn_secname.HeaderText = "Sec. Name";
            this.cn_secname.Name = "cn_secname";
            // 
            // cn_qty
            // 
            this.cn_qty.DataPropertyName = "qty";
            this.cn_qty.FillWeight = 250F;
            this.cn_qty.HeaderText = "Qty";
            this.cn_qty.Name = "cn_qty";
            this.cn_qty.Width = 250;
            // 
            // cn_createdat
            // 
            this.cn_createdat.DataPropertyName = "createdat";
            this.cn_createdat.HeaderText = "Created at";
            this.cn_createdat.Name = "cn_createdat";
            this.cn_createdat.Visible = false;
            // 
            // cn_expdate
            // 
            this.cn_expdate.DataPropertyName = "expdate";
            this.cn_expdate.HeaderText = "Exp. date";
            this.cn_expdate.Name = "cn_expdate";
            // 
            // Progress
            // 
            this.Progress.DataPropertyName = "progress";
            this.Progress.HeaderText = "Progress";
            this.Progress.Name = "Progress";
            this.Progress.ProgressBarBackColor = System.Drawing.Color.Empty;
            this.Progress.ProgressBarColor = System.Drawing.Color.Empty;
            // 
            // cn_temperature
            // 
            this.cn_temperature.DataPropertyName = "temperature";
            this.cn_temperature.FillWeight = 90F;
            this.cn_temperature.HeaderText = "Temperature, °C";
            this.cn_temperature.Name = "cn_temperature";
            this.cn_temperature.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.cn_temperature.Width = 90;
            // 
            // cn_editby
            // 
            this.cn_editby.DataPropertyName = "editby";
            this.cn_editby.HeaderText = "Edited by";
            this.cn_editby.Name = "cn_editby";
            // 
            // cn_allowmovement
            // 
            this.cn_allowmovement.DataPropertyName = "AllowMovement";
            this.cn_allowmovement.FillWeight = 90F;
            this.cn_allowmovement.HeaderText = "Allow movement";
            this.cn_allowmovement.Name = "cn_allowmovement";
            this.cn_allowmovement.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.cn_allowmovement.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.cn_allowmovement.Width = 90;
            // 
            // mnu_CLines
            // 
            this.mnu_CLines.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.mnu_CLines.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mni_FilterForC,
            this.mni_SearchC,
            this.mni_FilterByC,
            this.mni_FilterExcludingSelC,
            this.mni_RemoveFilterC,
            this.cmn_CopyC,
            this.toolStripSeparator5,
            this.mni_AdminC});
            this.mnu_CLines.Name = "mnu_Requests";
            this.mnu_CLines.Size = new System.Drawing.Size(211, 167);
            this.mnu_CLines.Opening += new System.ComponentModel.CancelEventHandler(this.mnu_LinesC_Opening);
            // 
            // mni_FilterForC
            // 
            this.mni_FilterForC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mni_FilterForC.Name = "mni_FilterForC";
            this.mni_FilterForC.Size = new System.Drawing.Size(150, 23);
            this.mni_FilterForC.TextChanged += new System.EventHandler(this.mni_FilterForC_TextChanged);
            // 
            // mni_SearchC
            // 
            this.mni_SearchC.Image = global::Odin.Global_Resourses.binoculars_8090;
            this.mni_SearchC.Name = "mni_SearchC";
            this.mni_SearchC.Size = new System.Drawing.Size(210, 22);
            this.mni_SearchC.Text = "Search for record";
            this.mni_SearchC.Click += new System.EventHandler(this.mni_SearchC_Click);
            // 
            // mni_FilterByC
            // 
            this.mni_FilterByC.Image = global::Odin.Global_Resourses.FilterBySel;
            this.mni_FilterByC.Name = "mni_FilterByC";
            this.mni_FilterByC.Size = new System.Drawing.Size(210, 22);
            this.mni_FilterByC.Text = "Filter by selection";
            this.mni_FilterByC.Click += new System.EventHandler(this.mni_FilterByC_Click);
            // 
            // mni_FilterExcludingSelC
            // 
            this.mni_FilterExcludingSelC.Image = global::Odin.Global_Resourses.scissors_3838;
            this.mni_FilterExcludingSelC.Name = "mni_FilterExcludingSelC";
            this.mni_FilterExcludingSelC.Size = new System.Drawing.Size(210, 22);
            this.mni_FilterExcludingSelC.Text = "Filter excluding selection";
            this.mni_FilterExcludingSelC.Click += new System.EventHandler(this.mni_FilterExcludingSelC_Click);
            // 
            // mni_RemoveFilterC
            // 
            this.mni_RemoveFilterC.Image = global::Odin.Global_Resourses.RemoveFilter;
            this.mni_RemoveFilterC.Name = "mni_RemoveFilterC";
            this.mni_RemoveFilterC.Size = new System.Drawing.Size(210, 22);
            this.mni_RemoveFilterC.Text = "Remove filter";
            this.mni_RemoveFilterC.Click += new System.EventHandler(this.mni_RemoveFilterC_Click);
            // 
            // cmn_CopyC
            // 
            this.cmn_CopyC.Image = global::Odin.Global_Resourses.Copy_16x16;
            this.cmn_CopyC.Name = "cmn_CopyC";
            this.cmn_CopyC.Size = new System.Drawing.Size(210, 22);
            this.cmn_CopyC.Text = "Copy";
            this.cmn_CopyC.Click += new System.EventHandler(this.mni_CopyC_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(207, 6);
            // 
            // mni_AdminC
            // 
            this.mni_AdminC.Image = global::Odin.Global_Resourses.Settings_24x24;
            this.mni_AdminC.Name = "mni_AdminC";
            this.mni_AdminC.Size = new System.Drawing.Size(210, 22);
            this.mni_AdminC.Text = "List settings";
            this.mni_AdminC.Click += new System.EventHandler(this.mni_AdminC_Click);
            // 
            // bn_Comments
            // 
            this.bn_Comments.AddNewItem = null;
            this.bn_Comments.CountItem = this.toolStripLabel1;
            this.bn_Comments.DeleteItem = null;
            this.bn_Comments.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bn_Comments.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bn_Comments.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton1,
            this.toolStripButton2,
            this.toolStripSeparator1,
            this.toolStripTextBox1,
            this.toolStripLabel1,
            this.toolStripSeparator3,
            this.toolStripButton3,
            this.toolStripButton4,
            this.toolStripSeparator4,
            this.btn_EditCom,
            this.btn_ExcelC,
            this.btn_DeleteCom});
            this.bn_Comments.Location = new System.Drawing.Point(0, 513);
            this.bn_Comments.MoveFirstItem = this.toolStripButton1;
            this.bn_Comments.MoveLastItem = this.toolStripButton4;
            this.bn_Comments.MoveNextItem = this.toolStripButton3;
            this.bn_Comments.MovePreviousItem = this.toolStripButton2;
            this.bn_Comments.Name = "bn_Comments";
            this.bn_Comments.PositionItem = this.toolStripTextBox1;
            this.bn_Comments.Size = new System.Drawing.Size(924, 25);
            this.bn_Comments.TabIndex = 5;
            this.bn_Comments.Text = "bindingNavigator1";
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(35, 22);
            this.toolStripLabel1.Text = "of {0}";
            this.toolStripLabel1.ToolTipText = "Total number of items";
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.RightToLeftAutoMirrorImage = true;
            this.toolStripButton1.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton1.Text = "Move first";
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton2.Image")));
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.RightToLeftAutoMirrorImage = true;
            this.toolStripButton2.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton2.Text = "Move previous";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripTextBox1
            // 
            this.toolStripTextBox1.AccessibleName = "Position";
            this.toolStripTextBox1.AutoSize = false;
            this.toolStripTextBox1.Name = "toolStripTextBox1";
            this.toolStripTextBox1.Size = new System.Drawing.Size(50, 23);
            this.toolStripTextBox1.Text = "0";
            this.toolStripTextBox1.ToolTipText = "Current position";
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripButton3
            // 
            this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton3.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton3.Image")));
            this.toolStripButton3.Name = "toolStripButton3";
            this.toolStripButton3.RightToLeftAutoMirrorImage = true;
            this.toolStripButton3.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton3.Text = "Move next";
            // 
            // toolStripButton4
            // 
            this.toolStripButton4.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton4.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton4.Image")));
            this.toolStripButton4.Name = "toolStripButton4";
            this.toolStripButton4.RightToLeftAutoMirrorImage = true;
            this.toolStripButton4.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton4.Text = "Move last";
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 25);
            // 
            // btn_EditCom
            // 
            this.btn_EditCom.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btn_EditCom.Image = global::Odin.Global_Resourses.edit;
            this.btn_EditCom.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btn_EditCom.Name = "btn_EditCom";
            this.btn_EditCom.Size = new System.Drawing.Size(23, 22);
            this.btn_EditCom.Text = "Edit MSD Baking";
            this.btn_EditCom.Click += new System.EventHandler(this.btn_EditCom_Click);
            // 
            // btn_ExcelC
            // 
            this.btn_ExcelC.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btn_ExcelC.Image = global::Odin.Global_Resourses.ExcelSpreadsheetSmall1;
            this.btn_ExcelC.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btn_ExcelC.Name = "btn_ExcelC";
            this.btn_ExcelC.Size = new System.Drawing.Size(23, 22);
            this.btn_ExcelC.Text = "Export into excel";
            this.btn_ExcelC.Click += new System.EventHandler(this.btn_ExcelC_Click);
            // 
            // btn_DeleteCom
            // 
            this.btn_DeleteCom.Name = "btn_DeleteCom";
            this.btn_DeleteCom.Size = new System.Drawing.Size(23, 22);
            // 
            // kryptonSplitContainer1
            // 
            this.kryptonSplitContainer1.Cursor = System.Windows.Forms.Cursors.Default;
            this.kryptonSplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonSplitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.kryptonSplitContainer1.Location = new System.Drawing.Point(0, 0);
            this.kryptonSplitContainer1.Name = "kryptonSplitContainer1";
            this.kryptonSplitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // kryptonSplitContainer1.Panel1
            // 
            this.kryptonSplitContainer1.Panel1.Controls.Add(this.kryptonSplitContainer2);
            // 
            // kryptonSplitContainer1.Panel2
            // 
            this.kryptonSplitContainer1.Panel2.Controls.Add(this.kryptonDockableWorkspace1);
            this.kryptonSplitContainer1.SeparatorStyle = ComponentFactory.Krypton.Toolkit.SeparatorStyle.HighInternalProfile;
            this.kryptonSplitContainer1.Size = new System.Drawing.Size(1242, 608);
            this.kryptonSplitContainer1.SplitterDistance = 538;
            this.kryptonSplitContainer1.TabIndex = 10;
            // 
            // kryptonDockingManager1
            // 
            this.kryptonDockingManager1.DefaultCloseRequest = ComponentFactory.Krypton.Docking.DockingCloseRequest.RemovePageAndDispose;
            this.kryptonDockingManager1.DockspaceAdding += new System.EventHandler<ComponentFactory.Krypton.Docking.DockspaceEventArgs>(this.kryptonDockingManager1_DockspaceAdding);
            // 
            // btn_FloorLifeCalc
            // 
            this.btn_FloorLifeCalc.ButtonStyle = ComponentFactory.Krypton.Toolkit.ButtonStyle.LowProfile;
            this.btn_FloorLifeCalc.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btn_FloorLifeCalc.Location = new System.Drawing.Point(260, 57);
            this.btn_FloorLifeCalc.Name = "btn_FloorLifeCalc";
            this.btn_FloorLifeCalc.PaletteMode = ComponentFactory.Krypton.Toolkit.PaletteMode.Office2010Silver;
            this.btn_FloorLifeCalc.Size = new System.Drawing.Size(39, 38);
            this.btn_FloorLifeCalc.TabIndex = 238;
            this.btn_FloorLifeCalc.Values.Image = global::Odin.Global_Resourses.timespan;
            this.btn_FloorLifeCalc.Values.Text = "";
            this.btn_FloorLifeCalc.Click += new System.EventHandler(this.btn_FloorLifeCalc_Click);
            // 
            // frm_MSDBaking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1242, 608);
            this.Controls.Add(this.kryptonSplitContainer1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frm_MSDBaking";
            this.PaletteMode = ComponentFactory.Krypton.Toolkit.PaletteMode.Office2010Silver;
            this.TabText = "MSD Baking";
            this.Text = "MSD Baking";
            this.Load += new System.EventHandler(this.frm_LaunchPassportComments_Load);
            ((System.ComponentModel.ISupportInitialize)(this.miniToolStrip)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonDockableWorkspace1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonSplitContainer2.Panel1)).EndInit();
            this.kryptonSplitContainer2.Panel1.ResumeLayout(false);
            this.kryptonSplitContainer2.Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonSplitContainer2.Panel2)).EndInit();
            this.kryptonSplitContainer2.Panel2.ResumeLayout(false);
            this.kryptonSplitContainer2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonSplitContainer2)).EndInit();
            this.kryptonSplitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gv_Comments)).EndInit();
            this.mnu_CLines.ResumeLayout(false);
            this.mnu_CLines.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bn_Comments)).EndInit();
            this.bn_Comments.ResumeLayout(false);
            this.bn_Comments.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonSplitContainer1.Panel1)).EndInit();
            this.kryptonSplitContainer1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonSplitContainer1.Panel2)).EndInit();
            this.kryptonSplitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonSplitContainer1)).EndInit();
            this.kryptonSplitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bs_Comments)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private ComponentFactory.Krypton.Toolkit.KryptonManager kryptonManager1;
        private System.Windows.Forms.ImageList imageListSmall;
        private System.Windows.Forms.BindingNavigator miniToolStrip;
        private ComponentFactory.Krypton.Docking.KryptonDockableWorkspace kryptonDockableWorkspace1;
        private ComponentFactory.Krypton.Toolkit.KryptonSplitContainer kryptonSplitContainer2;
        private CustomControls.NullableDateTimePicker txt_StartTill;
        private ComponentFactory.Krypton.Toolkit.ButtonSpecAny buttonSpecAny3;
        private CustomControls.NullableDateTimePicker txt_StartFrom;
        private ComponentFactory.Krypton.Toolkit.ButtonSpecAny buttonSpecAny5;
        private ComponentFactory.Krypton.Toolkit.KryptonCheckBox chk_Active;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel kryptonLabel11;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel kryptonLabel8;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel kryptonLabel7;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel kryptonLabel4;
        private CMB_Components.Types.cmb_Types cmb_Types1;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel kryptonLabel3;
        private CMB_Components.Articles.cmb_Articles cmb_Articles1;
        private ComponentFactory.Krypton.Toolkit.KryptonHeader kryptonHeader1;
        private ComponentFactory.Krypton.Toolkit.ButtonSpecAny btn_Refresh;
        private ComponentFactory.Krypton.Toolkit.ButtonSpecAny btn_Clear;
        private ComponentFactory.Krypton.Toolkit.KryptonDataGridView gv_Comments;
        private System.Windows.Forms.ContextMenuStrip mnu_CLines;
        private System.Windows.Forms.ToolStripTextBox mni_FilterForC;
        private System.Windows.Forms.ToolStripMenuItem mni_SearchC;
        private System.Windows.Forms.ToolStripMenuItem mni_FilterByC;
        private System.Windows.Forms.ToolStripMenuItem mni_FilterExcludingSelC;
        private System.Windows.Forms.ToolStripMenuItem mni_RemoveFilterC;
        private System.Windows.Forms.ToolStripMenuItem cmn_CopyC;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem mni_AdminC;
        private System.Windows.Forms.BindingNavigator bn_Comments;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripButton toolStripButton2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripTextBox toolStripTextBox1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton toolStripButton3;
        private System.Windows.Forms.ToolStripButton toolStripButton4;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton btn_EditCom;
        private System.Windows.Forms.ToolStripButton btn_DeleteCom;
        private System.Windows.Forms.ToolStripButton btn_ExcelC;
        private ComponentFactory.Krypton.Toolkit.KryptonSplitContainer kryptonSplitContainer1;
        private Global_Classes.SyncBindingSource bs_Comments;
        private ComponentFactory.Krypton.Docking.KryptonDockingManager kryptonDockingManager1;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel kryptonLabel5;
        private Owf.Controls.NumericTetxBox txt_Label;
        private System.Windows.Forms.DataGridViewTextBoxColumn cn_cid;
        private System.Windows.Forms.DataGridViewTextBoxColumn cn_labelid;
        private System.Windows.Forms.DataGridViewTextBoxColumn cn_article;
        private System.Windows.Forms.DataGridViewTextBoxColumn cn_artid;
        private System.Windows.Forms.DataGridViewTextBoxColumn cn_typeid;
        private System.Windows.Forms.DataGridViewTextBoxColumn cn_typename;
        private System.Windows.Forms.DataGridViewTextBoxColumn cn_secname;
        private System.Windows.Forms.DataGridViewTextBoxColumn cn_qty;
        private System.Windows.Forms.DataGridViewTextBoxColumn cn_createdat;
        private System.Windows.Forms.DataGridViewTextBoxColumn cn_expdate;
        private AdvancedDataGridView.DataGridViewProgressColumn Progress;
        private System.Windows.Forms.DataGridViewTextBoxColumn cn_temperature;
        private System.Windows.Forms.DataGridViewTextBoxColumn cn_editby;
        private System.Windows.Forms.DataGridViewCheckBoxColumn cn_allowmovement;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_FloorLifeCalc;
    }
}