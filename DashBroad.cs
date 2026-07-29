using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using huit_nhom1_Neoj4.Model;
using huit_nhom1_Neoj4.Services;

namespace huit_nhom1_Neoj4
{
    public partial class DashBroad : Form
    {
        private Neo4jConnection _neo4JConn;
        private PersonService _personService;
        private RelationshipService _relService;

        private List<Person> _allPersons = new List<Person>();
        private List<Relationships> _allRels = new List<Relationships>();

        // Luxury Light Slate Palette
        private readonly Color ColorBg = Color.FromArgb(248, 250, 252);            // Slate 50
        private readonly Color ColorCard = Color.White;
        private readonly Color ColorBorder = Color.FromArgb(226, 232, 240);        // Slate 200
        private readonly Color ColorPrimary = Color.FromArgb(79, 70, 229);         // Indigo 600
        private readonly Color ColorPrimaryHover = Color.FromArgb(67, 56, 202);    // Indigo 700
        private readonly Color ColorSuccess = Color.FromArgb(16, 185, 129);        // Emerald 500
        private readonly Color ColorSuccessHover = Color.FromArgb(5, 150, 105);    // Emerald 600
        private readonly Color ColorWarning = Color.FromArgb(245, 158, 11);        // Amber 500
        private readonly Color ColorWarningHover = Color.FromArgb(217, 119, 6);    // Amber 600
        private readonly Color ColorTextDark = Color.FromArgb(15, 23, 42);         // Slate 900
        private readonly Color ColorTextMuted = Color.FromArgb(100, 116, 139);     // Slate 500

        public DashBroad()
        {
            InitializeComponent();
            ApplyLuxuryStyles();

            try
            {
                _neo4JConn = new Neo4jConnection();
                _personService = new PersonService(_neo4JConn.Driver);
                _relService = new RelationshipService(_neo4JConn.Driver);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Neo4j: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            SetupDataGrids();
            SetupEvents();

            this.Load += DashBroad_Load;
            this.FormClosed += (s, e) => Application.Exit();
        }

        private async void DashBroad_Load(object sender, EventArgs e)
        {
            await LoadDashboardDataAsync();
        }

        private void ApplyLuxuryStyles()
        {
            this.BackColor = ColorBg;
            panelHeader.BackColor = ColorCard;
            panelNav.BackColor = ColorCard;
            panelStatus.BackColor = ColorCard;

            labelTitle.ForeColor = ColorTextDark;
            lblNodesHeader.ForeColor = ColorTextDark;
            lblRelsHeader.ForeColor = ColorTextDark;
            lblStatus.ForeColor = ColorTextMuted;

            // Cards KPI
            StyleKPICard(panelCardNodes, lblCardNodesTitle, lblTotalNodes, ColorSuccess);
            StyleKPICard(panelCardRels, lblCardRelsTitle, lblTotalRels, ColorPrimary);
            StyleKPICard(panelCardTypes, lblCardTypesTitle, lblTotalTypes, ColorWarning);

            // Nút điều hướng
            StyleNavButton(btnNavNodes, ColorSuccess, ColorSuccessHover, "👤 Quản Lý Node (CRUD_NODE)");
            StyleNavButton(btnNavCreateRel, ColorWarning, ColorWarningHover, "🔗 Thiết Lập Mối Quan Hệ");
            StyleNavButton(btnNavLiveGraph, ColorPrimary, ColorPrimaryHover, "🌐 Mô Hình Đồ Thị Live");
            StyleNavButton(btnRefreshDashboard, Color.FromArgb(71, 85, 105), Color.FromArgb(51, 65, 85), "🔄 Làm Mới Dữ Liệu");
        }

        private void StyleKPICard(Panel card, Label title, Label value, Color accentColor)
        {
            card.BackColor = ColorCard;
            card.Padding = new Padding(16, 12, 16, 12);
            title.ForeColor = ColorTextMuted;
            value.ForeColor = accentColor;

            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(ColorBorder, 1.5f))
                {
                    g.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                }
            };
        }

        private void StyleNavButton(Button btn, Color normalColor, Color hoverColor, string text)
        {
            btn.Text = text;
            btn.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btn.BackColor = normalColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.MouseEnter += (s, e) => btn.BackColor = hoverColor;
            btn.MouseLeave += (s, e) => btn.BackColor = normalColor;
        }

        private void SetupDataGrids()
        {
            StyleGrid(dataGridViewNodes);
            StyleGrid(dataGridViewRels);

            dataGridViewNodes.Columns.Clear();
            dataGridViewNodes.Columns.Add("Name", "Tên Node (Người Dùng)");
            dataGridViewNodes.Columns.Add("Gender", "Giới Tính");
            dataGridViewNodes.Columns.Add("Birth", "Ngày Sinh");
            dataGridViewNodes.Columns["Name"].Width = 240;
            dataGridViewNodes.Columns["Gender"].Width = 140;
            dataGridViewNodes.Columns["Birth"].Width = 160;

            dataGridViewRels.Columns.Clear();
            dataGridViewRels.Columns.Add("StartNode", "Node Nguồn");
            dataGridViewRels.Columns.Add("RelType", "Loại Quan Hệ");
            dataGridViewRels.Columns.Add("EndNode", "Node Đích");
            dataGridViewRels.Columns["StartNode"].Width = 180;
            dataGridViewRels.Columns["RelType"].Width = 150;
            dataGridViewRels.Columns["EndNode"].Width = 180;
        }

        private void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = ColorCard;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = ColorBorder;
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = ColorTextDark;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 36;

            dgv.DefaultCellStyle.BackColor = ColorCard;
            dgv.DefaultCellStyle.ForeColor = ColorTextDark;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 231, 255);
            dgv.DefaultCellStyle.SelectionForeColor = ColorPrimary;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgv.RowTemplate.Height = 32;
            dgv.RowHeadersVisible = false;
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void SetupEvents()
        {
            btnRefreshDashboard.Click += async (s, e) => await LoadDashboardDataAsync();

            btnNavNodes.Click += (s, e) =>
            {
                var frm = new CRUD_NODE();
                frm.Show();
                this.Hide();
            };

            btnNavCreateRel.Click += (s, e) =>
            {
                var frm = new Create_Relationship();
                frm.Show();
                this.Hide();
            };

            btnNavLiveGraph.Click += (s, e) =>
            {
                var frm = new CRUD_Relationship();
                frm.Show();
                this.Hide();
            };

            btnSearch.BackColor = ColorPrimary;
            btnSearch.ForeColor = Color.White;
            btnSearch.FlatAppearance.BorderSize = 0;

            btnClearSearch.BackColor = ColorTextMuted;
            btnClearSearch.ForeColor = Color.White;
            btnClearSearch.FlatAppearance.BorderSize = 0;

            txtSearch.TextChanged += (s, e) => FilterDataGrids();
            btnSearch.Click += (s, e) => FilterDataGrids();
            btnClearSearch.Click += (s, e) =>
            {
                txtSearch.Text = "";
                txtSearch.Focus();
            };
        }

        private async Task LoadDashboardDataAsync()
        {
            if (_personService == null || _relService == null) return;
            lblStatus.Text = "Đang tổng hợp dữ liệu từ Neo4j...";

            try
            {
                _allPersons = await _personService.GetAllPersonsAsync();
                _allRels = await _relService.GetAllRelationshipsAsync();
                var types = await _relService.GetRelationshipTypesAsync();

                lblTotalNodes.Text = _allPersons.Count.ToString();
                lblTotalRels.Text = _allRels.Count.ToString();
                lblTotalTypes.Text = types.Count.ToString();

                FilterDataGrids();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Lỗi tải Dashboard: " + ex.Message;
            }
        }

        private void FilterDataGrids()
        {
            string keyword = (txtSearch.Text ?? "").Trim().ToLower();

            // Lọc bảng Nodes
            dataGridViewNodes.Rows.Clear();
            foreach (var p in _allPersons)
            {
                if (string.IsNullOrEmpty(keyword) ||
                    (p.Name != null && p.Name.ToLower().Contains(keyword)) ||
                    (p.Gender != null && p.Gender.ToLower().Contains(keyword)) ||
                    (p.Birth != null && p.Birth.ToLower().Contains(keyword)))
                {
                    dataGridViewNodes.Rows.Add(p.Name, p.Gender, p.Birth);
                }
            }

            // Lọc bảng Rels
            dataGridViewRels.Rows.Clear();
            foreach (var r in _allRels)
            {
                string typeStr = "[:" + r.Type + "]";
                if (string.IsNullOrEmpty(keyword) ||
                    (r.StartNodeId != null && r.StartNodeId.ToLower().Contains(keyword)) ||
                    (typeStr.ToLower().Contains(keyword)) ||
                    (r.EndNodeId != null && r.EndNodeId.ToLower().Contains(keyword)))
                {
                    dataGridViewRels.Rows.Add(r.StartNodeId, typeStr, r.EndNodeId);
                }
            }

            if (!string.IsNullOrEmpty(keyword))
            {
                lblStatus.Text = $"🔍 Kết quả tìm kiếm '{keyword}': Tìm thấy {dataGridViewNodes.Rows.Count}/{_allPersons.Count} Node | {dataGridViewRels.Rows.Count}/{_allRels.Count} Mối quan hệ";
            }
            else
            {
                lblStatus.Text = $"Đang hiển thị toàn bộ dữ liệu | Tổng số Node: {_allPersons.Count} | Mối quan hệ: {_allRels.Count} | Sẵn sàng";
            }
        }
    }
}
