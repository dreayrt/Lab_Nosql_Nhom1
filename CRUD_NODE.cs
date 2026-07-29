using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using huit_nhom1_Neoj4.Model;
using huit_nhom1_Neoj4.Services;

namespace huit_nhom1_Neoj4
{
    public partial class CRUD_NODE : Form
    {
        private readonly Neo4jConnection _neo4JConn;
        private readonly PersonService _personService;

        private TextBox txtName;
        private ComboBox cboGender;
        private TextBox txtBirth;
        private string _selectedOldName = string.Empty;
        private readonly List<string> _customPropertyKeys = new List<string>();
        private readonly Dictionary<string, Control> _dynamicInputControls = new Dictionary<string, Control>(StringComparer.OrdinalIgnoreCase);

        // Luxury Light Modern Palette (Tông Sáng Sang Trọng & Tinh Tế)
        private readonly Color ColorBgLight = Color.FromArgb(248, 250, 252);        // Slate 50 (Off-White Soft)
        private readonly Color ColorCardBg = Color.FromArgb(255, 255, 255);        // Pure Clean White
        private readonly Color ColorBorder = Color.FromArgb(226, 232, 240);        // Slate 200 (Border)
        private readonly Color ColorHeaderBg = Color.FromArgb(30, 41, 59);        // Deep Slate Navy `#1E293B`
        private readonly Color ColorTextDark = Color.FromArgb(15, 23, 42);         // Slate 900 (Crisp Dark Text)
        private readonly Color ColorTextMuted = Color.FromArgb(71, 85, 105);       // Slate 600

        private readonly Color ColorAdd = Color.FromArgb(16, 185, 129);            // Emerald Green `#10B981`
        private readonly Color ColorAddHover = Color.FromArgb(5, 150, 105);
        private readonly Color ColorUpdate = Color.FromArgb(245, 158, 11);         // Amber Gold `#F59E0B`
        private readonly Color ColorUpdateHover = Color.FromArgb(217, 119, 6);
        private readonly Color ColorDelete = Color.FromArgb(239, 68, 68);          // Rose Red `#EF4444`
        private readonly Color ColorDeleteHover = Color.FromArgb(220, 38, 38);
        private readonly Color ColorPrimary = Color.FromArgb(79, 70, 229);         // Royal Indigo `#4F46E5`
        private readonly Color ColorPrimaryHover = Color.FromArgb(67, 56, 202);

        public CRUD_NODE()
        {
            InitializeComponent();

            try
            {
                _neo4JConn = new Neo4jConnection();
                _personService = new PersonService(_neo4JConn.Driver);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Neo4j: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            RestructureFormLayout();
            ApplyLuxuryLightTheme();
            SetupInputControls();
            SetupEvents();
        }

        private void RestructureFormLayout()
        {
            this.Controls.Clear();

            // 1. Top Header Bar
            panel1.Dock = DockStyle.Top;
            panel1.Height = 60;
            panel1.Padding = new Padding(15, 8, 15, 8);

            // 2. Node Label Bar
            panel2.Dock = DockStyle.Top;
            panel2.Height = 55;
            panel2.Padding = new Padding(20, 8, 20, 8);

            // 3. Input Controls Card
            panel4.Dock = DockStyle.Top;
            panel4.Height = 110;
            panel4.Padding = new Padding(20, 10, 20, 10);

            // 4. Attribute Buttons Panel
            panel7.Dock = DockStyle.Top;
            panel7.Height = 58;
            panel7.Padding = new Padding(20, 6, 20, 6);

            // 5. DataGridView 1 Panel
            panel6.Dock = DockStyle.Top;
            panel6.Height = 180;
            panel6.Padding = new Padding(20, 8, 20, 8);

            // 6. Action Buttons Panel
            panel8.Dock = DockStyle.Top;
            panel8.Height = 58;
            panel8.Padding = new Padding(20, 6, 20, 6);

            // 7. Search Bar Panel
            panel9.Dock = DockStyle.Top;
            panel9.Height = 75;
            panel9.Padding = new Padding(20, 8, 20, 8);

            // 8. Status Bar Panel (Thêm vào đáy)
            panel13.Dock = DockStyle.Bottom;
            panel13.Height = 40;
            panel13.Padding = new Padding(20, 6, 20, 6);

            // 9. DataGridView 2 Panel (Chiếm phần còn lại)
            panel12.Dock = DockStyle.Fill;
            panel12.Padding = new Padding(20, 8, 20, 8);

            this.Controls.Add(panel12);
            this.Controls.Add(panel9);
            this.Controls.Add(panel8);
            this.Controls.Add(panel6);
            this.Controls.Add(panel7);
            this.Controls.Add(panel4);
            this.Controls.Add(panel2);
            this.Controls.Add(panel1);
            this.Controls.Add(panel13);
        }

        private void ApplyLuxuryLightTheme()
        {
            // Form Properties
            this.BackColor = ColorBgLight;
            this.ForeColor = ColorTextDark;
            this.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            this.Size = new Size(1300, 960);
            this.StartPosition = FormStartPosition.CenterScreen;

            // 1. Header Bar (Deep Navy Accent Bar)
            panel1.BackColor = ColorHeaderBg;
            label1.Text = "⚡ HỆ THỐNG QUẢN LÝ NODE - NEO4J GRAPH DATABASE";
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Dock = DockStyle.Fill;

            // 2. Node Label Bar
            panel2.BackColor = ColorCardBg;
            tableLayoutPanel1.Controls.Clear();
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.ColumnStyles.Clear();
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Clear();
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            label2.Text = "NHÃN NODE (LABEL):";
            label2.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            label2.ForeColor = ColorTextDark;
            label2.TextAlign = ContentAlignment.MiddleLeft;

            textBox1.Text = "Person";
            textBox1.ReadOnly = false;
            textBox1.BackColor = ColorCardBg;
            textBox1.ForeColor = ColorTextDark;
            textBox1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await LoadDataToGridAsync();
                }
            };

            tableLayoutPanel1.Controls.Add(label2, 0, 0);
            tableLayoutPanel1.Controls.Add(textBox1, 1, 0);

            // 3. Attribute Action Buttons Panel (panel7)
            panel7.BackColor = ColorBgLight;
            tableLayoutPanel2.Controls.Clear();
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.ColumnStyles.Clear();
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Clear();
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            button1.Text = "✨ THÊM THUỘC TÍNH MỚI (PROPERTIES)";
            button1.Margin = new Padding(0, 0, 8, 0);
            AttachModernButtonAnimation(button1, ColorPrimary, ColorPrimaryHover, Color.FromArgb(55, 48, 163), Color.White);

            button2.Text = "🗑️ XÓA THUỘC TÍNH (PROPERTIES)";
            button2.Margin = new Padding(8, 0, 0, 0);
            button2.Visible = true;
            AttachModernButtonAnimation(button2, Color.FromArgb(241, 245, 249), Color.FromArgb(226, 232, 240), Color.FromArgb(203, 213, 225), ColorTextDark);

            tableLayoutPanel2.Controls.Add(button1, 0, 0);
            tableLayoutPanel2.Controls.Add(button2, 1, 0);

            // 4. Main CRUD Buttons Panel (panel8)
            panel8.BackColor = ColorBgLight;
            tableLayoutPanel3.Controls.Clear();
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.ColumnCount = 4;
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.ColumnStyles.Clear();
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel3.RowStyles.Clear();
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            button3.Text = "➕ THÊM NODE";
            button3.Margin = new Padding(0, 0, 6, 0);
            AttachModernButtonAnimation(button3, ColorAdd, ColorAddHover, Color.FromArgb(4, 120, 87), Color.White);

            button4.Text = "✏️ CẬP NHẬT";
            button4.Margin = new Padding(4, 0, 4, 0);
            AttachModernButtonAnimation(button4, ColorUpdate, ColorUpdateHover, Color.FromArgb(180, 83, 9), Color.White);

            button5.Text = "🗑️ XÓA NODE";
            button5.Margin = new Padding(4, 0, 4, 0);
            AttachModernButtonAnimation(button5, ColorDelete, ColorDeleteHover, Color.FromArgb(185, 28, 28), Color.White);

            button6.Text = "🔄 LÀM MỚI";
            button6.Margin = new Padding(6, 0, 0, 0);
            AttachModernButtonAnimation(button6, ColorPrimary, ColorPrimaryHover, Color.FromArgb(55, 48, 163), Color.White);

            tableLayoutPanel3.Controls.Add(button3, 0, 0);
            tableLayoutPanel3.Controls.Add(button4, 1, 0);
            tableLayoutPanel3.Controls.Add(button5, 2, 0);
            tableLayoutPanel3.Controls.Add(button6, 3, 0);

            // 5. Search Bar Panel (panel9)
            panel9.BackColor = ColorBgLight;
            panel9.Controls.Clear();

            TableLayoutPanel searchLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = ColorCardBg,
                Padding = new Padding(12, 6, 12, 6)
            };
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280F));
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            searchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            searchLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            label4.Text = "🔍 TÌM KIẾM NODE PERSON:";
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label4.ForeColor = ColorTextDark;
            label4.TextAlign = ContentAlignment.MiddleLeft;
            label4.Dock = DockStyle.Fill;

            textBox2.BackColor = ColorCardBg;
            textBox2.ForeColor = ColorTextDark;
            textBox2.Font = new Font("Segoe UI", 12F);
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Dock = DockStyle.Fill;
            textBox2.Margin = new Padding(0, 4, 12, 4);

            button7.Text = "TÌM KIẾM";
            button7.Dock = DockStyle.Fill;
            button7.Margin = new Padding(0, 2, 0, 2);
            AttachModernButtonAnimation(button7, ColorPrimary, ColorPrimaryHover, Color.FromArgb(55, 48, 163), Color.White);

            searchLayout.Controls.Add(label4, 0, 0);
            searchLayout.Controls.Add(textBox2, 1, 0);
            searchLayout.Controls.Add(button7, 2, 0);
            panel9.Controls.Add(searchLayout);

            // 6. DataGrids Light Styling
            ApplyModernDataGridLightStyle(dataGridView1);
            ApplyModernDataGridLightStyle(dataGridView2);

            // 7. Status Bar
            panel13.BackColor = ColorCardBg;
            label5.Text = "TRẠNG THÁI HỆ THỐNG:";
            label5.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label5.ForeColor = ColorTextMuted;
            label5.TextAlign = ContentAlignment.MiddleLeft;

            label6.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            label6.ForeColor = ColorTextDark;
            label6.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void SetupInputControls()
        {
            panel4.Controls.Clear();
            panel4.BackColor = ColorCardBg;
            panel4.Padding = new Padding(15, 8, 15, 8);
            _dynamicInputControls.Clear();

            int totalFields = 3 + _customPropertyKeys.Count;
            int columnsPerRow = 3;
            int rowCount = (int)Math.Ceiling((double)totalFields / columnsPerRow);

            TableLayoutPanel inputLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = columnsPerRow,
                RowCount = rowCount * 2,
                BackColor = ColorCardBg,
                AutoSize = true
            };

            for (int c = 0; c < columnsPerRow; c++)
            {
                inputLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            }

            for (int r = 0; r < rowCount; r++)
            {
                inputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
                inputLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            }

            var fields = new List<Tuple<Control, Control, string>>();

            Label lblName = new Label
            {
                Text = "Họ & Tên (name):",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = ColorTextDark
            };
            txtName = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12F, FontStyle.Regular),
                BackColor = ColorCardBg,
                ForeColor = ColorTextDark,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 2, 12, 0)
            };
            fields.Add(Tuple.Create((Control)lblName, (Control)txtName, "Name"));

            Label lblGender = new Label
            {
                Text = "Giới tính (gender):",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = ColorTextDark
            };
            cboGender = new ComboBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12F, FontStyle.Regular),
                BackColor = ColorCardBg,
                ForeColor = ColorTextDark,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDown,
                Margin = new Padding(0, 2, 12, 0)
            };
            cboGender.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });
            fields.Add(Tuple.Create((Control)lblGender, (Control)cboGender, "Gender"));

            Label lblBirth = new Label
            {
                Text = "Năm sinh (birth):",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = ColorTextDark
            };
            txtBirth = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12F, FontStyle.Regular),
                BackColor = ColorCardBg,
                ForeColor = ColorTextDark,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 2, 0, 0)
            };
            fields.Add(Tuple.Create((Control)lblBirth, (Control)txtBirth, "Birth"));

            foreach (string propKey in _customPropertyKeys)
            {
                Label lblCustom = new Label
                {
                    Text = $"{propKey}:",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.BottomLeft,
                    Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                    ForeColor = ColorTextDark
                };
                TextBox txtCustom = new TextBox
                {
                    Name = propKey,
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 12F, FontStyle.Regular),
                    BackColor = ColorCardBg,
                    ForeColor = ColorTextDark,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(0, 2, 12, 0)
                };
                _dynamicInputControls[propKey] = txtCustom;
                fields.Add(Tuple.Create((Control)lblCustom, (Control)txtCustom, propKey));
            }

            for (int i = 0; i < fields.Count; i++)
            {
                int col = i % columnsPerRow;
                int labelRow = (i / columnsPerRow) * 2;
                int controlRow = labelRow + 1;

                inputLayout.Controls.Add(fields[i].Item1, col, labelRow);
                inputLayout.Controls.Add(fields[i].Item2, col, controlRow);
            }

            panel4.Controls.Add(inputLayout);
            panel4.Height = Math.Min(320, 30 + rowCount * 76);
            panel4.AutoScroll = true;

            UpdateStatus("Hệ thống đã cập nhật đầy đủ các thuộc tính và giao diện nhập liệu.", true);
        }

        private void ApplyModernDataGridLightStyle(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.BackgroundColor = ColorCardBg;
            grid.GridColor = Color.FromArgb(148, 163, 184); // Slate 400 - Sharp, crisp grid lines
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToResizeRows = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 6, 10, 6);
            grid.ColumnHeadersHeight = 44;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            grid.DefaultCellStyle.BackColor = ColorCardBg;
            grid.DefaultCellStyle.ForeColor = ColorTextDark;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            grid.DefaultCellStyle.SelectionBackColor = ColorPrimary;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.DefaultCellStyle.Padding = new Padding(10, 6, 10, 6);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.AlternatingRowsDefaultCellStyle.ForeColor = ColorTextDark;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = ColorPrimary;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;

            grid.RowTemplate.Height = 38;
        }

        private void AttachModernButtonAnimation(Button btn, Color baseColor, Color hoverColor, Color clickColor, Color textColor)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = baseColor;
            btn.ForeColor = textColor;
            btn.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;

            Timer animTimer = new Timer { Interval = 12 };
            Color targetColor = baseColor;
            Color currentColor = baseColor;

            animTimer.Tick += (s, e) =>
            {
                int r = InterpolateColor(currentColor.R, targetColor.R);
                int g = InterpolateColor(currentColor.G, targetColor.G);
                int b = InterpolateColor(currentColor.B, targetColor.B);

                currentColor = Color.FromArgb(r, g, b);
                btn.BackColor = currentColor;

                if (currentColor.ToArgb() == targetColor.ToArgb())
                {
                    animTimer.Stop();
                }
            };

            btn.MouseEnter += (s, e) =>
            {
                targetColor = hoverColor;
                animTimer.Start();
            };

            btn.MouseLeave += (s, e) =>
            {
                targetColor = baseColor;
                animTimer.Start();
            };

            btn.MouseDown += (s, e) =>
            {
                btn.BackColor = clickColor;
            };

            btn.MouseUp += (s, e) =>
            {
                btn.BackColor = hoverColor;
            };
        }

        private int InterpolateColor(int current, int target)
        {
            int diff = target - current;
            if (Math.Abs(diff) <= 3) return target;
            return current + diff / 3;
        }

        private string GetCurrentNodeLabel()
        {
            return string.IsNullOrWhiteSpace(textBox1.Text) ? "Person" : textBox1.Text.Trim();
        }

        private void SetupEvents()
        {
            this.Load += async (s, e) => await LoadDataToGridAsync();

            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
            dataGridView1.CellClick += DataGridView1_CellClick;
            dataGridView2.SelectionChanged += DataGridView1_SelectionChanged;
            dataGridView2.CellClick += DataGridView1_CellClick;

            button1.Click += async (s, e) => await BtnAddProperty_Click();
            button2.Click += async (s, e) => await BtnRemoveProperty_Click();

            button3.Click += async (s, e) => await BtnAddNode_Click();
            button4.Click += async (s, e) => await BtnUpdate_Click();
            button5.Click += async (s, e) => await BtnDelete_Click();
            button6.Click += async (s, e) => await BtnRefresh_Click();
            button7.Click += async (s, e) => await BtnSearch_Click();
        }

        private async Task LoadDataToGridAsync()
        {
            try
            {
                string label = GetCurrentNodeLabel();
                UpdateStatus($"Đang tải danh sách node '{label}' từ Neo4j...", false);
                var list = await _personService.GetAllPersonsAsync(label);

                var discoveredKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var p in list)
                {
                    if (p.CustomProperties != null)
                    {
                        foreach (var key in p.CustomProperties.Keys)
                        {
                            discoveredKeys.Add(key);
                        }
                    }
                }
                bool layoutChanged = false;
                foreach (var key in discoveredKeys)
                {
                    if (!_customPropertyKeys.Contains(key, StringComparer.OrdinalIgnoreCase))
                    {
                        _customPropertyKeys.Add(key);
                        layoutChanged = true;
                    }
                }
                if (layoutChanged)
                {
                    SetupInputControls();
                }

                var dataTable = BuildPersonDataTable(list);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = dataTable;
                ConfigureGridColumns(dataGridView1);

                dataGridView2.DataSource = null;
                dataGridView2.DataSource = dataTable.Copy();
                ConfigureGridColumns(dataGridView2);

                UpdateStatus($"Đã tải thành công {list.Count} nodes '{label}' từ Neo4j.", true);
            }
            catch (Exception ex)
            {
                UpdateStatus("Lỗi khi tải dữ liệu: " + ex.Message, false);
                MessageBox.Show("Không thể kết nối hoặc tải dữ liệu từ Neo4j: " + ex.Message, "Lỗi Neo4j", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataTable BuildPersonDataTable(List<Person> list)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Gender", typeof(string));
            dt.Columns.Add("Birth", typeof(string));

            foreach (var key in _customPropertyKeys)
            {
                if (!dt.Columns.Contains(key))
                {
                    dt.Columns.Add(key, typeof(string));
                }
            }

            foreach (var p in list)
            {
                DataRow row = dt.NewRow();
                row["Name"] = p.Name ?? "";
                row["Gender"] = p.Gender ?? "";
                row["Birth"] = p.Birth ?? "";

                foreach (var key in _customPropertyKeys)
                {
                    if (p.CustomProperties != null && p.CustomProperties.TryGetValue(key, out var val))
                    {
                        row[key] = val ?? "";
                    }
                    else
                    {
                        row[key] = "";
                    }
                }
                dt.Rows.Add(row);
            }

            return dt;
        }

        private void ConfigureGridColumns(DataGridView grid)
        {
            if (grid.Columns["Name"] != null) grid.Columns["Name"].HeaderText = "Họ & Tên (name)";
            if (grid.Columns["Gender"] != null) grid.Columns["Gender"].HeaderText = "Giới Tính (gender)";
            if (grid.Columns["Birth"] != null) grid.Columns["Birth"].HeaderText = "Năm Sinh (birth)";

            foreach (var key in _customPropertyKeys)
            {
                if (grid.Columns[key] != null)
                {
                    grid.Columns[key].HeaderText = key;
                }
            }

            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            PopulateInputsFromSelectedRow(sender as DataGridView);
        }

        private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            PopulateInputsFromSelectedRow(sender as DataGridView);
        }

        private void PopulateInputsFromSelectedRow(DataGridView grid = null)
        {
            DataGridView targetGrid = grid ?? dataGridView1;
            if (targetGrid.CurrentRow != null && targetGrid.CurrentRow.DataBoundItem is DataRowView drv)
            {
                txtName.Text = drv["Name"]?.ToString() ?? "";
                cboGender.Text = drv["Gender"]?.ToString() ?? "";
                txtBirth.Text = drv["Birth"]?.ToString() ?? "";
                _selectedOldName = drv["Name"]?.ToString() ?? "";

                foreach (var kvp in _dynamicInputControls)
                {
                    string key = kvp.Key;
                    if (drv.DataView.Table.Columns.Contains(key))
                    {
                        kvp.Value.Text = drv[key]?.ToString() ?? "";
                    }
                    else
                    {
                        kvp.Value.Text = "";
                    }
                }
            }
        }

        private async Task BtnAddProperty_Click()
        {
            using (var dlg = new AddPropertyDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    string propName = dlg.PropertyName.Trim();
                    string defaultValue = dlg.DefaultValue.Trim();

                    if (string.IsNullOrWhiteSpace(propName))
                    {
                        MessageBox.Show("Vui lòng nhập tên thuộc tính (Nhãn / Label)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (_customPropertyKeys.Contains(propName, StringComparer.OrdinalIgnoreCase) ||
                        string.Equals(propName, "Name", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(propName, "Gender", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(propName, "Birth", StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show($"Thuộc tính / Nhãn '{propName}' đã tồn tại trong hệ thống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    try
                    {
                        UpdateStatus($"Đang thêm thuộc tính '{propName}' vào các node Neo4j...", false);
                        await _personService.AddPropertyToAllPersonsAsync(propName, defaultValue, GetCurrentNodeLabel());

                        _customPropertyKeys.Add(propName);
                        SetupInputControls();
                        await LoadDataToGridAsync();

                        UpdateStatus($"Đã thêm thành công thuộc tính '{propName}' và cập nhật giao diện!", true);
                        MessageBox.Show($"Đã thêm thành công thuộc tính mới:\n• Nhãn / Tên thuộc tính: {propName}\n• Giá trị mặc định: {(string.IsNullOrEmpty(defaultValue) ? "(Trống)" : defaultValue)}\n\nGiao diện đã tự động cập nhật thêm Label và TextBox tương ứng!", "Thêm thuộc tính thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        UpdateStatus("Lỗi khi thêm thuộc tính mới: " + ex.Message, false);
                        MessageBox.Show("Lỗi khi thêm thuộc tính vào Neo4j: " + ex.Message, "Lỗi Neo4j", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private async Task BtnRemoveProperty_Click()
        {
            if (_customPropertyKeys.Count == 0)
            {
                MessageBox.Show("Hiện tại chưa có thuộc tính tùy chỉnh nào để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dlg = new RemovePropertyDialog(_customPropertyKeys))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    string propName = dlg.SelectedProperty;
                    if (string.IsNullOrWhiteSpace(propName)) return;

                    var confirm = MessageBox.Show($"Bạn có chắc chắn muốn xóa thuộc tính '{propName}' khỏi tất cả các Node không?", "Xác nhận xóa thuộc tính", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirm != DialogResult.Yes) return;

                    try
                    {
                        UpdateStatus($"Đang xóa thuộc tính '{propName}' khỏi Neo4j...", false);
                        await _personService.RemovePropertyFromAllPersonsAsync(propName, GetCurrentNodeLabel());

                        _customPropertyKeys.RemoveAll(k => string.Equals(k, propName, StringComparison.OrdinalIgnoreCase));
                        SetupInputControls();
                        await LoadDataToGridAsync();

                        UpdateStatus($"Đã xóa thành công thuộc tính '{propName}'!", true);
                        MessageBox.Show($"Đã xóa thành công thuộc tính '{propName}' khỏi hệ thống và cập nhật lại giao diện!", "Thông báo thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        UpdateStatus("Lỗi khi xóa thuộc tính: " + ex.Message, false);
                        MessageBox.Show("Lỗi khi xóa thuộc tính trong Neo4j: " + ex.Message, "Lỗi Neo4j", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private async Task BtnAddNode_Click()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Vui lòng nhập thông tin Họ tên (name) trước khi thêm Node!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            try
            {
                var person = new Person
                {
                    Name = txtName.Text.Trim(),
                    Gender = cboGender.Text.Trim(),
                    Birth = txtBirth.Text.Trim()
                };

                foreach (var kvp in _dynamicInputControls)
                {
                    person.CustomProperties[kvp.Key] = kvp.Value.Text.Trim();
                }

                await _personService.AddPersonAsync(person, GetCurrentNodeLabel());
                UpdateStatus($"Đã thêm Node '{person.Name}' (Nhãn: {GetCurrentNodeLabel()}) vào Neo4j!", true);
                MessageBox.Show($"Thêm thành công Node '{person.Name}'!", "Thông báo thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearInputs();
                await LoadDataToGridAsync();
            }
            catch (Exception ex)
            {
                UpdateStatus("Lỗi khi thêm Node: " + ex.Message, false);
                MessageBox.Show("Lỗi khi thêm Node vào Neo4j: " + ex.Message, "Lỗi Neo4j", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task BtnUpdate_Click()
        {
            string oldName = string.IsNullOrEmpty(_selectedOldName) ? txtName.Text.Trim() : _selectedOldName;

            if (string.IsNullOrWhiteSpace(oldName))
            {
                MessageBox.Show("Vui lòng chọn Node cần cập nhật từ danh sách!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var person = new Person
                {
                    Name = txtName.Text.Trim(),
                    Gender = cboGender.Text.Trim(),
                    Birth = txtBirth.Text.Trim()
                };

                foreach (var kvp in _dynamicInputControls)
                {
                    person.CustomProperties[kvp.Key] = kvp.Value.Text.Trim();
                }

                await _personService.UpdatePersonAsync(oldName, person, GetCurrentNodeLabel());
                UpdateStatus($"Đã cập nhật thành công Node: '{person.Name}'", true);
                MessageBox.Show($"Cập nhật thành công thông tin Node: '{person.Name}'", "Thông báo thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadDataToGridAsync();
            }
            catch (Exception ex)
            {
                UpdateStatus("Lỗi khi cập nhật Node: " + ex.Message, false);
                MessageBox.Show("Lỗi khi cập nhật Node trong Neo4j: " + ex.Message, "Lỗi Neo4j", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task BtnDelete_Click()
        {
            string targetName = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(targetName))
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập Tên Node cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc chắn muốn xóa Node '{targetName}' khỏi cơ sở dữ liệu Neo4j?", "Xác nhận xóa Node", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                await _personService.DeletePersonAsync(targetName, GetCurrentNodeLabel());
                UpdateStatus($"Đã xóa thành công Node: '{targetName}'", true);
                MessageBox.Show($"Đã xóa thành công Node: '{targetName}'", "Thông báo thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearInputs();
                await LoadDataToGridAsync();
            }
            catch (Exception ex)
            {
                UpdateStatus("Lỗi khi xóa Node: " + ex.Message, false);
                MessageBox.Show("Lỗi khi xóa Node khỏi Neo4j: " + ex.Message, "Lỗi Neo4j", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task BtnRefresh_Click()
        {
            ClearInputs();
            textBox2.Text = "";
            await LoadDataToGridAsync();
            UpdateStatus("Đã làm mới dữ liệu toàn bộ từ Neo4j.", true);
        }

        private async Task BtnSearch_Click()
        {
            string kw = textBox2.Text.Trim();
            try
            {
                UpdateStatus($"Đang tìm kiếm node phù hợp với từ khóa '{kw}'...", false);
                var results = await _personService.SearchPersonsAsync(kw, GetCurrentNodeLabel());

                var dataTable = BuildPersonDataTable(results);
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = dataTable;
                ConfigureGridColumns(dataGridView1);

                dataGridView2.DataSource = null;
                dataGridView2.DataSource = dataTable.Copy();
                ConfigureGridColumns(dataGridView2);

                UpdateStatus($"Tìm thấy {results.Count} Node phù hợp với từ khóa '{kw}'.", true);
            }
            catch (Exception ex)
            {
                UpdateStatus("Lỗi khi tìm kiếm: " + ex.Message, false);
                MessageBox.Show("Lỗi khi tìm kiếm trong Neo4j: " + ex.Message, "Lỗi Neo4j", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtName.Text = "";
            cboGender.Text = "";
            txtBirth.Text = "";
            _selectedOldName = string.Empty;

            foreach (var ctrl in _dynamicInputControls.Values)
            {
                ctrl.Text = "";
            }
        }

        private void UpdateStatus(string message, bool isSuccess)
        {
            label6.Text = message;
            label6.ForeColor = isSuccess ? Color.FromArgb(5, 150, 105) : Color.FromArgb(220, 38, 38);
        }

        private void BtnReturnDashboard_Click(object sender, EventArgs e)
        {
            var dash = new DashBroad();
            dash.Show();
            this.Hide();
        }
    }

    public class AddPropertyDialog : Form
    {
        private TextBox txtPropertyName;
        private TextBox txtDefaultValue;
        private Button btnOK;
        private Button btnCancel;

        public string PropertyName => txtPropertyName.Text;
        public string DefaultValue => txtDefaultValue.Text;

        public AddPropertyDialog()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "✨ Thêm Thuộc Tính Mới Cho Node";
            this.Size = new Size(500, 270);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(248, 250, 252);
            this.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);

            Label lblTitle = new Label
            {
                Text = "NHẬP THÔNG TIN THUỘC TÍNH (NHÃN / LABEL) MỚI",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Bounds = new Rectangle(20, 15, 450, 25)
            };

            Label lblProp = new Label
            {
                Text = "Tên thuộc tính (Nhãn / Property Label):",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Bounds = new Rectangle(20, 50, 440, 22)
            };

            txtPropertyName = new TextBox
            {
                Bounds = new Rectangle(20, 75, 440, 30),
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblVal = new Label
            {
                Text = "Giá trị mặc định (Default Value - không bắt buộc):",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Bounds = new Rectangle(20, 115, 440, 22)
            };

            txtDefaultValue = new TextBox
            {
                Bounds = new Rectangle(20, 140, 440, 30),
                Font = new Font("Segoe UI", 11F),
                BorderStyle = BorderStyle.FixedSingle
            };

            btnOK = new Button
            {
                Text = "➕ THÊM THUỘC TÍNH",
                Bounds = new Rectangle(180, 185, 170, 38),
                BackColor = Color.FromArgb(16, 185, 129),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.OK
            };
            btnOK.FlatAppearance.BorderSize = 0;

            btnCancel = new Button
            {
                Text = "❌ HỦY",
                Bounds = new Rectangle(360, 185, 100, 38),
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.FromArgb(15, 23, 42),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblProp);
            this.Controls.Add(txtPropertyName);
            this.Controls.Add(lblVal);
            this.Controls.Add(txtDefaultValue);
            this.Controls.Add(btnOK);
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;

            this.Shown += (s, e) => txtPropertyName.Focus();
        }
    }

    public class RemovePropertyDialog : Form
    {
        private ComboBox cboProperties;
        private Button btnOK;
        private Button btnCancel;

        public string SelectedProperty => cboProperties.SelectedItem?.ToString() ?? "";

        public RemovePropertyDialog(List<string> properties)
        {
            InitializeComponent(properties);
        }

        private void InitializeComponent(List<string> properties)
        {
            this.Text = "🗑️ Xóa Thuộc Tính (Remove Property)";
            this.Size = new Size(460, 220);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(248, 250, 252);
            this.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);

            Label lblTitle = new Label
            {
                Text = "CHỌN THUỘC TÍNH CẦN XÓA KHỎI HỆ THỐNG",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Bounds = new Rectangle(20, 15, 400, 25)
            };

            Label lblProp = new Label
            {
                Text = "Thuộc tính tùy chỉnh:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Bounds = new Rectangle(20, 50, 400, 22)
            };

            cboProperties = new ComboBox
            {
                Bounds = new Rectangle(20, 75, 400, 30),
                Font = new Font("Segoe UI", 11F),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            if (properties != null && properties.Count > 0)
            {
                foreach (var p in properties)
                {
                    cboProperties.Items.Add(p);
                }
                cboProperties.SelectedIndex = 0;
            }

            btnOK = new Button
            {
                Text = "🗑️ XÓA THUỘC TÍNH",
                Bounds = new Rectangle(170, 130, 160, 36),
                BackColor = Color.FromArgb(239, 68, 68),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.OK
            };
            btnOK.FlatAppearance.BorderSize = 0;

            btnCancel = new Button
            {
                Text = "❌ HỦY",
                Bounds = new Rectangle(340, 130, 80, 36),
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.FromArgb(15, 23, 42),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                DialogResult = DialogResult.Cancel
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblProp);
            this.Controls.Add(cboProperties);
            this.Controls.Add(btnOK);
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }
    }
}
