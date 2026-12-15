using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using ComponentFactory.Krypton.Toolkit;

namespace Odin.Warehouse.Movements
{
    partial class frm_FloorLifeCalc : KryptonForm
    {
        private const string DateFormat = "dd.MM.yyyy HH:mm";

        private readonly DataGridView gvPeriods;
        private readonly Label lblTotal;

        public frm_FloorLifeCalc()
        {
            Text = "Floor Life Calculator";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(750, 460);
            MinimumSize = new Size(600, 350);
            PaletteMode = PaletteMode.Office2010Silver;

            var lblHint = new Label
            {
                Dock = DockStyle.Top,
                Height = 42,
                Padding = new Padding(8, 8, 8, 0),
                Text = "Выберите дату и время в каждой ячейке. " +
                       "Для добавления периода используйте последнюю пустую строку."
            };

            gvPeriods = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = true,
                AllowUserToDeleteRows = true,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersWidth = 30,
                SelectionMode = DataGridViewSelectionMode.CellSelect,
                MultiSelect = false
            };

            gvPeriods.Columns.Add(new DateTimePickerColumn
            {
                Name = "colStartDate",
                HeaderText = "Дата начала"
            });

            gvPeriods.Columns.Add(new DateTimePickerColumn
            {
                Name = "colStartTime",
                HeaderText = "Время начала"
            });

            gvPeriods.Columns.Add(new DateTimePickerColumn
            {
                Name = "colEndDate",
                HeaderText = "Дата окончания"
            });

            gvPeriods.Columns.Add(new DateTimePickerColumn
            {
                Name = "colEndTime",
                HeaderText = "Время окончания"
            });

            gvPeriods.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDuration",
                HeaderText = "Длительность",
                ReadOnly = true,
                SortMode = DataGridViewColumnSortMode.NotSortable
            });
            gvPeriods.CellEndEdit += gvPeriods_CellEndEdit;
            gvPeriods.RowsRemoved += gvPeriods_RowsRemoved;

            lblTotal = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 40,
                Padding = new Padding(8, 10, 8, 0),
                Text = "Итого: 0 дн. 00 ч. 00 мин."
            };

            var bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 46
            };

            var btnDelete = new Button
            {
                Text = "Удалить строку",
                AutoSize = true,
                Location = new Point(8, 8)
            };
            btnDelete.Click += btnDelete_Click;

            var btnClose = new Button
            {
                Text = "Закрыть",
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(640, 8)
            };
            btnClose.Click += delegate { Close(); };

            bottomPanel.Controls.Add(btnDelete);
            bottomPanel.Controls.Add(btnClose);

            Controls.Add(gvPeriods);
            Controls.Add(lblTotal);
            Controls.Add(bottomPanel);
            Controls.Add(lblHint);
        }

        private void gvPeriods_CellEndEdit(
            object sender,
            DataGridViewCellEventArgs e)
        {
            Recalculate();
        }

        private void gvPeriods_RowsRemoved(
            object sender,
            DataGridViewRowsRemovedEventArgs e)
        {
            Recalculate();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DataGridViewRow row = gvPeriods.CurrentRow;

            if (row == null || row.IsNewRow)
                return;

            gvPeriods.EndEdit();
            gvPeriods.Rows.Remove(row);
        }

        private void Recalculate()
        {
            decimal totalMinutes = 0;
            int invalidRows = 0;

            foreach (DataGridViewRow row in gvPeriods.Rows)
            {
                if (row.IsNewRow)
                    continue;

                string startDateText = Convert.ToString(
                    row.Cells["colStartDate"].Value).Trim();

                string startTimeText = Convert.ToString(
                    row.Cells["colStartTime"].Value).Trim();

                string endDateText = Convert.ToString(
                    row.Cells["colEndDate"].Value).Trim();

                string endTimeText = Convert.ToString(
                    row.Cells["colEndTime"].Value).Trim();

                row.ErrorText = "";
                row.Cells["colDuration"].Value = "";

                // Полностью пустую строку не считаем ошибкой.
                if (startDateText.Length == 0 &&
                    startTimeText.Length == 0 &&
                    endDateText.Length == 0 &&
                    endTimeText.Length == 0)
                {
                    continue;
                }

                DateTime startDate = DateTime.MinValue;
                DateTime startTime = DateTime.MinValue;
                DateTime endDate = DateTime.MinValue;
                DateTime endTime = DateTime.MinValue;

                bool isValid =
                    DateTime.TryParseExact(
                        startDateText,
                        "dd.MM.yyyy",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out startDate)
                    &&
                    DateTime.TryParseExact(
                        startTimeText,
                        "HH:mm",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out startTime)
                    &&
                    DateTime.TryParseExact(
                        endDateText,
                        "dd.MM.yyyy",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out endDate)
                    &&
                    DateTime.TryParseExact(
                        endTimeText,
                        "HH:mm",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out endTime);

                if (!isValid)
                {
                    row.ErrorText = "Выберите обе даты и оба значения времени.";
                    invalidRows++;
                    continue;
                }

                DateTime start = startDate.Date.Add(startTime.TimeOfDay);
                DateTime end = endDate.Date.Add(endTime.TimeOfDay);

                if (end <= start)
                {
                    row.ErrorText = "Дата и время окончания должны быть позже начала.";

                    invalidRows++;
                    continue;
                }

                TimeSpan duration = end - start;

                decimal minutes =
                    duration.Ticks / TimeSpan.TicksPerMinute;

                row.Cells["colDuration"].Value = FormatMinutes(minutes);
                totalMinutes += minutes;
            }

            lblTotal.Text = "Итого: " + FormatMinutes(totalMinutes);

            if (invalidRows > 0)
            {
                lblTotal.Text += "  |  Строк с ошибками: " + invalidRows + " — не включены в сумму";
            }
        }

        private static string FormatMinutes(decimal totalMinutes)
        {
            decimal days = decimal.Floor(totalMinutes / 1440);
            decimal hours = decimal.Floor((totalMinutes % 1440) / 60);
            decimal minutes = totalMinutes % 60;

            return string.Format(
                CultureInfo.InvariantCulture,
                "{0} дн. {1:00} ч. {2:00} мин.",
                days,
                hours,
                minutes);
        }
        internal class DateTimePickerColumn : DataGridViewColumn
        {
            public DateTimePickerColumn()
                : base(new DateTimePickerCell())
            {
                SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        internal class DateTimePickerCell : DataGridViewTextBoxCell
        {
            public override Type EditType
            {
                get { return typeof(DateTimePickerEditingControl); }
            }

            public override Type ValueType
            {
                get { return typeof(string); }
            }

            public override object DefaultNewRowValue
            {
                get { return null; }
            }

            public override void InitializeEditingControl(
                int rowIndex,
                object initialFormattedValue,
                DataGridViewCellStyle dataGridViewCellStyle)
            {
                base.InitializeEditingControl(
                    rowIndex,
                    initialFormattedValue,
                    dataGridViewCellStyle);

                var editor = DataGridView.EditingControl
                    as DateTimePickerEditingControl;

                if (editor == null)
                    return;

                bool isTimeColumn =
                    OwningColumn.Name == "colStartTime" ||
                    OwningColumn.Name == "colEndTime";

                editor.Configure(isTimeColumn, Convert.ToString(Value));
            }
        }

        internal class DateTimePickerEditingControl :
            DateTimePicker,
            IDataGridViewEditingControl
        {
            private DataGridView editingGrid;
            private bool valueChanged;
            private bool configuring;
            private bool isTime;
            private int rowIndex;

            public DateTimePickerEditingControl()
            {
                Format = DateTimePickerFormat.Custom;
            }

            public void Configure(bool timeColumn, string currentValue)
            {
                configuring = true;

                try
                {
                    isTime = timeColumn;

                    if (isTime)
                    {
                        CustomFormat = "HH':'mm";
                        ShowUpDown = true;
                    }
                    else
                    {
                        CustomFormat = "dd'.'MM'.'yyyy";
                        ShowUpDown = false;
                    }

                    string parseFormat = isTime
                        ? "HH:mm"
                        : "dd.MM.yyyy";

                    DateTime parsed;

                    if (DateTime.TryParseExact(
                        currentValue,
                        parseFormat,
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out parsed))
                    {
                        Value = parsed;
                    }
                    else
                    {
                        Value = DateTime.Now;
                    }

                    valueChanged = false;
                }
                finally
                {
                    configuring = false;
                }
            }

            public object EditingControlFormattedValue
            {
                get
                {
                    return Value.ToString(
                        isTime ? "HH:mm" : "dd.MM.yyyy",
                        CultureInfo.InvariantCulture);
                }
                set
                {
                }
            }

            public object GetEditingControlFormattedValue(
                DataGridViewDataErrorContexts context)
            {
                return EditingControlFormattedValue;
            }

            public void ApplyCellStyleToEditingControl(
                DataGridViewCellStyle dataGridViewCellStyle)
            {
                Font = dataGridViewCellStyle.Font;
            }

            public int EditingControlRowIndex
            {
                get { return rowIndex; }
                set { rowIndex = value; }
            }

            public bool EditingControlWantsInputKey(
                Keys keyData,
                bool dataGridViewWantsInputKey)
            {
                switch (keyData & Keys.KeyCode)
                {
                    case Keys.Left:
                    case Keys.Right:
                    case Keys.Up:
                    case Keys.Down:
                    case Keys.Home:
                    case Keys.End:
                    case Keys.PageUp:
                    case Keys.PageDown:
                        return true;

                    default:
                        return !dataGridViewWantsInputKey;
                }
            }

            public void PrepareEditingControlForEdit(bool selectAll)
            {
                if (editingGrid != null)
                {
                    valueChanged = true;
                    editingGrid.NotifyCurrentCellDirty(true);
                }
            }

            public bool RepositionEditingControlOnValueChange
            {
                get { return false; }
            }

            public DataGridView EditingControlDataGridView
            {
                get { return editingGrid; }
                set { editingGrid = value; }
            }

            public bool EditingControlValueChanged
            {
                get { return valueChanged; }
                set { valueChanged = value; }
            }

            public Cursor EditingPanelCursor
            {
                get { return Cursors.Default; }
            }

            protected override void OnValueChanged(EventArgs eventargs)
            {
                base.OnValueChanged(eventargs);

                if (configuring || editingGrid == null)
                    return;

                valueChanged = true;
                editingGrid.NotifyCurrentCellDirty(true);
            }
        }
    }
}