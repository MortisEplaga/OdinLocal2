using ComponentFactory.Krypton.Toolkit;
using System;

namespace Odin.Warehouse.Movements
{
    public partial class frm_EditMSDBaking : KryptonForm
    {
        public frm_EditMSDBaking()
        {
            InitializeComponent();

            numericUpDown1.ValueChanged += ValidateInput;
            numericUpDown2.ValueChanged += ValidateInput;
            numericUpDown3.ValueChanged += ValidateInput;
            ValidateInput(null, EventArgs.Empty);
        } 

        public bool AllowMovement
        {
            get { return kryptonCheckBox1.Checked; }
            set { kryptonCheckBox1.Checked = value; }
        } 

        public string HeaderText
        {
            get { return this.Text; }
            set { this.Text = value; }
        }

        public int Days
        {
            get { return (int)numericUpDown1.Value; }
            set { numericUpDown1.Value = Math.Max(numericUpDown1.Minimum, Math.Min(numericUpDown1.Maximum, value)); }
        }

        public int Hours
        {
            get { return (int)numericUpDown2.Value; }
            set { numericUpDown2.Value = Math.Max(numericUpDown2.Minimum, Math.Min(numericUpDown2.Maximum, value)); }
        }

        public decimal Temperature
        {
            get { return numericUpDown3.Value; }
            set { numericUpDown3.Value = Math.Max(numericUpDown3.Minimum, Math.Min(numericUpDown3.Maximum, value)); }
        }

        public int SendEmail
        {
            get { return chk_SendEmail.Checked ? -1 : 0; }
            set { chk_SendEmail.Checked = value != 0; }
        }

        private void ValidateInput(object sender, EventArgs e)
        {
            btn_OK.Enabled = (numericUpDown1.Value > 0 || numericUpDown2.Value > 0);
        }
    }
}