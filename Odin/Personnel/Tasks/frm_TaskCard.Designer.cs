namespace Odin.Personnel.Tasks
{
    partial class frm_TaskCard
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pn_Header = new ComponentFactory.Krypton.Toolkit.KryptonPanel();
            this.lbl_Number = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.lbl_Status = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.lbl_Priority = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.lbl_Due = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.btn_Refresh = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.txt_Subject = new ComponentFactory.Krypton.Toolkit.KryptonTextBox();
            this.txt_Description = new ComponentFactory.Krypton.Toolkit.KryptonTextBox();
            this.lbl_Author = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.lbl_Controller = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.lbl_Assignees = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.split = new ComponentFactory.Krypton.Toolkit.KryptonSplitContainer();
            this.gv_Stages = new ComponentFactory.Krypton.Toolkit.KryptonDataGridView();
            this.lbl_StagesHint = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.pn_StageActions = new ComponentFactory.Krypton.Toolkit.KryptonPanel();
            this.btn_Start = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.btn_Submit = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.btn_Approve = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.btn_Return = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.lbl_NewStage = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.txt_StageName = new ComponentFactory.Krypton.Toolkit.KryptonTextBox();
            this.cmb_StageAssignee = new ComponentFactory.Krypton.Toolkit.KryptonComboBox();
            this.lbl_StageDue = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.dt_StageDue = new Odin.CustomControls.NullableDateTimePicker();
            this.btn_AddStage = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.btn_DelStage = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.gv_Comments = new ComponentFactory.Krypton.Toolkit.KryptonDataGridView();
            this.lbl_FeedHint = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.pn_Comment = new ComponentFactory.Krypton.Toolkit.KryptonPanel();
            this.txt_Comment = new ComponentFactory.Krypton.Toolkit.KryptonTextBox();
            this.btn_AddComment = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.btn_EditComment = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.pn_Footer = new ComponentFactory.Krypton.Toolkit.KryptonPanel();
            this.btn_CancelTask = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.btn_Edit = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.btn_Close = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)(this.pn_Header)).BeginInit();
            this.pn_Header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.split)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.split.Panel1)).BeginInit();
            this.split.Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.split.Panel2)).BeginInit();
            this.split.Panel2.SuspendLayout();
            this.split.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_Stages)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pn_StageActions)).BeginInit();
            this.pn_StageActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_Comments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pn_Comment)).BeginInit();
            this.pn_Comment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pn_Footer)).BeginInit();
            this.pn_Footer.SuspendLayout();
            this.SuspendLayout();
            // 
            // pn_Header
            // 
            this.pn_Header.Controls.Add(this.lbl_Number);
            this.pn_Header.Controls.Add(this.lbl_Status);
            this.pn_Header.Controls.Add(this.lbl_Priority);
            this.pn_Header.Controls.Add(this.lbl_Due);
            this.pn_Header.Controls.Add(this.btn_Refresh);
            this.pn_Header.Controls.Add(this.txt_Subject);
            this.pn_Header.Controls.Add(this.txt_Description);
            this.pn_Header.Controls.Add(this.lbl_Author);
            this.pn_Header.Controls.Add(this.lbl_Controller);
            this.pn_Header.Controls.Add(this.lbl_Assignees);
            this.pn_Header.Dock = System.Windows.Forms.DockStyle.Top;
            this.pn_Header.Location = new System.Drawing.Point(0, 0);
            this.pn_Header.Name = "pn_Header";
            this.pn_Header.PanelBackStyle = ComponentFactory.Krypton.Toolkit.PaletteBackStyle.HeaderPrimary;
            this.pn_Header.Size = new System.Drawing.Size(1060, 186);
            this.pn_Header.TabIndex = 0;
            // 
            // lbl_Number
            // 
            this.lbl_Number.LabelStyle = ComponentFactory.Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lbl_Number.Location = new System.Drawing.Point(12, 12);
            this.lbl_Number.Name = "lbl_Number";
            this.lbl_Number.Size = new System.Drawing.Size(60, 20);
            this.lbl_Number.TabIndex = 0;
            this.lbl_Number.Values.Text = "";
            // 
            // lbl_Status
            // 
            this.lbl_Status.Location = new System.Drawing.Point(140, 12);
            this.lbl_Status.Name = "lbl_Status";
            this.lbl_Status.Size = new System.Drawing.Size(60, 20);
            this.lbl_Status.TabIndex = 1;
            this.lbl_Status.Values.Text = "";
            // 
            // lbl_Priority
            // 
            this.lbl_Priority.Location = new System.Drawing.Point(330, 12);
            this.lbl_Priority.Name = "lbl_Priority";
            this.lbl_Priority.Size = new System.Drawing.Size(60, 20);
            this.lbl_Priority.TabIndex = 2;
            this.lbl_Priority.Values.Text = "";
            // 
            // lbl_Due
            // 
            this.lbl_Due.Location = new System.Drawing.Point(470, 12);
            this.lbl_Due.Name = "lbl_Due";
            this.lbl_Due.Size = new System.Drawing.Size(60, 20);
            this.lbl_Due.TabIndex = 3;
            this.lbl_Due.Values.Text = "";
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Refresh.Location = new System.Drawing.Point(952, 8);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(96, 30);
            this.btn_Refresh.TabIndex = 4;
            this.btn_Refresh.Values.Text = "Refresh";
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // txt_Subject
            // 
            this.txt_Subject.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_Subject.Location = new System.Drawing.Point(12, 42);
            this.txt_Subject.Name = "txt_Subject";
            this.txt_Subject.ReadOnly = true;
            this.txt_Subject.Size = new System.Drawing.Size(1036, 23);
            this.txt_Subject.TabIndex = 5;
            // 
            // txt_Description
            // 
            this.txt_Description.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_Description.Location = new System.Drawing.Point(12, 72);
            this.txt_Description.Multiline = true;
            this.txt_Description.Name = "txt_Description";
            this.txt_Description.ReadOnly = true;
            this.txt_Description.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt_Description.Size = new System.Drawing.Size(1036, 80);
            this.txt_Description.TabIndex = 6;
            // 
            // lbl_Author
            // 
            this.lbl_Author.Location = new System.Drawing.Point(12, 158);
            this.lbl_Author.Name = "lbl_Author";
            this.lbl_Author.Size = new System.Drawing.Size(60, 20);
            this.lbl_Author.TabIndex = 6;
            this.lbl_Author.Values.Text = "";
            // 
            // lbl_Controller
            // 
            this.lbl_Controller.Location = new System.Drawing.Point(260, 158);
            this.lbl_Controller.Name = "lbl_Controller";
            this.lbl_Controller.Size = new System.Drawing.Size(60, 20);
            this.lbl_Controller.TabIndex = 7;
            this.lbl_Controller.Values.Text = "";
            // 
            // lbl_Assignees
            // 
            this.lbl_Assignees.AutoSize = false;
            this.lbl_Assignees.Location = new System.Drawing.Point(520, 158);
            this.lbl_Assignees.Name = "lbl_Assignees";
            this.lbl_Assignees.Size = new System.Drawing.Size(528, 20);
            this.lbl_Assignees.TabIndex = 8;
            this.lbl_Assignees.Values.Text = "";
            // 
            // split
            // 
            this.split.Dock = System.Windows.Forms.DockStyle.Fill;
            this.split.Location = new System.Drawing.Point(0, 104);
            this.split.Name = "split";
            this.split.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // split.Panel1
            // 
            this.split.Panel1.Controls.Add(this.gv_Stages);
            this.split.Panel1.Controls.Add(this.lbl_StagesHint);
            this.split.Panel1.Controls.Add(this.pn_StageActions);
            this.split.Panel1MinSize = 150;
            // 
            // split.Panel2
            // 
            this.split.Panel2.Controls.Add(this.gv_Comments);
            this.split.Panel2.Controls.Add(this.lbl_FeedHint);
            this.split.Panel2.Controls.Add(this.pn_Comment);
            this.split.Panel2MinSize = 150;
            this.split.Size = new System.Drawing.Size(1060, 556);
            this.split.SplitterDistance = 326;
            this.split.SplitterWidth = 5;
            this.split.TabIndex = 1;
            // 
            // gv_Stages
            // 
            this.gv_Stages.AllowUserToAddRows = false;
            this.gv_Stages.AllowUserToDeleteRows = false;
            this.gv_Stages.AllowUserToResizeRows = false;
            this.gv_Stages.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gv_Stages.AutoGenerateColumns = false;
            this.gv_Stages.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gv_Stages.Location = new System.Drawing.Point(10, 32);
            this.gv_Stages.MultiSelect = false;
            this.gv_Stages.Name = "gv_Stages";
            this.gv_Stages.ReadOnly = true;
            this.gv_Stages.RowHeadersWidth = 18;
            this.gv_Stages.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gv_Stages.Size = new System.Drawing.Size(1040, 200);
            this.gv_Stages.TabIndex = 1;
            this.gv_Stages.SelectionChanged += new System.EventHandler(this.gv_Stages_SelectionChanged);
            // 
            // lbl_StagesHint
            // 
            this.lbl_StagesHint.LabelStyle = ComponentFactory.Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lbl_StagesHint.Location = new System.Drawing.Point(10, 8);
            this.lbl_StagesHint.Name = "lbl_StagesHint";
            this.lbl_StagesHint.Size = new System.Drawing.Size(500, 20);
            this.lbl_StagesHint.TabIndex = 0;
            this.lbl_StagesHint.Values.Text = "Stages - every stage has to be approved before the task can be closed";
            // 
            // pn_StageActions
            // 
            this.pn_StageActions.Controls.Add(this.btn_Start);
            this.pn_StageActions.Controls.Add(this.btn_Submit);
            this.pn_StageActions.Controls.Add(this.btn_Approve);
            this.pn_StageActions.Controls.Add(this.btn_Return);
            this.pn_StageActions.Controls.Add(this.lbl_NewStage);
            this.pn_StageActions.Controls.Add(this.txt_StageName);
            this.pn_StageActions.Controls.Add(this.cmb_StageAssignee);
            this.pn_StageActions.Controls.Add(this.lbl_StageDue);
            this.pn_StageActions.Controls.Add(this.dt_StageDue);
            this.pn_StageActions.Controls.Add(this.btn_AddStage);
            this.pn_StageActions.Controls.Add(this.btn_DelStage);
            this.pn_StageActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pn_StageActions.Location = new System.Drawing.Point(0, 238);
            this.pn_StageActions.Name = "pn_StageActions";
            this.pn_StageActions.PanelBackStyle = ComponentFactory.Krypton.Toolkit.PaletteBackStyle.HeaderPrimary;
            this.pn_StageActions.Size = new System.Drawing.Size(1060, 88);
            this.pn_StageActions.TabIndex = 2;
            // 
            // btn_Start
            // 
            this.btn_Start.Location = new System.Drawing.Point(8, 8);
            this.btn_Start.Name = "btn_Start";
            this.btn_Start.Size = new System.Drawing.Size(110, 30);
            this.btn_Start.TabIndex = 0;
            this.btn_Start.Values.Text = "Start stage";
            this.btn_Start.Click += new System.EventHandler(this.btn_Start_Click);
            // 
            // btn_Submit
            // 
            this.btn_Submit.Location = new System.Drawing.Point(124, 8);
            this.btn_Submit.Name = "btn_Submit";
            this.btn_Submit.Size = new System.Drawing.Size(160, 30);
            this.btn_Submit.TabIndex = 1;
            this.btn_Submit.Values.Text = "Submit for approval";
            this.btn_Submit.Click += new System.EventHandler(this.btn_Submit_Click);
            // 
            // btn_Approve
            // 
            this.btn_Approve.Location = new System.Drawing.Point(290, 8);
            this.btn_Approve.Name = "btn_Approve";
            this.btn_Approve.Size = new System.Drawing.Size(110, 30);
            this.btn_Approve.TabIndex = 2;
            this.btn_Approve.Values.Image = global::Odin.Global_Resourses.Approve_32;
            this.btn_Approve.Values.Text = "Approve";
            this.btn_Approve.Click += new System.EventHandler(this.btn_Approve_Click);
            // 
            // btn_Return
            // 
            this.btn_Return.Location = new System.Drawing.Point(406, 8);
            this.btn_Return.Name = "btn_Return";
            this.btn_Return.Size = new System.Drawing.Size(150, 30);
            this.btn_Return.TabIndex = 3;
            this.btn_Return.Values.Text = "Return for revision";
            this.btn_Return.Click += new System.EventHandler(this.btn_Return_Click);
            // 
            // lbl_NewStage
            // 
            this.lbl_NewStage.Location = new System.Drawing.Point(8, 54);
            this.lbl_NewStage.Name = "lbl_NewStage";
            this.lbl_NewStage.Size = new System.Drawing.Size(70, 20);
            this.lbl_NewStage.TabIndex = 4;
            this.lbl_NewStage.Values.Text = "New stage:";
            // 
            // txt_StageName
            // 
            this.txt_StageName.Location = new System.Drawing.Point(84, 50);
            this.txt_StageName.Name = "txt_StageName";
            this.txt_StageName.Size = new System.Drawing.Size(220, 23);
            this.txt_StageName.TabIndex = 5;
            // 
            // cmb_StageAssignee
            // 
            this.cmb_StageAssignee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_StageAssignee.Location = new System.Drawing.Point(312, 50);
            this.cmb_StageAssignee.Name = "cmb_StageAssignee";
            this.cmb_StageAssignee.Size = new System.Drawing.Size(200, 21);
            this.cmb_StageAssignee.TabIndex = 6;
            // 
            // lbl_StageDue
            // 
            this.lbl_StageDue.Location = new System.Drawing.Point(520, 54);
            this.lbl_StageDue.Name = "lbl_StageDue";
            this.lbl_StageDue.Size = new System.Drawing.Size(34, 20);
            this.lbl_StageDue.TabIndex = 7;
            this.lbl_StageDue.Values.Text = "Due:";
            // 
            // dt_StageDue
            // 
            this.dt_StageDue.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dt_StageDue.Location = new System.Drawing.Point(566, 50);
            this.dt_StageDue.Name = "dt_StageDue";
            this.dt_StageDue.NullValue = " ";
            this.dt_StageDue.Size = new System.Drawing.Size(110, 21);
            this.dt_StageDue.TabIndex = 8;
            // 
            // btn_AddStage
            // 
            this.btn_AddStage.Location = new System.Drawing.Point(686, 48);
            this.btn_AddStage.Name = "btn_AddStage";
            this.btn_AddStage.Size = new System.Drawing.Size(100, 30);
            this.btn_AddStage.TabIndex = 9;
            this.btn_AddStage.Values.Text = "Add stage";
            this.btn_AddStage.Click += new System.EventHandler(this.btn_AddStage_Click);
            // 
            // btn_DelStage
            // 
            this.btn_DelStage.Location = new System.Drawing.Point(794, 48);
            this.btn_DelStage.Name = "btn_DelStage";
            this.btn_DelStage.Size = new System.Drawing.Size(120, 30);
            this.btn_DelStage.TabIndex = 10;
            this.btn_DelStage.Values.Text = "Remove stage";
            this.btn_DelStage.Click += new System.EventHandler(this.btn_DelStage_Click);
            // 
            // gv_Comments
            // 
            this.gv_Comments.AllowUserToAddRows = false;
            this.gv_Comments.AllowUserToDeleteRows = false;
            this.gv_Comments.AllowUserToResizeRows = false;
            this.gv_Comments.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gv_Comments.AutoGenerateColumns = false;
            this.gv_Comments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gv_Comments.Location = new System.Drawing.Point(10, 32);
            this.gv_Comments.MultiSelect = false;
            this.gv_Comments.Name = "gv_Comments";
            this.gv_Comments.ReadOnly = true;
            this.gv_Comments.RowHeadersWidth = 18;
            this.gv_Comments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gv_Comments.Size = new System.Drawing.Size(1040, 100);
            this.gv_Comments.TabIndex = 1;
            this.gv_Comments.SelectionChanged += new System.EventHandler(this.gv_Comments_SelectionChanged);
            // 
            // lbl_FeedHint
            // 
            this.lbl_FeedHint.LabelStyle = ComponentFactory.Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lbl_FeedHint.Location = new System.Drawing.Point(10, 8);
            this.lbl_FeedHint.Name = "lbl_FeedHint";
            this.lbl_FeedHint.Size = new System.Drawing.Size(300, 20);
            this.lbl_FeedHint.TabIndex = 0;
            this.lbl_FeedHint.Values.Text = "Comments";
            // 
            // pn_Comment
            // 
            this.pn_Comment.Controls.Add(this.txt_Comment);
            this.pn_Comment.Controls.Add(this.btn_AddComment);
            this.pn_Comment.Controls.Add(this.btn_EditComment);
            this.pn_Comment.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pn_Comment.Location = new System.Drawing.Point(0, 135);
            this.pn_Comment.Name = "pn_Comment";
            this.pn_Comment.PanelBackStyle = ComponentFactory.Krypton.Toolkit.PaletteBackStyle.HeaderPrimary;
            this.pn_Comment.Size = new System.Drawing.Size(1060, 91);
            this.pn_Comment.TabIndex = 2;
            // 
            // txt_Comment
            // 
            this.txt_Comment.Location = new System.Drawing.Point(10, 8);
            this.txt_Comment.Multiline = true;
            this.txt_Comment.Name = "txt_Comment";
            this.txt_Comment.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt_Comment.Size = new System.Drawing.Size(900, 74);
            this.txt_Comment.TabIndex = 0;
            // 
            // btn_AddComment
            // 
            this.btn_AddComment.Location = new System.Drawing.Point(918, 8);
            this.btn_AddComment.Name = "btn_AddComment";
            this.btn_AddComment.Size = new System.Drawing.Size(132, 30);
            this.btn_AddComment.TabIndex = 1;
            this.btn_AddComment.Values.Text = "Add comment";
            this.btn_AddComment.Click += new System.EventHandler(this.btn_AddComment_Click);
            // 
            // btn_EditComment
            // 
            this.btn_EditComment.Enabled = false;
            this.btn_EditComment.Location = new System.Drawing.Point(918, 44);
            this.btn_EditComment.Name = "btn_EditComment";
            this.btn_EditComment.Size = new System.Drawing.Size(132, 30);
            this.btn_EditComment.TabIndex = 2;
            this.btn_EditComment.Values.Text = "Edit comment";
            this.btn_EditComment.Click += new System.EventHandler(this.btn_EditComment_Click);
            // 
            // pn_Footer
            // 
            this.pn_Footer.Controls.Add(this.btn_CancelTask);
            this.pn_Footer.Controls.Add(this.btn_Edit);
            this.pn_Footer.Controls.Add(this.btn_Close);
            this.pn_Footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pn_Footer.Location = new System.Drawing.Point(0, 660);
            this.pn_Footer.Name = "pn_Footer";
            this.pn_Footer.PanelBackStyle = ComponentFactory.Krypton.Toolkit.PaletteBackStyle.HeaderPrimary;
            this.pn_Footer.Size = new System.Drawing.Size(1060, 56);
            this.pn_Footer.TabIndex = 2;
            // 
            // btn_CancelTask
            // 
            this.btn_CancelTask.Location = new System.Drawing.Point(10, 11);
            this.btn_CancelTask.Name = "btn_CancelTask";
            this.btn_CancelTask.Size = new System.Drawing.Size(130, 34);
            this.btn_CancelTask.TabIndex = 1;
            this.btn_CancelTask.Values.Text = "Cancel task";
            this.btn_CancelTask.Click += new System.EventHandler(this.btn_CancelTask_Click);
            // 
            // btn_Edit
            // 
            this.btn_Edit.Location = new System.Drawing.Point(148, 11);
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.Size = new System.Drawing.Size(100, 34);
            this.btn_Edit.TabIndex = 2;
            this.btn_Edit.Values.Text = "Edit";
            this.btn_Edit.Click += new System.EventHandler(this.btn_Edit_Click);
            // 
            // btn_Close
            // 
            this.btn_Close.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Close.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btn_Close.Location = new System.Drawing.Point(948, 11);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.Size = new System.Drawing.Size(100, 34);
            this.btn_Close.TabIndex = 4;
            this.btn_Close.Values.Text = "Close";
            // 
            // frm_TaskCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 716);
            this.Controls.Add(this.split);
            this.Controls.Add(this.pn_Header);
            this.Controls.Add(this.pn_Footer);
            this.Name = "frm_TaskCard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Task";
            this.Load += new System.EventHandler(this.frm_TaskCard_Load);
            this.pn_Header.ResumeLayout(false);
            this.pn_Header.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.split.Panel1)).EndInit();
            this.split.Panel1.ResumeLayout(false);
            this.split.Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.split.Panel2)).EndInit();
            this.split.Panel2.ResumeLayout(false);
            this.split.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.split)).EndInit();
            this.split.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gv_Stages)).EndInit();
            this.pn_StageActions.ResumeLayout(false);
            this.pn_StageActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pn_StageActions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gv_Comments)).EndInit();
            this.pn_Comment.ResumeLayout(false);
            this.pn_Comment.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pn_Comment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pn_Header)).EndInit();
            this.pn_Footer.ResumeLayout(false);
            this.pn_Footer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pn_Footer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private ComponentFactory.Krypton.Toolkit.KryptonPanel pn_Header;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_Number;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_Status;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_Priority;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_Due;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_Refresh;
        private ComponentFactory.Krypton.Toolkit.KryptonTextBox txt_Subject;
        private ComponentFactory.Krypton.Toolkit.KryptonTextBox txt_Description;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_Author;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_Controller;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_Assignees;
        private ComponentFactory.Krypton.Toolkit.KryptonSplitContainer split;
        private ComponentFactory.Krypton.Toolkit.KryptonDataGridView gv_Stages;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_StagesHint;
        private ComponentFactory.Krypton.Toolkit.KryptonPanel pn_StageActions;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_Start;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_Submit;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_Approve;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_Return;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_NewStage;
        private ComponentFactory.Krypton.Toolkit.KryptonTextBox txt_StageName;
        private ComponentFactory.Krypton.Toolkit.KryptonComboBox cmb_StageAssignee;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_StageDue;
        private Odin.CustomControls.NullableDateTimePicker dt_StageDue;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_AddStage;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_DelStage;
        private ComponentFactory.Krypton.Toolkit.KryptonDataGridView gv_Comments;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_FeedHint;
        private ComponentFactory.Krypton.Toolkit.KryptonPanel pn_Comment;
        private ComponentFactory.Krypton.Toolkit.KryptonTextBox txt_Comment;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_AddComment;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_EditComment;
        private ComponentFactory.Krypton.Toolkit.KryptonPanel pn_Footer;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_CancelTask;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_Edit;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_Close;
    }
}
