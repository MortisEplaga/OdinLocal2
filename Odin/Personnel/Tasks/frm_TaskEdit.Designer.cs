namespace Odin.Personnel.Tasks
{
    partial class frm_TaskEdit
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
            this.pn_Top = new ComponentFactory.Krypton.Toolkit.KryptonPanel();
            this.lbl_Subject = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.txt_Subject = new ComponentFactory.Krypton.Toolkit.KryptonTextBox();
            this.lbl_Priority = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.cmb_Priority = new ComponentFactory.Krypton.Toolkit.KryptonComboBox();
            this.lbl_Due = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.dt_Due = new Odin.CustomControls.NullableDateTimePicker();
            this.lbl_Controller = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.cmb_Controller = new ComponentFactory.Krypton.Toolkit.KryptonComboBox();
            this.lbl_Description = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.txt_Description = new ComponentFactory.Krypton.Toolkit.KryptonTextBox();
            this.pn_Assignees = new ComponentFactory.Krypton.Toolkit.KryptonPanel();
            this.lbl_Assignees = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.txt_UserFilter = new ComponentFactory.Krypton.Toolkit.KryptonTextBox();
            this.cmb_Dept = new ComponentFactory.Krypton.Toolkit.KryptonComboBox();
            this.gv_Users = new ComponentFactory.Krypton.Toolkit.KryptonDataGridView();
            this.pn_Stages = new ComponentFactory.Krypton.Toolkit.KryptonPanel();
            this.lbl_Stages = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.gv_Stages = new ComponentFactory.Krypton.Toolkit.KryptonDataGridView();
            this.pn_AddStage = new ComponentFactory.Krypton.Toolkit.KryptonPanel();
            this.lbl_StageName = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.txt_StageName = new ComponentFactory.Krypton.Toolkit.KryptonTextBox();
            this.lbl_StageAssignee = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.cmb_StageAssignee = new ComponentFactory.Krypton.Toolkit.KryptonComboBox();
            this.lbl_StageDue = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.dt_StageDue = new Odin.CustomControls.NullableDateTimePicker();
            this.btn_AddStage = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.btn_DelStage = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.pn_Bottom = new ComponentFactory.Krypton.Toolkit.KryptonPanel();
            this.lbl_Info = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.btn_Save = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.btn_Cancel = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)(this.pn_Top)).BeginInit();
            this.pn_Top.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmb_Priority)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmb_Controller)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pn_Assignees)).BeginInit();
            this.pn_Assignees.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmb_Dept)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gv_Users)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pn_Stages)).BeginInit();
            this.pn_Stages.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_Stages)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pn_AddStage)).BeginInit();
            this.pn_AddStage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmb_StageAssignee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pn_Bottom)).BeginInit();
            this.pn_Bottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // pn_Top
            // 
            this.pn_Top.Controls.Add(this.lbl_Subject);
            this.pn_Top.Controls.Add(this.txt_Subject);
            this.pn_Top.Controls.Add(this.lbl_Priority);
            this.pn_Top.Controls.Add(this.cmb_Priority);
            this.pn_Top.Controls.Add(this.lbl_Due);
            this.pn_Top.Controls.Add(this.dt_Due);
            this.pn_Top.Controls.Add(this.lbl_Controller);
            this.pn_Top.Controls.Add(this.cmb_Controller);
            this.pn_Top.Controls.Add(this.lbl_Description);
            this.pn_Top.Controls.Add(this.txt_Description);
            this.pn_Top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pn_Top.Location = new System.Drawing.Point(0, 0);
            this.pn_Top.Name = "pn_Top";
            this.pn_Top.PanelBackStyle = ComponentFactory.Krypton.Toolkit.PaletteBackStyle.HeaderPrimary;
            this.pn_Top.Size = new System.Drawing.Size(900, 176);
            this.pn_Top.TabIndex = 0;
            // 
            // lbl_Subject
            // 
            this.lbl_Subject.Location = new System.Drawing.Point(12, 18);
            this.lbl_Subject.Name = "lbl_Subject";
            this.lbl_Subject.Size = new System.Drawing.Size(53, 20);
            this.lbl_Subject.TabIndex = 0;
            this.lbl_Subject.Values.Text = "Subject:";
            // 
            // txt_Subject
            // 
            this.txt_Subject.Location = new System.Drawing.Point(93, 14);
            this.txt_Subject.Name = "txt_Subject";
            this.txt_Subject.Size = new System.Drawing.Size(795, 23);
            this.txt_Subject.TabIndex = 1;
            // 
            // lbl_Priority
            // 
            this.lbl_Priority.Location = new System.Drawing.Point(12, 54);
            this.lbl_Priority.Name = "lbl_Priority";
            this.lbl_Priority.Size = new System.Drawing.Size(52, 20);
            this.lbl_Priority.TabIndex = 2;
            this.lbl_Priority.Values.Text = "Priority:";
            // 
            // cmb_Priority
            // 
            this.cmb_Priority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Priority.DropDownWidth = 150;
            this.cmb_Priority.Location = new System.Drawing.Point(93, 53);
            this.cmb_Priority.Name = "cmb_Priority";
            this.cmb_Priority.Size = new System.Drawing.Size(150, 21);
            this.cmb_Priority.TabIndex = 3;
            // 
            // lbl_Due
            // 
            this.lbl_Due.Location = new System.Drawing.Point(263, 57);
            this.lbl_Due.Name = "lbl_Due";
            this.lbl_Due.Size = new System.Drawing.Size(63, 20);
            this.lbl_Due.TabIndex = 4;
            this.lbl_Due.Values.Text = "Due date:";
            // 
            // dt_Due
            // 
            this.dt_Due.CustomFormat = null;
            this.dt_Due.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dt_Due.Location = new System.Drawing.Point(331, 53);
            this.dt_Due.Name = "dt_Due";
            this.dt_Due.NullValue = " ";
            this.dt_Due.Size = new System.Drawing.Size(120, 21);
            this.dt_Due.TabIndex = 5;
            // 
            // lbl_Controller
            // 
            this.lbl_Controller.Location = new System.Drawing.Point(473, 57);
            this.lbl_Controller.Name = "lbl_Controller";
            this.lbl_Controller.Size = new System.Drawing.Size(65, 20);
            this.lbl_Controller.TabIndex = 6;
            this.lbl_Controller.Values.Text = "Approves:";
            // 
            // cmb_Controller
            // 
            this.cmb_Controller.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Controller.DropDownWidth = 250;
            this.cmb_Controller.Location = new System.Drawing.Point(543, 53);
            this.cmb_Controller.Name = "cmb_Controller";
            this.cmb_Controller.Size = new System.Drawing.Size(250, 21);
            this.cmb_Controller.TabIndex = 7;
            // 
            // lbl_Description
            // 
            this.lbl_Description.Location = new System.Drawing.Point(12, 92);
            this.lbl_Description.Name = "lbl_Description";
            this.lbl_Description.Size = new System.Drawing.Size(75, 20);
            this.lbl_Description.TabIndex = 8;
            this.lbl_Description.Values.Text = "Description:";
            // 
            // txt_Description
            // 
            this.txt_Description.Location = new System.Drawing.Point(93, 88);
            this.txt_Description.Multiline = true;
            this.txt_Description.Name = "txt_Description";
            this.txt_Description.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt_Description.Size = new System.Drawing.Size(795, 76);
            this.txt_Description.TabIndex = 9;
            // 
            // pn_Assignees
            // 
            this.pn_Assignees.Controls.Add(this.lbl_Assignees);
            this.pn_Assignees.Controls.Add(this.txt_UserFilter);
            this.pn_Assignees.Controls.Add(this.cmb_Dept);
            this.pn_Assignees.Controls.Add(this.gv_Users);
            this.pn_Assignees.Dock = System.Windows.Forms.DockStyle.Left;
            this.pn_Assignees.Location = new System.Drawing.Point(0, 176);
            this.pn_Assignees.Name = "pn_Assignees";
            this.pn_Assignees.Size = new System.Drawing.Size(300, 466);
            this.pn_Assignees.TabIndex = 1;
            // 
            // lbl_Assignees
            // 
            this.lbl_Assignees.LabelStyle = ComponentFactory.Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lbl_Assignees.Location = new System.Drawing.Point(10, 10);
            this.lbl_Assignees.Name = "lbl_Assignees";
            this.lbl_Assignees.Size = new System.Drawing.Size(154, 20);
            this.lbl_Assignees.TabIndex = 0;
            this.lbl_Assignees.Values.Text = "Assignees (check to add)";
            // 
            // txt_UserFilter
            // 
            this.txt_UserFilter.Location = new System.Drawing.Point(10, 36);
            this.txt_UserFilter.Name = "txt_UserFilter";
            this.txt_UserFilter.Size = new System.Drawing.Size(280, 23);
            this.txt_UserFilter.TabIndex = 1;
            this.txt_UserFilter.TextChanged += new System.EventHandler(this.txt_UserFilter_TextChanged);
            // 
            // cmb_Dept
            // 
            this.cmb_Dept.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Dept.DropDownWidth = 280;
            this.cmb_Dept.Location = new System.Drawing.Point(10, 64);
            this.cmb_Dept.Name = "cmb_Dept";
            this.cmb_Dept.Size = new System.Drawing.Size(280, 21);
            this.cmb_Dept.TabIndex = 2;
            this.cmb_Dept.SelectedIndexChanged += new System.EventHandler(this.cmb_Dept_SelectedIndexChanged);
            // 
            // gv_Users
            // 
            this.gv_Users.AllowUserToAddRows = false;
            this.gv_Users.AllowUserToDeleteRows = false;
            this.gv_Users.AllowUserToResizeRows = false;
            this.gv_Users.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gv_Users.Location = new System.Drawing.Point(10, 96);
            this.gv_Users.Name = "gv_Users";
            this.gv_Users.RowHeadersWidth = 18;
            this.gv_Users.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gv_Users.Size = new System.Drawing.Size(280, 360);
            this.gv_Users.TabIndex = 3;
            this.gv_Users.CurrentCellDirtyStateChanged += new System.EventHandler(this.gv_Users_CurrentCellDirtyStateChanged);
            // 
            // pn_Stages
            // 
            this.pn_Stages.Controls.Add(this.lbl_Stages);
            this.pn_Stages.Controls.Add(this.gv_Stages);
            this.pn_Stages.Controls.Add(this.pn_AddStage);
            this.pn_Stages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pn_Stages.Location = new System.Drawing.Point(300, 176);
            this.pn_Stages.Name = "pn_Stages";
            this.pn_Stages.Size = new System.Drawing.Size(600, 466);
            this.pn_Stages.TabIndex = 2;
            // 
            // lbl_Stages
            // 
            this.lbl_Stages.LabelStyle = ComponentFactory.Krypton.Toolkit.LabelStyle.BoldPanel;
            this.lbl_Stages.Location = new System.Drawing.Point(10, 10);
            this.lbl_Stages.Name = "lbl_Stages";
            this.lbl_Stages.Size = new System.Drawing.Size(268, 20);
            this.lbl_Stages.TabIndex = 0;
            this.lbl_Stages.Values.Text = "Stages (the task is closed through its stages)";
            // 
            // gv_Stages
            // 
            this.gv_Stages.AllowUserToAddRows = false;
            this.gv_Stages.AllowUserToDeleteRows = false;
            this.gv_Stages.AllowUserToResizeRows = false;
            this.gv_Stages.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gv_Stages.Location = new System.Drawing.Point(10, 36);
            this.gv_Stages.MultiSelect = false;
            this.gv_Stages.Name = "gv_Stages";
            this.gv_Stages.ReadOnly = true;
            this.gv_Stages.RowHeadersWidth = 18;
            this.gv_Stages.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gv_Stages.Size = new System.Drawing.Size(580, 330);
            this.gv_Stages.TabIndex = 1;
            // 
            // pn_AddStage
            // 
            this.pn_AddStage.Controls.Add(this.lbl_StageName);
            this.pn_AddStage.Controls.Add(this.txt_StageName);
            this.pn_AddStage.Controls.Add(this.lbl_StageAssignee);
            this.pn_AddStage.Controls.Add(this.cmb_StageAssignee);
            this.pn_AddStage.Controls.Add(this.lbl_StageDue);
            this.pn_AddStage.Controls.Add(this.dt_StageDue);
            this.pn_AddStage.Controls.Add(this.btn_AddStage);
            this.pn_AddStage.Controls.Add(this.btn_DelStage);
            this.pn_AddStage.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pn_AddStage.Location = new System.Drawing.Point(0, 378);
            this.pn_AddStage.Name = "pn_AddStage";
            this.pn_AddStage.PanelBackStyle = ComponentFactory.Krypton.Toolkit.PaletteBackStyle.HeaderPrimary;
            this.pn_AddStage.Size = new System.Drawing.Size(600, 88);
            this.pn_AddStage.TabIndex = 2;
            // 
            // lbl_StageName
            // 
            this.lbl_StageName.Location = new System.Drawing.Point(8, 14);
            this.lbl_StageName.Name = "lbl_StageName";
            this.lbl_StageName.Size = new System.Drawing.Size(44, 20);
            this.lbl_StageName.TabIndex = 0;
            this.lbl_StageName.Values.Text = "Stage:";
            // 
            // txt_StageName
            // 
            this.txt_StageName.Location = new System.Drawing.Point(58, 11);
            this.txt_StageName.Name = "txt_StageName";
            this.txt_StageName.Size = new System.Drawing.Size(220, 23);
            this.txt_StageName.TabIndex = 1;
            // 
            // lbl_StageAssignee
            // 
            this.lbl_StageAssignee.Location = new System.Drawing.Point(321, 14);
            this.lbl_StageAssignee.Name = "lbl_StageAssignee";
            this.lbl_StageAssignee.Size = new System.Drawing.Size(62, 20);
            this.lbl_StageAssignee.TabIndex = 2;
            this.lbl_StageAssignee.Values.Text = "Assignee:";
            // 
            // cmb_StageAssignee
            // 
            this.cmb_StageAssignee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_StageAssignee.DropDownWidth = 200;
            this.cmb_StageAssignee.Location = new System.Drawing.Point(390, 13);
            this.cmb_StageAssignee.Name = "cmb_StageAssignee";
            this.cmb_StageAssignee.Size = new System.Drawing.Size(200, 21);
            this.cmb_StageAssignee.TabIndex = 3;
            // 
            // lbl_StageDue
            // 
            this.lbl_StageDue.Location = new System.Drawing.Point(8, 54);
            this.lbl_StageDue.Name = "lbl_StageDue";
            this.lbl_StageDue.Size = new System.Drawing.Size(35, 20);
            this.lbl_StageDue.TabIndex = 4;
            this.lbl_StageDue.Values.Text = "Due:";
            // 
            // dt_StageDue
            // 
            this.dt_StageDue.CustomFormat = null;
            this.dt_StageDue.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dt_StageDue.Location = new System.Drawing.Point(58, 50);
            this.dt_StageDue.Name = "dt_StageDue";
            this.dt_StageDue.NullValue = " ";
            this.dt_StageDue.Size = new System.Drawing.Size(120, 21);
            this.dt_StageDue.TabIndex = 5;
            // 
            // btn_AddStage
            // 
            this.btn_AddStage.Location = new System.Drawing.Point(362, 48);
            this.btn_AddStage.Name = "btn_AddStage";
            this.btn_AddStage.Size = new System.Drawing.Size(100, 30);
            this.btn_AddStage.TabIndex = 6;
            this.btn_AddStage.Values.Text = "Add stage";
            this.btn_AddStage.Click += new System.EventHandler(this.btn_AddStage_Click);
            // 
            // btn_DelStage
            // 
            this.btn_DelStage.Location = new System.Drawing.Point(470, 48);
            this.btn_DelStage.Name = "btn_DelStage";
            this.btn_DelStage.Size = new System.Drawing.Size(120, 30);
            this.btn_DelStage.TabIndex = 7;
            this.btn_DelStage.Values.Text = "Remove stage";
            this.btn_DelStage.Click += new System.EventHandler(this.btn_DelStage_Click);
            // 
            // pn_Bottom
            // 
            this.pn_Bottom.Controls.Add(this.lbl_Info);
            this.pn_Bottom.Controls.Add(this.btn_Save);
            this.pn_Bottom.Controls.Add(this.btn_Cancel);
            this.pn_Bottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pn_Bottom.Location = new System.Drawing.Point(0, 642);
            this.pn_Bottom.Name = "pn_Bottom";
            this.pn_Bottom.PanelBackStyle = ComponentFactory.Krypton.Toolkit.PaletteBackStyle.HeaderPrimary;
            this.pn_Bottom.Size = new System.Drawing.Size(900, 58);
            this.pn_Bottom.TabIndex = 3;
            // 
            // lbl_Info
            // 
            this.lbl_Info.Location = new System.Drawing.Point(12, 20);
            this.lbl_Info.Name = "lbl_Info";
            this.lbl_Info.Size = new System.Drawing.Size(6, 2);
            this.lbl_Info.TabIndex = 0;
            this.lbl_Info.Values.Text = "";
            // 
            // btn_Save
            // 
            this.btn_Save.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Save.Location = new System.Drawing.Point(768, 12);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(120, 34);
            this.btn_Save.TabIndex = 1;
            this.btn_Save.Values.Image = global::Odin.Global_Resourses.Save_24x24;
            this.btn_Save.Values.Text = "Save";
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btn_Cancel.Location = new System.Drawing.Point(656, 12);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(100, 34);
            this.btn_Cancel.TabIndex = 2;
            this.btn_Cancel.Values.Text = "Cancel";
            // 
            // frm_TaskEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 700);
            this.Controls.Add(this.pn_Stages);
            this.Controls.Add(this.pn_Assignees);
            this.Controls.Add(this.pn_Top);
            this.Controls.Add(this.pn_Bottom);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_TaskEdit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Task";
            this.Load += new System.EventHandler(this.frm_TaskEdit_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pn_Top)).EndInit();
            this.pn_Top.ResumeLayout(false);
            this.pn_Top.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmb_Priority)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cmb_Controller)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pn_Assignees)).EndInit();
            this.pn_Assignees.ResumeLayout(false);
            this.pn_Assignees.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmb_Dept)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gv_Users)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pn_Stages)).EndInit();
            this.pn_Stages.ResumeLayout(false);
            this.pn_Stages.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_Stages)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pn_AddStage)).EndInit();
            this.pn_AddStage.ResumeLayout(false);
            this.pn_AddStage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cmb_StageAssignee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pn_Bottom)).EndInit();
            this.pn_Bottom.ResumeLayout(false);
            this.pn_Bottom.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private ComponentFactory.Krypton.Toolkit.KryptonPanel pn_Top;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_Subject;
        private ComponentFactory.Krypton.Toolkit.KryptonTextBox txt_Subject;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_Priority;
        private ComponentFactory.Krypton.Toolkit.KryptonComboBox cmb_Priority;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_Due;
        private Odin.CustomControls.NullableDateTimePicker dt_Due;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_Controller;
        private ComponentFactory.Krypton.Toolkit.KryptonComboBox cmb_Controller;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_Description;
        private ComponentFactory.Krypton.Toolkit.KryptonTextBox txt_Description;
        private ComponentFactory.Krypton.Toolkit.KryptonPanel pn_Assignees;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_Assignees;
        private ComponentFactory.Krypton.Toolkit.KryptonTextBox txt_UserFilter;
        private ComponentFactory.Krypton.Toolkit.KryptonComboBox cmb_Dept;
        private ComponentFactory.Krypton.Toolkit.KryptonDataGridView gv_Users;
        private ComponentFactory.Krypton.Toolkit.KryptonPanel pn_Stages;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_Stages;
        private ComponentFactory.Krypton.Toolkit.KryptonDataGridView gv_Stages;
        private ComponentFactory.Krypton.Toolkit.KryptonPanel pn_AddStage;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_StageName;
        private ComponentFactory.Krypton.Toolkit.KryptonTextBox txt_StageName;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_StageAssignee;
        private ComponentFactory.Krypton.Toolkit.KryptonComboBox cmb_StageAssignee;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_StageDue;
        private Odin.CustomControls.NullableDateTimePicker dt_StageDue;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_AddStage;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_DelStage;
        private ComponentFactory.Krypton.Toolkit.KryptonPanel pn_Bottom;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_Info;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_Save;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_Cancel;
    }
}
