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
    public partial class Create_Relationship : Form
    {
        private Neo4jConnection _neo4JConn;
        private RelationshipService _relService;
        private long _selectedRelId = -1;

        // Luxury Light Palette (Đồng bộ với CRUD_NODE)
        private readonly Color ColorBgLight = Color.FromArgb(248, 250, 252);        // Slate 50
        private readonly Color ColorCardBg = Color.FromArgb(255, 255, 255);         // White
        private readonly Color ColorBorder = Color.FromArgb(226, 232, 240);         // Slate 200
        private readonly Color ColorHeaderBg = Color.FromArgb(30, 41, 59);          // Deep Navy #1E293B
        private readonly Color ColorTextDark = Color.FromArgb(15, 23, 42);          // Slate 900
        private readonly Color ColorTextMuted = Color.FromArgb(71, 85, 105);        // Slate 600
        private readonly Color ColorAdd = Color.FromArgb(16, 185, 129);             // Emerald Green #10B981
        private readonly Color ColorAddHover = Color.FromArgb(5, 150, 105);
        private readonly Color ColorUpdate = Color.FromArgb(245, 158, 11);          // Amber Gold #F59E0B
        private readonly Color ColorUpdateHover = Color.FromArgb(217, 119, 6);
        private readonly Color ColorDelete = Color.FromArgb(239, 68, 68);           // Rose Red #EF4444
        private readonly Color ColorDeleteHover = Color.FromArgb(220, 38, 38);
        private readonly Color ColorPrimary = Color.FromArgb(79, 70, 229);          // Royal Indigo #4F46E5
        private readonly Color ColorPrimaryHover = Color.FromArgb(67, 56, 202);

        public Create_Relationship()
        {
            InitializeComponent();

            try
            {
                _neo4JConn = new Neo4jConnection();
                _relService = new RelationshipService(_neo4JConn.Driver);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Neo4j: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ApplyLuxuryLightTheme();
            SetupGrids();
            SetupEvents();
            this.Load += Create_Relationship_Load;
        }

        private async void Create_Relationship_Load(object sender, EventArgs e)
        {
            await LoadAllNodesToComboBoxesAsync();
            await LoadRelationshipTypesAsync();
            await LoadDataToGridsAsync();
            ClearInputFields();
        }

        private void ApplyLuxuryLightTheme()
        {
            this.BackColor = ColorBgLight;

            // Tiêu đề form
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = ColorPrimary;
            label1.TextAlign = ContentAlignment.MiddleCenter;

            // Tiêu đề các phần
            var sectionLabels = new[] { label2, label5, label8, label9 };
            foreach (var lbl in sectionLabels)
            {
                lbl.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
                lbl.ForeColor = ColorTextDark;
            }

            // Sub-labels
            var subLabels = new[] { label4, label7 };
            foreach (var lbl in subLabels)
            {
                lbl.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                lbl.ForeColor = ColorTextMuted;
            }

            // Comboboxes (Node nguồn, Node đích, Loại quan hệ)
            var cboControls = new ComboBox[] { cboStartNode, cboEndNode, cboRelType };
            foreach (var cbo in cboControls)
            {
                cbo.Font = new Font("Segoe UI", 11F);
                cbo.BackColor = ColorCardBg;
                cbo.ForeColor = ColorTextDark;
                cbo.FlatStyle = FlatStyle.System;
            }

            // Setup AutoComplete cho cboStartNode và cboEndNode (gợi ý nhanh khi gõ)
            cboStartNode.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboStartNode.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboEndNode.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboEndNode.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboRelType.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboRelType.AutoCompleteSource = AutoCompleteSource.ListItems;

            // Styling cho Button
            StyleModernButton(button1, ColorPrimary, ColorPrimaryHover, "✨ Thêm loại quan hệ mới (vào ComboBox)");
            StyleModernButton(button2, ColorDelete, ColorDeleteHover, "🗑️ Xóa loại quan hệ (khỏi DB & ComboBox)");
            StyleModernButton(button3, ColorAdd, ColorAddHover, "➕ Tạo quan hệ");
            StyleModernButton(button4, ColorUpdate, ColorUpdateHover, "✏️ Cập nhật quan hệ");
            StyleModernButton(button5, ColorDelete, ColorDeleteHover, "🗑️ Xóa quan hệ");
            StyleModernButton(button6, ColorPrimary, ColorPrimaryHover, "🔄 Làm mới form");

            // Status bar
            label10.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            label10.ForeColor = ColorTextMuted;
            label11.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            label11.ForeColor = ColorPrimary;
            label11.Text = "Sẵn sàng";
        }

        private void StyleModernButton(Button btn, Color normalColor, Color hoverColor, string text)
        {
            btn.Text = text;
            btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btn.BackColor = normalColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            AttachModernButtonAnimation(btn, normalColor, hoverColor);
        }

        private void AttachModernButtonAnimation(Button btn, Color normalColor, Color hoverColor)
        {
            btn.MouseEnter += (s, e) => btn.BackColor = hoverColor;
            btn.MouseLeave += (s, e) => btn.BackColor = normalColor;
        }

        private void SetupGrids()
        {
            ApplyModernDataGridLightStyle(dataGridView1);
            ApplyModernDataGridLightStyle(dataGridView2);

            // Bảng 1: Thuộc tính mối quan hệ (Cho phép nhập trực tiếp thêm dòng mới như Excel)
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.Add("PropKey", "Tên thuộc tính (VD: since, role, weight, note)");
            dataGridView1.Columns.Add("PropValue", "Giá trị");
            dataGridView1.AllowUserToAddRows = true;
            dataGridView1.AllowUserToDeleteRows = true;
            dataGridView1.Columns[0].Width = 350;

            // Bảng 2: Danh sách mối quan hệ từ Neo4j
            dataGridView2.Columns.Clear();
            dataGridView2.Columns.Add("Id", "ID");
            dataGridView2.Columns.Add("StartNode", "Node nguồn");
            dataGridView2.Columns.Add("RelType", "Loại quan hệ");
            dataGridView2.Columns.Add("EndNode", "Node đích");
            dataGridView2.Columns.Add("PropertiesSummary", "Thuộc tính (Tóm tắt)");
            dataGridView2.Columns["Id"].Width = 60;
            dataGridView2.Columns["StartNode"].Width = 220;
            dataGridView2.Columns["RelType"].Width = 180;
            dataGridView2.Columns["EndNode"].Width = 220;
            dataGridView2.ReadOnly = true;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.MultiSelect = false;
        }

        private void ApplyModernDataGridLightStyle(DataGridView grid)
        {
            grid.BackgroundColor = ColorCardBg;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.GridColor = Color.FromArgb(148, 163, 184); // Slate 400 rõ nét

            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = ColorHeaderBg;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = ColorTextDark;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 231, 255);
            grid.DefaultCellStyle.SelectionForeColor = ColorPrimary;
            grid.DefaultCellStyle.Padding = new Padding(6, 4, 6, 4);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.AlternatingRowsDefaultCellStyle.ForeColor = ColorTextDark;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 231, 255);
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = ColorPrimary;

            grid.RowTemplate.Height = 36;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void SetupEvents()
        {
            button1.Click += ButtonAddRelTypeToComboBox_Click;
            button2.Click += ButtonRemoveRelTypeFromComboBox_Click;
            button3.Click += ButtonCreateRelationship_Click;
            button4.Click += ButtonUpdateRelationship_Click;
            button5.Click += ButtonDeleteRelationship_Click;
            button6.Click += ButtonRefresh_Click;

            dataGridView2.SelectionChanged += DataGridView2_SelectionChanged;
        }

        private async Task LoadAllNodesToComboBoxesAsync()
        {
            if (_relService == null) return;
            try
            {
                var nodeNames = await _relService.GetAllNodeNamesAsync();
                string currentStart = cboStartNode.Text;
                string currentEnd = cboEndNode.Text;

                cboStartNode.DataSource = new List<string>(nodeNames);
                cboEndNode.DataSource = new List<string>(nodeNames);

                if (!string.IsNullOrWhiteSpace(currentStart) && nodeNames.Contains(currentStart))
                    cboStartNode.Text = currentStart;
                else if (nodeNames.Count > 0)
                    cboStartNode.SelectedIndex = 0;

                if (!string.IsNullOrWhiteSpace(currentEnd) && nodeNames.Contains(currentEnd))
                    cboEndNode.Text = currentEnd;
                else if (nodeNames.Count > 0)
                    cboEndNode.SelectedIndex = Math.Min(1, nodeNames.Count - 1);
            }
            catch (Exception ex)
            {
                label11.Text = "Lỗi tải danh sách node: " + ex.Message;
                label11.ForeColor = ColorDelete;
            }
        }

        private async Task LoadRelationshipTypesAsync()
        {
            if (_relService == null) return;
            try
            {
                var types = await _relService.GetRelationshipTypesAsync();
                string current = cboRelType.Text;
                cboRelType.DataSource = new List<string>(types);
                if (!string.IsNullOrWhiteSpace(current) && types.Contains(current))
                {
                    cboRelType.Text = current;
                }
                else if (types.Count > 0)
                {
                    cboRelType.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                label11.Text = "Lỗi tải loại quan hệ: " + ex.Message;
                label11.ForeColor = ColorDelete;
            }
        }

        private async Task LoadDataToGridsAsync()
        {
            if (_relService == null) return;
            try
            {
                var relationships = await _relService.GetAllRelationshipsAsync();
                dataGridView2.Rows.Clear();

                foreach (var rel in relationships)
                {
                    string summary = string.Join(", ", rel.Properties.Select(p => $"{p.Key}: {p.Value}"));
                    dataGridView2.Rows.Add(rel.Id, rel.StartNodeId, rel.Type, rel.EndNodeId, summary);
                }

                label10.Text = $"Tổng số quan hệ: {relationships.Count}";
                label11.Text = "Đã tải dữ liệu từ Neo4j";
                label11.ForeColor = ColorAdd;
            }
            catch (Exception ex)
            {
                label11.Text = "Lỗi tải quan hệ: " + ex.Message;
                label11.ForeColor = ColorDelete;
            }
        }

        private void DataGridView2_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count == 0) return;
            var row = dataGridView2.SelectedRows[0];
            if (row.Cells["Id"].Value == null) return;

            long.TryParse(row.Cells["Id"].Value.ToString(), out _selectedRelId);

            string startNode = row.Cells["StartNode"].Value?.ToString() ?? "";
            string endNode = row.Cells["EndNode"].Value?.ToString() ?? "";
            string relType = row.Cells["RelType"].Value?.ToString() ?? "";

            cboStartNode.Text = startNode;
            cboEndNode.Text = endNode;
            cboRelType.Text = relType;

            // Nạp thuộc tính vào bảng dataGridView1
            string summary = row.Cells["PropertiesSummary"].Value?.ToString() ?? "";
            dataGridView1.Rows.Clear();
            if (!string.IsNullOrWhiteSpace(summary))
            {
                var pairs = summary.Split(new[] { ", " }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var p in pairs)
                {
                    var parts = p.Split(new[] { ": " }, 2, StringSplitOptions.None);
                    if (parts.Length == 2)
                    {
                        dataGridView1.Rows.Add(parts[0], parts[1]);
                    }
                    else if (parts.Length == 1)
                    {
                        dataGridView1.Rows.Add(parts[0], "");
                    }
                }
            }
        }

        private void ClearInputFields()
        {
            _selectedRelId = -1;
            dataGridView1.Rows.Clear();
            dataGridView2.ClearSelection();
            if (cboStartNode.Items.Count > 0) cboStartNode.SelectedIndex = 0;
            if (cboEndNode.Items.Count > 0) cboEndNode.SelectedIndex = Math.Min(1, cboEndNode.Items.Count - 1);
            if (cboRelType.Items.Count > 0) cboRelType.SelectedIndex = 0;
            label11.Text = "Sẵn sàng tạo mới hoặc cập nhật";
            label11.ForeColor = ColorPrimary;
        }

        private Dictionary<string, object> GetPropertiesFromGrid()
        {
            var dict = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                string key = row.Cells["PropKey"].Value?.ToString()?.Trim();
                string val = row.Cells["PropValue"].Value?.ToString()?.Trim() ?? "";
                if (!string.IsNullOrWhiteSpace(key))
                {
                    dict[key] = val;
                }
            }
            return dict;
        }

        // Thêm Loại Quan Hệ mới vào ComboBox (Load trực tiếp vào cboRelType theo yêu cầu)
        private void ButtonAddRelTypeToComboBox_Click(object sender, EventArgs e)
        {
            using (var dlg = new AddRelationshipTypeDialog())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    string newType = dlg.RelationshipType.Trim().ToUpper().Replace(" ", "_");
                    if (string.IsNullOrWhiteSpace(newType)) return;

                    var currentList = (cboRelType.DataSource as List<string>) ?? new List<string>();
                    if (!currentList.Contains(newType, StringComparer.OrdinalIgnoreCase))
                    {
                        currentList.Add(newType);
                        currentList.Sort();
                        cboRelType.DataSource = null;
                        cboRelType.DataSource = currentList;
                    }

                    cboRelType.SelectedItem = newType;
                    cboRelType.Text = newType;
                    label11.Text = $"Đã thêm loại quan hệ '{newType}' vào ComboBox và chọn sẵn!";
                    label11.ForeColor = ColorAdd;
                }
            }
        }

        // Xóa Loại Quan Hệ khỏi ComboBox
        private void ButtonRemoveRelTypeFromComboBox_Click(object sender, EventArgs e)
        {
            string selected = cboRelType.Text.Trim();
            if (string.IsNullOrWhiteSpace(selected)) return;

            var currentList = (cboRelType.DataSource as List<string>) ?? new List<string>();
            if (currentList.Contains(selected))
            {
                currentList.Remove(selected);
                cboRelType.DataSource = null;
                cboRelType.DataSource = currentList;
                if (currentList.Count > 0) cboRelType.SelectedIndex = 0;
                label11.Text = $"Đã xóa loại quan hệ '{selected}' khỏi ComboBox";
                label11.ForeColor = ColorDelete;
            }
            else
            {
                MessageBox.Show("Loại quan hệ này không có trong danh sách ComboBox.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void ButtonCreateRelationship_Click(object sender, EventArgs e)
        {
            string startNode = cboStartNode.Text.Trim();
            string endNode = cboEndNode.Text.Trim();
            string relType = cboRelType.Text.Trim();

            if (string.IsNullOrWhiteSpace(startNode) || string.IsNullOrWhiteSpace(endNode))
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập đầy đủ Node nguồn và Node đích từ ComboBox.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var props = GetPropertiesFromGrid();
                long newId = await _relService.CreateRelationshipAsync(startNode, endNode, relType, props);
                await LoadAllNodesToComboBoxesAsync();
                await LoadRelationshipTypesAsync();
                await LoadDataToGridsAsync();
                ClearInputFields();
                label11.Text = $"Tạo mối quan hệ mới thành công (ID: {newId})";
                label11.ForeColor = ColorAdd;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo mối quan hệ: " + ex.Message, "Lỗi Neo4j", MessageBoxButtons.OK, MessageBoxIcon.Error);
                label11.Text = "Lỗi tạo quan hệ";
                label11.ForeColor = ColorDelete;
            }
        }

        private async void ButtonUpdateRelationship_Click(object sender, EventArgs e)
        {
            string startNode = cboStartNode.Text.Trim();
            string endNode = cboEndNode.Text.Trim();
            string relType = cboRelType.Text.Trim();

            if (string.IsNullOrWhiteSpace(startNode) || string.IsNullOrWhiteSpace(endNode))
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập đầy đủ Node nguồn và Node đích ở trên để cập nhật/replace mối quan hệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var props = GetPropertiesFromGrid();
                bool ok = await _relService.UpdateRelationshipAsync(_selectedRelId, startNode, endNode, relType, props);
                if (ok)
                {
                    await LoadAllNodesToComboBoxesAsync();
                    await LoadRelationshipTypesAsync();
                    await LoadDataToGridsAsync();
                    ClearInputFields();
                    label11.Text = "Cập nhật / replace mối quan hệ thành công";
                    label11.ForeColor = ColorUpdate;
                    MessageBox.Show($"Đã cập nhật/replace thành công mối quan hệ giữa [{startNode}] và [{endNode}] với loại [:{relType}]!", "Cập nhật thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy Node nguồn hoặc Node đích trong Database Neo4j.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật mối quan hệ: " + ex.Message, "Lỗi Neo4j", MessageBoxButtons.OK, MessageBoxIcon.Error);
                label11.Text = "Lỗi cập nhật";
                label11.ForeColor = ColorDelete;
            }
        }

        private async void ButtonDeleteRelationship_Click(object sender, EventArgs e)
        {
            if (_selectedRelId == -1)
            {
                MessageBox.Show("Vui lòng chọn một mối quan hệ trong bảng dưới để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa mối quan hệ này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                bool ok = await _relService.DeleteRelationshipAsync(_selectedRelId);
                if (ok)
                {
                    await LoadAllNodesToComboBoxesAsync();
                    await LoadRelationshipTypesAsync();
                    await LoadDataToGridsAsync();
                    ClearInputFields();
                    label11.Text = "Đã xóa mối quan hệ thành công";
                    label11.ForeColor = ColorDelete;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa mối quan hệ: " + ex.Message, "Lỗi Neo4j", MessageBoxButtons.OK, MessageBoxIcon.Error);
                label11.Text = "Lỗi xóa quan hệ";
                label11.ForeColor = ColorDelete;
            }
        }

        private async void ButtonRefresh_Click(object sender, EventArgs e)
        {
            await LoadAllNodesToComboBoxesAsync();
            await LoadRelationshipTypesAsync();
            await LoadDataToGridsAsync();
            ClearInputFields();
            label11.Text = "Đã làm mới toàn bộ dữ liệu form";
            label11.ForeColor = ColorPrimary;
        }

        private void BtnOpenLiveGraph_Click(object sender, EventArgs e)
        {
            var graphForm = new CRUD_Relationship();
            graphForm.Show();
            this.Hide();
        }

        private void BtnReturnDashboard_Click(object sender, EventArgs e)
        {
            var dash = new DashBroad();
            dash.Show();
            this.Hide();
        }
    }

    // Modal Hộp thoại Thêm Loại Quan Hệ mới vào ComboBox
    public class AddRelationshipTypeDialog : Form
    {
        public string RelationshipType { get; private set; }

        private TextBox _txtType;
        private Button _btnOk;
        private Button _btnCancel;

        public AddRelationshipTypeDialog()
        {
            this.Text = "✨ Thêm Loại Quan Hệ Mới (Vào ComboBox)";
            this.Size = new Size(440, 220);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(248, 250, 252);
            this.Font = new Font("Segoe UI", 10F);

            var lblTitle = new Label
            {
                Text = "Nhập Tên Loại Quan Hệ Mới",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Bounds = new Rectangle(25, 15, 380, 30)
            };

            var lblName = new Label
            {
                Text = "Tên loại quan hệ (VD: FRIEND_OF, WORKS_AT, LOVES...):",
                Bounds = new Rectangle(25, 55, 380, 22),
                ForeColor = Color.FromArgb(71, 85, 105)
            };

            _txtType = new TextBox
            {
                Bounds = new Rectangle(25, 80, 375, 28),
                Font = new Font("Segoe UI", 11F)
            };

            _btnOk = new Button
            {
                Text = "✨ Thêm",
                Bounds = new Rectangle(180, 130, 105, 34),
                BackColor = Color.FromArgb(79, 70, 229),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _btnOk.FlatAppearance.BorderSize = 0;
            _btnOk.Click += BtnOk_Click;

            _btnCancel = new Button
            {
                Text = "Hủy",
                Bounds = new Rectangle(295, 130, 105, 34),
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _btnCancel.FlatAppearance.BorderSize = 0;
            _btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.Controls.AddRange(new Control[] { lblTitle, lblName, _txtType, _btnOk, _btnCancel });
            this.AcceptButton = _btnOk;
            this.CancelButton = _btnCancel;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            string type = _txtType.Text.Trim();
            if (string.IsNullOrWhiteSpace(type))
            {
                MessageBox.Show("Vui lòng nhập tên loại quan hệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RelationshipType = type;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
