namespace Odin.Personnel.Tasks
{
    partial class frm_Tasks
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
            this.pn_Filter = new ComponentFactory.Krypton.Toolkit.KryptonPanel();
            this.lbl_Scope = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.cmb_Scope = new ComponentFactory.Krypton.Toolkit.KryptonComboBox();
            this.lbl_State = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.cmb_State = new ComponentFactory.Krypton.Toolkit.KryptonComboBox();
            this.lbl_From = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.dt_From = new Odin.CustomControls.NullableDateTimePicker();
            this.lbl_Till = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.dt_Till = new Odin.CustomControls.NullableDateTimePicker();
            this.btn_Refresh = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.lbl_Search = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.txt_Search = new ComponentFactory.Krypton.Toolkit.KryptonTextBox();
            this.btn_Find = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.lbl_Counters = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            this.gv_List = new ComponentFactory.Krypton.Toolkit.KryptonDataGridView();
            this.pn_Buttons = new ComponentFactory.Krypton.Toolkit.KryptonPanel();
            this.btn_New = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.btn_Open = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.btn_Delete = new ComponentFactory.Krypton.Toolkit.KryptonButton();
            this.lbl_Hint = new ComponentFactory.Krypton.Toolkit.KryptonLabel();
            ((System.ComponentModel.ISupportInitialize)(this.pn_Filter)).BeginInit();
            this.pn_Filter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_List)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pn_Buttons)).BeginInit();
            this.pn_Buttons.SuspendLayout();
            this.SuspendLayout();
            // 
            // pn_Filter
            // 
            this.pn_Filter.Controls.Add(this.lbl_Scope);
            this.pn_Filter.Controls.Add(this.cmb_Scope);
            this.pn_Filter.Controls.Add(this.lbl_State);
            this.pn_Filter.Controls.Add(this.cmb_State);
            this.pn_Filter.Controls.Add(this.lbl_From);
            this.pn_Filter.Controls.Add(this.dt_From);
            this.pn_Filter.Controls.Add(this.lbl_Till);
            this.pn_Filter.Controls.Add(this.dt_Till);
            this.pn_Filter.Controls.Add(this.btn_Refresh);
            this.pn_Filter.Controls.Add(this.lbl_Search);
            this.pn_Filter.Controls.Add(this.txt_Search);
            this.pn_Filter.Controls.Add(this.btn_Find);
            this.pn_Filter.Controls.Add(this.lbl_Counters);
            this.pn_Filter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pn_Filter.Location = new System.Drawing.Point(0, 0);
            this.pn_Filter.Name = "pn_Filter";
            this.pn_Filter.PanelBackStyle = ComponentFactory.Krypton.Toolkit.PaletteBackStyle.HeaderPrimary;
            this.pn_Filter.Size = new System.Drawing.Size(1140, 84);
            this.pn_Filter.TabIndex = 0;
            // 
            // lbl_Scope
            // 
            this.lbl_Scope.Location = new System.Drawing.Point(12, 14);
            this.lbl_Scope.Name = "lbl_Scope";
            this.lbl_Scope.Size = new System.Drawing.Size(38, 20);
            this.lbl_Scope.TabIndex = 0;
            this.lbl_Scope.Values.Text = "View:";
            // 
            // cmb_Scope
            // 
            this.cmb_Scope.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Scope.Location = new System.Drawing.Point(56, 10);
            this.cmb_Scope.Name = "cmb_Scope";
            this.cmb_Scope.Size = new System.Drawing.Size(170, 21);
            this.cmb_Scope.TabIndex = 1;
            this.cmb_Scope.SelectedIndexChanged += new System.EventHandler(this.cmb_Scope_SelectedIndexChanged);
            // 
            // lbl_State
            // 
            this.lbl_State.Location = new System.Drawing.Point(240, 14);
            this.lbl_State.Name = "lbl_State";
            this.lbl_State.Size = new System.Drawing.Size(42, 20);
            this.lbl_State.TabIndex = 2;
            this.lbl_State.Values.Text = "State:";
            // 
            // cmb_State
            // 
            this.cmb_State.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_State.Location = new System.Drawing.Point(288, 10);
            this.cmb_State.Name = "cmb_State";
            this.cmb_State.Size = new System.Drawing.Size(140, 21);
            this.cmb_State.TabIndex = 3;
            this.cmb_State.SelectedIndexChanged += new System.EventHandler(this.cmb_State_SelectedIndexChanged);
            // 
            // lbl_From
            // 
            this.lbl_From.Location = new System.Drawing.Point(444, 14);
            this.lbl_From.Name = "lbl_From";
            this.lbl_From.Size = new System.Drawing.Size(58, 20);
            this.lbl_From.TabIndex = 4;
            this.lbl_From.Values.Text = "Created:";
            // 
            // dt_From
            // 
            this.dt_From.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dt_From.Location = new System.Drawing.Point(506, 10);
            this.dt_From.Name = "dt_From";
            this.dt_From.NullValue = " ";
            this.dt_From.Size = new System.Drawing.Size(100, 21);
            this.dt_From.TabIndex = 5;
            // 
            // lbl_Till
            // 
            this.lbl_Till.Location = new System.Drawing.Point(612, 14);
            this.lbl_Till.Name = "lbl_Till";
            this.lbl_Till.Size = new System.Drawing.Size(16, 20);
            this.lbl_Till.TabIndex = 6;
            this.lbl_Till.Values.Text = "-";
            // 
            // dt_Till
            // 
            this.dt_Till.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dt_Till.Location = new System.Drawing.Point(630, 10);
            this.dt_Till.Name = "dt_Till";
            this.dt_Till.NullValue = " ";
            this.dt_Till.Size = new System.Drawing.Size(100, 21);
            this.dt_Till.TabIndex = 7;
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_Refresh.Location = new System.Drawing.Point(1022, 8);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(104, 28);
            this.btn_Refresh.TabIndex = 12;
            this.btn_Refresh.Values.Text = "Refresh";
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // lbl_Search
            // 
            this.lbl_Search.Location = new System.Drawing.Point(12, 52);
            this.lbl_Search.Name = "lbl_Search";
            this.lbl_Search.Size = new System.Drawing.Size(50, 20);
            this.lbl_Search.TabIndex = 8;
            this.lbl_Search.Values.Text = "Search:";
            // 
            // txt_Search
            // 
            this.txt_Search.Location = new System.Drawing.Point(68, 48);
            this.txt_Search.Name = "txt_Search";
            this.txt_Search.Size = new System.Drawing.Size(300, 23);
            this.txt_Search.TabIndex = 9;
            this.txt_Search.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_Search_KeyDown);
            // 
            // btn_Find
            // 
            this.btn_Find.Location = new System.Drawing.Point(376, 46);
            this.btn_Find.Name = "btn_Find";
            this.btn_Find.Size = new System.Drawing.Size(80, 28);
            this.btn_Find.TabIndex = 10;
            this.btn_Find.Values.Text = "Find";
            this.btn_Find.Click += new System.EventHandler(this.btn_Find_Click);
            // 
            // lbl_Counters
            // 
            this.lbl_Counters.Location = new System.Drawing.Point(474, 52);
            this.lbl_Counters.Name = "lbl_Counters";
            this.lbl_Counters.Size = new System.Drawing.Size(3, 2);
            this.lbl_Counters.TabIndex = 11;
            this.lbl_Counters.Values.Text = "";
            // 
            // gv_List
            // 
            this.gv_List.AllowUserToAddRows = false;
            this.gv_List.AllowUserToDeleteRows = false;
            this.gv_List.AllowUserToResizeRows = false;
            this.gv_List.AutoGenerateColumns = false;
            this.gv_List.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gv_List.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gv_List.Location = new System.Drawing.Point(0, 84);
            this.gv_List.MultiSelect = false;
            this.gv_List.Name = "gv_List";
            this.gv_List.ReadOnly = true;
            this.gv_List.RowHeadersWidth = 22;
            this.gv_List.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gv_List.Size = new System.Drawing.Size(1140, 484);
            this.gv_List.TabIndex = 1;
            this.gv_List.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gv_List_CellDoubleClick);
            this.gv_List.SelectionChanged += new System.EventHandler(this.gv_List_SelectionChanged);
            // 
            // pn_Buttons
            // 
            this.pn_Buttons.Controls.Add(this.btn_New);
            this.pn_Buttons.Controls.Add(this.btn_Open);
            this.pn_Buttons.Controls.Add(this.btn_Delete);
            this.pn_Buttons.Controls.Add(this.lbl_Hint);
            this.pn_Buttons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pn_Buttons.Location = new System.Drawing.Point(0, 568);
            this.pn_Buttons.Name = "pn_Buttons";
            this.pn_Buttons.PanelBackStyle = ComponentFactory.Krypton.Toolkit.PaletteBackStyle.HeaderPrimary;
            this.pn_Buttons.Size = new System.Drawing.Size(1140, 52);
            this.pn_Buttons.TabIndex = 2;
            // 
            // btn_New
            // 
            this.btn_New.Location = new System.Drawing.Point(10, 10);
            this.btn_New.Name = "btn_New";
            this.btn_New.Size = new System.Drawing.Size(110, 32);
            this.btn_New.TabIndex = 0;
            this.btn_New.Values.Text = "New task";
            this.btn_New.Click += new System.EventHandler(this.btn_New_Click);
            // 
            // btn_Open
            // 
            this.btn_Open.Location = new System.Drawing.Point(126, 10);
            this.btn_Open.Name = "btn_Open";
            this.btn_Open.Size = new System.Drawing.Size(110, 32);
            this.btn_Open.TabIndex = 1;
            this.btn_Open.Values.Text = "Open";
            this.btn_Open.Click += new System.EventHandler(this.btn_Open_Click);
            // 
            // btn_Delete
            // 
            this.btn_Delete.Location = new System.Drawing.Point(242, 10);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new System.Drawing.Size(110, 32);
            this.btn_Delete.TabIndex = 2;
            this.btn_Delete.Values.Text = "Delete";
            this.btn_Delete.Click += new System.EventHandler(this.btn_Delete_Click);
            // 
            // lbl_Hint
            // 
            this.lbl_Hint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.lbl_Hint.Location = new System.Drawing.Point(370, 18);
            this.lbl_Hint.Name = "lbl_Hint";
            this.lbl_Hint.Size = new System.Drawing.Size(3, 2);
            this.lbl_Hint.TabIndex = 3;
            this.lbl_Hint.Values.Text = "";
            // 
            // frm_Tasks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1140, 620);
            this.Controls.Add(this.gv_List);
            this.Controls.Add(this.pn_Filter);
            this.Controls.Add(this.pn_Buttons);
            this.Name = "frm_Tasks";
            this.TabText = "Tasks";
            this.Text = "Tasks";
            this.Load += new System.EventHandler(this.frm_Tasks_Load);
            this.pn_Filter.ResumeLayout(false);
            this.pn_Filter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_List)).EndInit();
            this.pn_Buttons.ResumeLayout(false);
            this.pn_Buttons.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pn_Filter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pn_Buttons)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private ComponentFactory.Krypton.Toolkit.KryptonPanel pn_Filter;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_Scope;
        private ComponentFactory.Krypton.Toolkit.KryptonComboBox cmb_Scope;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_State;
        private ComponentFactory.Krypton.Toolkit.KryptonComboBox cmb_State;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_From;
        private Odin.CustomControls.NullableDateTimePicker dt_From;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_Till;
        private Odin.CustomControls.NullableDateTimePicker dt_Till;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_Refresh;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_Search;
        private ComponentFactory.Krypton.Toolkit.KryptonTextBox txt_Search;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_Find;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_Counters;
        private ComponentFactory.Krypton.Toolkit.KryptonDataGridView gv_List;
        private ComponentFactory.Krypton.Toolkit.KryptonPanel pn_Buttons;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_New;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_Open;
        private ComponentFactory.Krypton.Toolkit.KryptonButton btn_Delete;
        private ComponentFactory.Krypton.Toolkit.KryptonLabel lbl_Hint;
    }
}
