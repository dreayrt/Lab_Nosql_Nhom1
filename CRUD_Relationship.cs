using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using huit_nhom1_Neoj4.Model;
using huit_nhom1_Neoj4.Services;

namespace huit_nhom1_Neoj4
{
    public partial class CRUD_Relationship : Form
    {
        private Neo4jConnection _neo4JConn;
        private RelationshipService _relService;
        private LiveGraphCanvas _graphCanvas;

        // Luxury Dark Theme Colors (Chuyên nghiệp cho Đồ thị Live)
        private readonly Color ColorBgDark = Color.FromArgb(15, 23, 42);           // Slate 900
        private readonly Color ColorHeaderDark = Color.FromArgb(30, 41, 59);       // Slate 800
        private readonly Color ColorPanelRight = Color.FromArgb(30, 41, 59);       // Slate 800
        private readonly Color ColorTextLight = Color.FromArgb(248, 250, 252);     // Slate 50
        private readonly Color ColorTextMuted = Color.FromArgb(148, 163, 184);     // Slate 400
        private readonly Color ColorPrimary = Color.FromArgb(79, 70, 229);         // Indigo
        private readonly Color ColorPrimaryHover = Color.FromArgb(99, 102, 241);
        private readonly Color ColorAccent = Color.FromArgb(16, 185, 129);          // Emerald Green
        private readonly Color ColorAccentHover = Color.FromArgb(5, 150, 105);

        public CRUD_Relationship()
        {
            InitializeComponent();
            ApplyLuxuryDarkTheme();

            // Khởi tạo Canvas Đồ Thị Live
            _graphCanvas = new LiveGraphCanvas
            {
                Dock = DockStyle.Fill
            };
            _graphCanvas.OnNodeSelected += GraphCanvas_OnNodeSelected;
            panelCanvasContainer.Controls.Add(_graphCanvas);

            try
            {
                _neo4JConn = new Neo4jConnection();
                _relService = new RelationshipService(_neo4JConn.Driver);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Neo4j: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            SetupEvents();
            SetupDataGridView();

            this.Load += CRUD_Relationship_Load;
        }

        private async void CRUD_Relationship_Load(object sender, EventArgs e)
        {
            await LoadGraphDataFromNeo4jAsync();
        }

        private void ApplyLuxuryDarkTheme()
        {
            this.BackColor = ColorBgDark;

            // Header & Toolbar
            panelHeader.BackColor = ColorHeaderDark;
            panelToolbar.BackColor = ColorHeaderDark;
            panelStatus.BackColor = ColorHeaderDark;
            panelRight.BackColor = ColorPanelRight;
            panelRightTop.BackColor = ColorPanelRight;

            labelTitle.ForeColor = Color.White;
            labelSearch.ForeColor = ColorTextLight;
            lblStatus.ForeColor = ColorTextMuted;

            lblRightTitle.ForeColor = ColorTextMuted;
            lblSelectedNodeName.ForeColor = Color.White;
            lblRelListHeader.ForeColor = ColorTextMuted;

            // Nút bấm
            StyleModernButton(btnReload, ColorPrimary, ColorPrimaryHover, "🔄 Tải lại từ Neo4j");
            StyleModernButton(btnTogglePhysics, ColorAccent, ColorAccentHover, "⚡ Physics: ĐANG BẬT");
            StyleModernButton(btnResetLayout, Color.FromArgb(71, 85, 105), Color.FromArgb(100, 116, 139), "🌟 Sắp xếp hình tròn");
            StyleModernButton(btnSwitchToCRUD, ColorPrimary, ColorPrimaryHover, "🛠️ Form Thiết Lập Mối Quan Hệ");
            StyleModernButton(btnOpenCreateRel, ColorAccent, ColorAccentHover, "➕ Quản lý / Thiết lập Quan hệ");
        }

        private void StyleModernButton(Button btn, Color normalColor, Color hoverColor, string text)
        {
            btn.Text = text;
            btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.BackColor = normalColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.MouseEnter += (s, e) => btn.BackColor = hoverColor;
            btn.MouseLeave += (s, e) => btn.BackColor = normalColor;
        }

        private void SetupDataGridView()
        {
            dataGridViewNodeRels.BackgroundColor = ColorPanelRight;
            dataGridViewNodeRels.BorderStyle = BorderStyle.None;
            dataGridViewNodeRels.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewNodeRels.GridColor = Color.FromArgb(51, 65, 85);
            dataGridViewNodeRels.EnableHeadersVisualStyles = false;

            dataGridViewNodeRels.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 23, 42);
            dataGridViewNodeRels.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridViewNodeRels.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewNodeRels.ColumnHeadersHeight = 36;

            dataGridViewNodeRels.DefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dataGridViewNodeRels.DefaultCellStyle.ForeColor = Color.White;
            dataGridViewNodeRels.DefaultCellStyle.SelectionBackColor = ColorPrimary;
            dataGridViewNodeRels.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridViewNodeRels.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dataGridViewNodeRels.RowTemplate.Height = 32;
            dataGridViewNodeRels.RowHeadersVisible = false;
            dataGridViewNodeRels.ReadOnly = true;
            dataGridViewNodeRels.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dataGridViewNodeRels.Columns.Clear();
            dataGridViewNodeRels.Columns.Add("RelType", "Quan hệ");
            dataGridViewNodeRels.Columns.Add("Partner", "Kết nối với Node");
            dataGridViewNodeRels.Columns["RelType"].Width = 130;
            dataGridViewNodeRels.Columns["Partner"].Width = 180;
        }

        private void SetupEvents()
        {
            btnReload.Click += async (s, e) => await LoadGraphDataFromNeo4jAsync();
            btnTogglePhysics.Click += BtnTogglePhysics_Click;
            btnResetLayout.Click += (s, e) => _graphCanvas.ArrangeInCircle();
            btnSwitchToCRUD.Click += (s, e) => OpenCreateRelationshipForm();
            btnOpenCreateRel.Click += (s, e) => OpenCreateRelationshipForm();
            cboSearchNode.SelectedIndexChanged += CboSearchNode_SelectedIndexChanged;
        }

        private void BtnTogglePhysics_Click(object sender, EventArgs e)
        {
            bool isOn = _graphCanvas.TogglePhysics();
            if (isOn)
            {
                btnTogglePhysics.Text = "⚡ Physics: ĐANG BẬT";
                btnTogglePhysics.BackColor = ColorAccent;
            }
            else
            {
                btnTogglePhysics.Text = "⏸️ Physics: TẠM DỪNG";
                btnTogglePhysics.BackColor = Color.FromArgb(239, 68, 68);
            }
        }

        private void OpenCreateRelationshipForm()
        {
            var frm = new Create_Relationship();
            frm.Show();
        }

        private void CboSearchNode_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = cboSearchNode.Text;
            if (string.IsNullOrWhiteSpace(selected)) return;

            var target = _graphCanvas.Nodes.FirstOrDefault(n => n.Label.Equals(selected, StringComparison.OrdinalIgnoreCase));
            if (target != null)
            {
                _graphCanvas.SelectNode(target);
            }
        }

        private async Task LoadGraphDataFromNeo4jAsync()
        {
            if (_relService == null) return;
            lblStatus.Text = "Đang truy vấn dữ liệu Đồ thị từ Neo4j...";
            try
            {
                var nodeNames = await _relService.GetAllNodeNamesAsync();
                var relationships = await _relService.GetAllRelationshipsAsync();

                // Nạp vào ComboBox tìm kiếm
                cboSearchNode.DataSource = new List<string>(nodeNames);
                if (cboSearchNode.Items.Count > 0) cboSearchNode.SelectedIndex = -1;

                // Chuẩn bị dữ liệu cho Canvas
                var nodes = new List<GraphNodeItem>();
                int index = 0;
                foreach (var name in nodeNames)
                {
                    nodes.Add(new GraphNodeItem
                    {
                        Id = index,
                        Label = name,
                        FillColor = GetLuxuryNodeColor(index),
                        Radius = 32f
                    });
                    index++;
                }

                var edges = new List<GraphEdgeItem>();
                foreach (var rel in relationships)
                {
                    var srcNode = nodes.FirstOrDefault(n => n.Label.Equals(rel.StartNodeId, StringComparison.OrdinalIgnoreCase));
                    var dstNode = nodes.FirstOrDefault(n => n.Label.Equals(rel.EndNodeId, StringComparison.OrdinalIgnoreCase));

                    if (srcNode != null && dstNode != null)
                    {
                        edges.Add(new GraphEdgeItem
                        {
                            Source = srcNode,
                            Target = dstNode,
                            RelType = rel.Type,
                            PropertiesSummary = string.Join(", ", rel.Properties.Select(p => $"{p.Key}={p.Value}"))
                        });
                    }
                }

                _graphCanvas.LoadGraph(nodes, edges);
                lblStatus.Text = $"Đã tải Đồ thị Neo4j | {nodes.Count} Node | {edges.Count} Mối quan hệ | Kéo thả node bằng chuột trái";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Lỗi tải đồ thị: " + ex.Message;
            }
        }

        private void GraphCanvas_OnNodeSelected(GraphNodeItem selected)
        {
            if (selected == null)
            {
                lblSelectedNodeName.Text = "(Chưa chọn Node)";
                dataGridViewNodeRels.Rows.Clear();
                return;
            }

            lblSelectedNodeName.Text = selected.Label;

            // Tìm toàn bộ các quan hệ đi đến hoặc đi ra từ node này
            dataGridViewNodeRels.Rows.Clear();
            foreach (var edge in _graphCanvas.Edges)
            {
                if (edge.Source == selected)
                {
                    dataGridViewNodeRels.Rows.Add("-> " + edge.RelType, edge.Target.Label);
                }
                else if (edge.Target == selected)
                {
                    dataGridViewNodeRels.Rows.Add("<- " + edge.RelType, edge.Source.Label);
                }
            }
        }

        private Color GetLuxuryNodeColor(int index)
        {
            var palette = new[]
            {
                Color.FromArgb(79, 70, 229),   // Indigo #4F46E5
                Color.FromArgb(16, 185, 129),  // Emerald #10B981
                Color.FromArgb(245, 158, 11),  // Amber #F59E0B
                Color.FromArgb(244, 63, 94),   // Rose #F43F5E
                Color.FromArgb(139, 92, 246),  // Violet #8B5CF6
                Color.FromArgb(6, 182, 212),   // Cyan #06B6D4
                Color.FromArgb(236, 72, 153),  // Pink #EC4899
                Color.FromArgb(59, 130, 246)   // Blue #3B82F6
            };
            return palette[index % palette.Length];
        }

        private void BtnReturnDashboard_Click(object sender, EventArgs e)
        {
            var dash = new DashBroad();
            dash.Show();
            this.Hide();
        }
    }

    // Các lớp dữ liệu cho Đồ thị Live
    public class GraphNodeItem
    {
        public long Id { get; set; }
        public string Label { get; set; }
        public PointF Position { get; set; }
        public PointF Velocity { get; set; }
        public float Radius { get; set; } = 32f;
        public Color FillColor { get; set; }
        public bool IsDragging { get; set; }
        public bool IsHovered { get; set; }
        public bool IsSelected { get; set; }
    }

    public class GraphEdgeItem
    {
        public GraphNodeItem Source { get; set; }
        public GraphNodeItem Target { get; set; }
        public string RelType { get; set; }
        public string PropertiesSummary { get; set; }
        public bool IsHovered { get; set; }
    }

    // Custom Canvas Đồ Thị Live (GDI+ DoubleBuffered 60 FPS + Force-Directed Physics)
    public class LiveGraphCanvas : Panel
    {
        public List<GraphNodeItem> Nodes { get; private set; } = new List<GraphNodeItem>();
        public List<GraphEdgeItem> Edges { get; private set; } = new List<GraphEdgeItem>();

        public GraphNodeItem SelectedNode { get; private set; }
        public GraphNodeItem HoveredNode { get; private set; }
        private GraphNodeItem _draggedNode;

        public event Action<GraphNodeItem> OnNodeSelected;

        private Timer _physicsTimer;
        private bool _isPhysicsEnabled = true;
        private float _zoom = 1.0f;

        public LiveGraphCanvas()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                          ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            this.BackColor = Color.FromArgb(15, 23, 42); // Slate 900
            this.Cursor = Cursors.Default;

            _physicsTimer = new Timer { Interval = 16 }; // ~60 FPS
            _physicsTimer.Tick += OnPhysicsTick;

            this.MouseDown += OnCanvasMouseDown;
            this.MouseMove += OnCanvasMouseMove;
            this.MouseUp += OnCanvasMouseUp;
            this.MouseWheel += OnCanvasMouseWheel;
        }

        public void LoadGraph(List<GraphNodeItem> nodes, List<GraphEdgeItem> edges)
        {
            Nodes = nodes;
            Edges = edges;
            ArrangeInCircle();
            if (_isPhysicsEnabled) _physicsTimer.Start();
            Invalidate();
        }

        public bool TogglePhysics()
        {
            _isPhysicsEnabled = !_isPhysicsEnabled;
            if (_isPhysicsEnabled) _physicsTimer.Start();
            else _physicsTimer.Stop();
            return _isPhysicsEnabled;
        }

        public void ArrangeInCircle()
        {
            if (Nodes.Count == 0) return;
            float centerX = Width / 2f;
            float centerY = Height / 2f;
            float radius = Math.Min(Width, Height) * 0.35f;

            for (int i = 0; i < Nodes.Count; i++)
            {
                double angle = i * (2 * Math.PI / Nodes.Count);
                float x = centerX + (float)(radius * Math.Cos(angle));
                float y = centerY + (float)(radius * Math.Sin(angle));
                Nodes[i].Position = new PointF(x, y);
                Nodes[i].Velocity = PointF.Empty;
            }
            Invalidate();
        }

        public void SelectNode(GraphNodeItem node)
        {
            foreach (var n in Nodes) n.IsSelected = false;
            if (node != null)
            {
                node.IsSelected = true;
                SelectedNode = node;
            }
            else
            {
                SelectedNode = null;
            }
            OnNodeSelected?.Invoke(SelectedNode);
            Invalidate();
        }

        private void OnPhysicsTick(object sender, EventArgs e)
        {
            if (Nodes.Count == 0 || Width == 0 || Height == 0) return;

            float centerX = Width / 2f;
            float centerY = Height / 2f;

            // 1. Lực đẩy Coulomb giữa tất cả các cặp node
            for (int i = 0; i < Nodes.Count; i++)
            {
                for (int j = i + 1; j < Nodes.Count; j++)
                {
                    var n1 = Nodes[i];
                    var n2 = Nodes[j];

                    float dx = n1.Position.X - n2.Position.X;
                    float dy = n1.Position.Y - n2.Position.Y;
                    float distSq = dx * dx + dy * dy;
                    if (distSq < 100f) distSq = 100f;

                    float dist = (float)Math.Sqrt(distSq);
                    float force = 180000f / distSq; // Lực đẩy mạnh giữa các node
                    float fx = (dx / dist) * force;
                    float fy = (dy / dist) * force;

                    if (!n1.IsDragging) n1.Velocity = new PointF(n1.Velocity.X + fx, n1.Velocity.Y + fy);
                    if (!n2.IsDragging) n2.Velocity = new PointF(n2.Velocity.X - fx, n2.Velocity.Y - fy);
                }
            }

            // 2. Lực hút lò xo Hooke dọc theo các mối quan hệ
            foreach (var edge in Edges)
            {
                var n1 = edge.Source;
                var n2 = edge.Target;
                if (n1 == n2) continue;

                float dx = n2.Position.X - n1.Position.X;
                float dy = n2.Position.Y - n1.Position.Y;
                float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                if (dist < 1f) dist = 1f;

                float restLength = 190f;
                float springForce = (dist - restLength) * 0.05f;
                float fx = (dx / dist) * springForce;
                float fy = (dy / dist) * springForce;

                if (!n1.IsDragging) n1.Velocity = new PointF(n1.Velocity.X + fx, n1.Velocity.Y + fy);
                if (!n2.IsDragging) n2.Velocity = new PointF(n2.Velocity.X - fx, n2.Velocity.Y - fy);
            }

            // 3. Lực hấp dẫn hướng về tâm màn hình
            foreach (var n in Nodes)
            {
                if (n.IsDragging) continue;
                float gx = (centerX - n.Position.X) * 0.006f;
                float gy = (centerY - n.Position.Y) * 0.006f;
                n.Velocity = new PointF(n.Velocity.X + gx, n.Velocity.Y + gy);

                // Cập nhật vị trí và áp dụng ma sát cản (damping 0.85f)
                float newVx = n.Velocity.X * 0.85f;
                float newVy = n.Velocity.Y * 0.85f;
                n.Velocity = new PointF(newVx, newVy);

                float nextX = n.Position.X + newVx;
                float nextY = n.Position.Y + newVy;

                // Giới hạn trong khuôn hình
                float margin = 60f;
                nextX = Math.Max(margin, Math.Min(Width - margin, nextX));
                nextY = Math.Max(margin, Math.Min(Height - margin, nextY));

                n.Position = new PointF(nextX, nextY);
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Nodes.Count == 0) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // 1. Vẽ các đường mũi tên mối quan hệ (Edges) trước
            foreach (var edge in Edges)
            {
                bool isConnectedToSelected = SelectedNode != null && (edge.Source == SelectedNode || edge.Target == SelectedNode);
                bool isHoveredEdge = HoveredNode != null && (edge.Source == HoveredNode || edge.Target == HoveredNode);

                Color lineColor = Color.FromArgb(100, 148, 163, 184); // Slate 400 mặc định
                float lineWidth = 1.8f;

                if (isConnectedToSelected || isHoveredEdge)
                {
                    lineColor = Color.FromArgb(245, 158, 11); // Amber sáng nổi bật
                    lineWidth = 3.0f;
                }

                using (var pen = new Pen(lineColor, lineWidth))
                {
                    // Vẽ mũi tên hướng về Target
                    pen.CustomEndCap = new AdjustableArrowCap(5, 5);
                    g.DrawLine(pen, edge.Source.Position, edge.Target.Position);
                }

                // Vẽ nhãn của mối quan hệ ở giữa đường nối
                float midX = (edge.Source.Position.X + edge.Target.Position.X) / 2f;
                float midY = (edge.Source.Position.Y + edge.Target.Position.Y) / 2f;
                string relText = $"[:{edge.RelType}]";

                using (var font = new Font("Segoe UI", 8.5F, FontStyle.Bold))
                {
                    var size = g.MeasureString(relText, font);
                    var badgeRect = new RectangleF(midX - size.Width / 2 - 6, midY - size.Height / 2 - 3, size.Width + 12, size.Height + 6);

                    using (var badgeBrush = new SolidBrush(Color.FromArgb(220, 30, 41, 59)))
                    using (var badgeBorder = new Pen(lineColor, 1f))
                    {
                        DrawRoundedRectangle(g, badgeBrush, badgeRect, 6f);
                        DrawRoundedRectanglePen(g, badgeBorder, badgeRect, 6f);
                    }

                    using (var textBrush = new SolidBrush(Color.White))
                    {
                        g.DrawString(relText, font, textBrush, midX - size.Width / 2, midY - size.Height / 2);
                    }
                }
            }

            // 2. Vẽ các Node trên cùng
            foreach (var n in Nodes)
            {
                float r = n.Radius;
                var rect = new RectangleF(n.Position.X - r, n.Position.Y - r, r * 2, r * 2);

                // Hiệu ứng phát sáng khi được chọn hoặc hover
                if (n.IsSelected || n.IsHovered)
                {
                    var glowRect = new RectangleF(rect.X - 6, rect.Y - 6, rect.Width + 12, rect.Height + 12);
                    using (var glowPen = new Pen(Color.FromArgb(160, 245, 158, 11), 3f))
                    {
                        g.DrawEllipse(glowPen, glowRect);
                    }
                }

                // Vẽ hình tròn bóng bẩy (Linear Gradient Fill)
                using (var brush = new LinearGradientBrush(rect, n.FillColor, ControlPaint.Dark(n.FillColor, 0.2f), 45f))
                {
                    g.FillEllipse(brush, rect);
                }

                // Viền trắng sắc nét xung quanh Node
                using (var borderPen = new Pen(Color.White, 2.5f))
                {
                    g.DrawEllipse(borderPen, rect);
                }

                // Chữ viết tắt hoặc Icon trong tâm Node
                string initial = n.Label.Length > 0 ? n.Label.Substring(0, Math.Min(2, n.Label.Length)).ToUpper() : "N";
                using (var font = new Font("Segoe UI", 12F, FontStyle.Bold))
                using (var textBrush = new SolidBrush(Color.White))
                {
                    var size = g.MeasureString(initial, font);
                    g.DrawString(initial, font, textBrush, n.Position.X - size.Width / 2, n.Position.Y - size.Height / 2);
                }

                // Badge tên đầy đủ phía dưới Node
                using (var font = new Font("Segoe UI", 9.5F, FontStyle.Bold))
                {
                    var size = g.MeasureString(n.Label, font);
                    var labelRect = new RectangleF(n.Position.X - size.Width / 2 - 8, n.Position.Y + r + 4, size.Width + 16, size.Height + 6);

                    using (var labelBg = new SolidBrush(Color.FromArgb(230, 15, 23, 42)))
                    using (var labelBorder = new Pen(n.FillColor, 1.5f))
                    {
                        DrawRoundedRectangle(g, labelBg, labelRect, 6f);
                        DrawRoundedRectanglePen(g, labelBorder, labelRect, 6f);
                    }

                    using (var textBrush = new SolidBrush(Color.White))
                    {
                        g.DrawString(n.Label, font, textBrush, n.Position.X - size.Width / 2, n.Position.Y + r + 7);
                    }
                }
            }
        }

        private void DrawRoundedRectangle(Graphics g, Brush brush, RectangleF bounds, float cornerRadius)
        {
            using (var path = GetRoundedRectPath(bounds, cornerRadius))
            {
                g.FillPath(brush, path);
            }
        }

        private void DrawRoundedRectanglePen(Graphics g, Pen pen, RectangleF bounds, float cornerRadius)
        {
            using (var path = GetRoundedRectPath(bounds, cornerRadius))
            {
                g.DrawPath(pen, path);
            }
        }

        private GraphicsPath GetRoundedRectPath(RectangleF rect, float r)
        {
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, r * 2, r * 2, 180, 90);
            path.AddArc(rect.Right - r * 2, rect.Y, r * 2, r * 2, 270, 90);
            path.AddArc(rect.Right - r * 2, rect.Bottom - r * 2, r * 2, r * 2, 0, 90);
            path.AddArc(rect.X, rect.Bottom - r * 2, r * 2, r * 2, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void OnCanvasMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                foreach (var n in Nodes)
                {
                    float dx = e.X - n.Position.X;
                    float dy = e.Y - n.Position.Y;
                    if (Math.Sqrt(dx * dx + dy * dy) <= n.Radius + 8)
                    {
                        n.IsDragging = true;
                        _draggedNode = n;
                        SelectNode(n);
                        this.Cursor = Cursors.Hand;
                        return;
                    }
                }
                SelectNode(null);
            }
        }

        private void OnCanvasMouseMove(object sender, MouseEventArgs e)
        {
            if (_draggedNode != null && _draggedNode.IsDragging)
            {
                _draggedNode.Position = e.Location;
                Invalidate();
                return;
            }

            // Kiểm tra Hover
            bool hoverChanged = false;
            GraphNodeItem oldHovered = HoveredNode;
            HoveredNode = null;

            foreach (var n in Nodes)
            {
                float dx = e.X - n.Position.X;
                float dy = e.Y - n.Position.Y;
                if (Math.Sqrt(dx * dx + dy * dy) <= n.Radius + 8)
                {
                    n.IsHovered = true;
                    HoveredNode = n;
                }
                else
                {
                    if (n.IsHovered) hoverChanged = true;
                    n.IsHovered = false;
                }
            }

            if (oldHovered != HoveredNode || hoverChanged)
            {
                this.Cursor = HoveredNode != null ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        private void OnCanvasMouseUp(object sender, MouseEventArgs e)
        {
            if (_draggedNode != null)
            {
                _draggedNode.IsDragging = false;
                _draggedNode = null;
                this.Cursor = HoveredNode != null ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        private void OnCanvasMouseWheel(object sender, MouseEventArgs e)
        {
            // Hỗ trợ Zoom nhẹ khi cuộn chuột
            if (e.Delta > 0) _zoom = Math.Min(2.0f, _zoom + 0.1f);
            else _zoom = Math.Max(0.5f, _zoom - 0.1f);
            Invalidate();
        }
    }
}
