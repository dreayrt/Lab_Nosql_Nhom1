namespace huit_nhom1_Neoj4
{
    partial class DashBroad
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.panelNav = new System.Windows.Forms.Panel();
            this.btnNavLiveGraph = new System.Windows.Forms.Button();
            this.btnNavCreateRel = new System.Windows.Forms.Button();
            this.btnNavNodes = new System.Windows.Forms.Button();
            this.btnRefreshDashboard = new System.Windows.Forms.Button();
            this.panelKPI = new System.Windows.Forms.Panel();
            this.tableLayoutPanelKPI = new System.Windows.Forms.TableLayoutPanel();
            this.panelCardNodes = new System.Windows.Forms.Panel();
            this.lblTotalNodes = new System.Windows.Forms.Label();
            this.lblCardNodesTitle = new System.Windows.Forms.Label();
            this.panelCardRels = new System.Windows.Forms.Panel();
            this.lblTotalRels = new System.Windows.Forms.Label();
            this.lblCardRelsTitle = new System.Windows.Forms.Label();
            this.panelCardTypes = new System.Windows.Forms.Panel();
            this.lblTotalTypes = new System.Windows.Forms.Label();
            this.lblCardTypesTitle = new System.Windows.Forms.Label();
            this.splitContainerData = new System.Windows.Forms.SplitContainer();
            this.panelNodesContainer = new System.Windows.Forms.Panel();
            this.dataGridViewNodes = new System.Windows.Forms.DataGridView();
            this.lblNodesHeader = new System.Windows.Forms.Label();
            this.panelRelsContainer = new System.Windows.Forms.Panel();
            this.dataGridViewRels = new System.Windows.Forms.DataGridView();
            this.lblRelsHeader = new System.Windows.Forms.Label();
            this.panelStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.panelSearch = new System.Windows.Forms.Panel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClearSearch = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelNav.SuspendLayout();
            this.panelKPI.SuspendLayout();
            this.panelSearch.SuspendLayout();
            this.tableLayoutPanelKPI.SuspendLayout();
            this.panelCardNodes.SuspendLayout();
            this.panelCardRels.SuspendLayout();
            this.panelCardTypes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerData)).BeginInit();
            this.splitContainerData.Panel1.SuspendLayout();
            this.splitContainerData.Panel2.SuspendLayout();
            this.splitContainerData.SuspendLayout();
            this.panelNodesContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNodes)).BeginInit();
            this.panelRelsContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRels)).BeginInit();
            this.panelStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.labelTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1280, 68);
            this.panelHeader.TabIndex = 0;
            // 
            // labelTitle
            // 
            this.labelTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.Location = new System.Drawing.Point(0, 0);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(1280, 68);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "HỆ THỐNG QUẢN LÝ CƠ SỞ DỮ LIỆU ĐỒ THỊ NEO4J (DASHBOARD)";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelNav
            // 
            this.panelNav.Controls.Add(this.btnNavLiveGraph);
            this.panelNav.Controls.Add(this.btnNavCreateRel);
            this.panelNav.Controls.Add(this.btnNavNodes);
            this.panelNav.Controls.Add(this.btnRefreshDashboard);
            this.panelNav.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelNav.Location = new System.Drawing.Point(0, 68);
            this.panelNav.Name = "panelNav";
            this.panelNav.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.panelNav.Size = new System.Drawing.Size(1280, 64);
            this.panelNav.TabIndex = 1;
            // 
            // btnNavLiveGraph
            // 
            this.btnNavLiveGraph.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnNavLiveGraph.Location = new System.Drawing.Point(496, 10);
            this.btnNavLiveGraph.Name = "btnNavLiveGraph";
            this.btnNavLiveGraph.Size = new System.Drawing.Size(260, 44);
            this.btnNavLiveGraph.TabIndex = 2;
            this.btnNavLiveGraph.Text = "🌐 Mô Hình Đồ Thị Live";
            this.btnNavLiveGraph.UseVisualStyleBackColor = true;
            // 
            // btnNavCreateRel
            // 
            this.btnNavCreateRel.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnNavCreateRel.Location = new System.Drawing.Point(236, 10);
            this.btnNavCreateRel.Name = "btnNavCreateRel";
            this.btnNavCreateRel.Size = new System.Drawing.Size(260, 44);
            this.btnNavCreateRel.TabIndex = 1;
            this.btnNavCreateRel.Text = "🔗 Quản Lý Mối Quan Hệ";
            this.btnNavCreateRel.UseVisualStyleBackColor = true;
            // 
            // btnNavNodes
            // 
            this.btnNavNodes.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnNavNodes.Location = new System.Drawing.Point(16, 10);
            this.btnNavNodes.Name = "btnNavNodes";
            this.btnNavNodes.Size = new System.Drawing.Size(220, 44);
            this.btnNavNodes.TabIndex = 0;
            this.btnNavNodes.Text = "👤 Quản Lý Node";
            this.btnNavNodes.UseVisualStyleBackColor = true;
            // 
            // btnRefreshDashboard
            // 
            this.btnRefreshDashboard.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnRefreshDashboard.Location = new System.Drawing.Point(1084, 10);
            this.btnRefreshDashboard.Name = "btnRefreshDashboard";
            this.btnRefreshDashboard.Size = new System.Drawing.Size(180, 44);
            this.btnRefreshDashboard.TabIndex = 3;
            this.btnRefreshDashboard.Text = "🔄 Làm Mới Dữ Liệu";
            this.btnRefreshDashboard.UseVisualStyleBackColor = true;
            // 
            // panelKPI
            // 
            this.panelKPI.Controls.Add(this.tableLayoutPanelKPI);
            this.panelKPI.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelKPI.Location = new System.Drawing.Point(0, 132);
            this.panelKPI.Name = "panelKPI";
            this.panelKPI.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.panelKPI.Size = new System.Drawing.Size(1280, 116);
            this.panelKPI.TabIndex = 2;
            // 
            // tableLayoutPanelKPI
            // 
            this.tableLayoutPanelKPI.ColumnCount = 3;
            this.tableLayoutPanelKPI.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableLayoutPanelKPI.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tableLayoutPanelKPI.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tableLayoutPanelKPI.Controls.Add(this.panelCardNodes, 0, 0);
            this.tableLayoutPanelKPI.Controls.Add(this.panelCardRels, 1, 0);
            this.tableLayoutPanelKPI.Controls.Add(this.panelCardTypes, 2, 0);
            this.tableLayoutPanelKPI.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelKPI.Location = new System.Drawing.Point(16, 12);
            this.tableLayoutPanelKPI.Name = "tableLayoutPanelKPI";
            this.tableLayoutPanelKPI.RowCount = 1;
            this.tableLayoutPanelKPI.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelKPI.Size = new System.Drawing.Size(1248, 92);
            this.tableLayoutPanelKPI.TabIndex = 0;
            // 
            // panelCardNodes
            // 
            this.panelCardNodes.Controls.Add(this.lblTotalNodes);
            this.panelCardNodes.Controls.Add(this.lblCardNodesTitle);
            this.panelCardNodes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCardNodes.Location = new System.Drawing.Point(6, 3);
            this.panelCardNodes.Margin = new System.Windows.Forms.Padding(6, 3, 6, 3);
            this.panelCardNodes.Name = "panelCardNodes";
            this.panelCardNodes.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.panelCardNodes.Size = new System.Drawing.Size(403, 86);
            this.panelCardNodes.TabIndex = 0;
            // 
            // lblTotalNodes
            // 
            this.lblTotalNodes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalNodes.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalNodes.Location = new System.Drawing.Point(12, 28);
            this.lblTotalNodes.Name = "lblTotalNodes";
            this.lblTotalNodes.Size = new System.Drawing.Size(379, 52);
            this.lblTotalNodes.TabIndex = 1;
            this.lblTotalNodes.Text = "0";
            this.lblTotalNodes.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lblCardNodesTitle
            // 
            this.lblCardNodesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardNodesTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardNodesTitle.Location = new System.Drawing.Point(12, 6);
            this.lblCardNodesTitle.Name = "lblCardNodesTitle";
            this.lblCardNodesTitle.Size = new System.Drawing.Size(379, 22);
            this.lblCardNodesTitle.TabIndex = 0;
            this.lblCardNodesTitle.Text = "TỔNG SỐ NODE (NGƯỜI DÙNG)";
            // 
            // panelCardRels
            // 
            this.panelCardRels.Controls.Add(this.lblTotalRels);
            this.panelCardRels.Controls.Add(this.lblCardRelsTitle);
            this.panelCardRels.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCardRels.Location = new System.Drawing.Point(421, 3);
            this.panelCardRels.Margin = new System.Windows.Forms.Padding(6, 3, 6, 3);
            this.panelCardRels.Name = "panelCardRels";
            this.panelCardRels.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.panelCardRels.Size = new System.Drawing.Size(403, 86);
            this.panelCardRels.TabIndex = 1;
            // 
            // lblTotalRels
            // 
            this.lblTotalRels.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalRels.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRels.Location = new System.Drawing.Point(12, 28);
            this.lblTotalRels.Name = "lblTotalRels";
            this.lblTotalRels.Size = new System.Drawing.Size(379, 52);
            this.lblTotalRels.TabIndex = 1;
            this.lblTotalRels.Text = "0";
            this.lblTotalRels.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lblCardRelsTitle
            // 
            this.lblCardRelsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardRelsTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardRelsTitle.Location = new System.Drawing.Point(12, 6);
            this.lblCardRelsTitle.Name = "lblCardRelsTitle";
            this.lblCardRelsTitle.Size = new System.Drawing.Size(379, 22);
            this.lblCardRelsTitle.TabIndex = 0;
            this.lblCardRelsTitle.Text = "TỔNG SỐ MỐI QUAN HỆ TRONG ĐỒ THỊ";
            // 
            // panelCardTypes
            // 
            this.panelCardTypes.Controls.Add(this.lblTotalTypes);
            this.panelCardTypes.Controls.Add(this.lblCardTypesTitle);
            this.panelCardTypes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCardTypes.Location = new System.Drawing.Point(836, 3);
            this.panelCardTypes.Margin = new System.Windows.Forms.Padding(6, 3, 6, 3);
            this.panelCardTypes.Name = "panelCardTypes";
            this.panelCardTypes.Padding = new System.Windows.Forms.Padding(12, 6, 12, 6);
            this.panelCardTypes.Size = new System.Drawing.Size(406, 86);
            this.panelCardTypes.TabIndex = 2;
            // 
            // lblTotalTypes
            // 
            this.lblTotalTypes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalTypes.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalTypes.Location = new System.Drawing.Point(12, 28);
            this.lblTotalTypes.Name = "lblTotalTypes";
            this.lblTotalTypes.Size = new System.Drawing.Size(382, 52);
            this.lblTotalTypes.TabIndex = 1;
            this.lblTotalTypes.Text = "0";
            this.lblTotalTypes.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lblCardTypesTitle
            // 
            this.lblCardTypesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCardTypesTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardTypesTitle.Location = new System.Drawing.Point(12, 6);
            this.lblCardTypesTitle.Name = "lblCardTypesTitle";
            this.lblCardTypesTitle.Size = new System.Drawing.Size(382, 22);
            this.lblCardTypesTitle.TabIndex = 0;
            this.lblCardTypesTitle.Text = "SỐ LOẠI QUAN HỆ KHÁC NHAU";
            // 
            // panelSearch
            // 
            this.panelSearch.BackColor = System.Drawing.Color.White;
            this.panelSearch.Controls.Add(this.txtSearch);
            this.panelSearch.Controls.Add(this.lblSearch);
            this.panelSearch.Controls.Add(this.btnSearch);
            this.panelSearch.Controls.Add(this.btnClearSearch);
            this.panelSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSearch.Location = new System.Drawing.Point(0, 248);
            this.panelSearch.Name = "panelSearch";
            this.panelSearch.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.panelSearch.Size = new System.Drawing.Size(1280, 56);
            this.panelSearch.TabIndex = 3;
            // 
            // txtSearch
            // 
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(356, 12);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(664, 28);
            this.txtSearch.TabIndex = 1;
            // 
            // lblSearch
            // 
            this.lblSearch.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblSearch.Location = new System.Drawing.Point(16, 12);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(340, 32);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "🔍 Tìm kiếm nhanh (Node hoặc Quan Hệ):";
            this.lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnSearch
            // 
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(1020, 12);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(120, 32);
            this.btnSearch.TabIndex = 2;
            this.btnSearch.Text = "🔎 Tìm Kiếm";
            this.btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnClearSearch
            // 
            this.btnClearSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearSearch.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnClearSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearSearch.Location = new System.Drawing.Point(1140, 12);
            this.btnClearSearch.Name = "btnClearSearch";
            this.btnClearSearch.Size = new System.Drawing.Size(124, 32);
            this.btnClearSearch.TabIndex = 3;
            this.btnClearSearch.Text = "❌ Xóa bộ lọc";
            this.btnClearSearch.UseVisualStyleBackColor = true;
            // 
            // splitContainerData
            // 
            this.splitContainerData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerData.Location = new System.Drawing.Point(0, 248);
            this.splitContainerData.Name = "splitContainerData";
            // 
            // splitContainerData.Panel1
            // 
            this.splitContainerData.Panel1.Controls.Add(this.panelNodesContainer);
            this.splitContainerData.Panel1.Padding = new System.Windows.Forms.Padding(16, 8, 8, 16);
            // 
            // splitContainerData.Panel2
            // 
            this.splitContainerData.Panel2.Controls.Add(this.panelRelsContainer);
            this.splitContainerData.Panel2.Padding = new System.Windows.Forms.Padding(8, 8, 16, 16);
            this.splitContainerData.Size = new System.Drawing.Size(1280, 484);
            this.splitContainerData.SplitterDistance = 636;
            this.splitContainerData.TabIndex = 3;
            // 
            // panelNodesContainer
            // 
            this.panelNodesContainer.Controls.Add(this.dataGridViewNodes);
            this.panelNodesContainer.Controls.Add(this.lblNodesHeader);
            this.panelNodesContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelNodesContainer.Location = new System.Drawing.Point(16, 8);
            this.panelNodesContainer.Name = "panelNodesContainer";
            this.panelNodesContainer.Size = new System.Drawing.Size(612, 460);
            this.panelNodesContainer.TabIndex = 0;
            // 
            // dataGridViewNodes
            // 
            this.dataGridViewNodes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewNodes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewNodes.Location = new System.Drawing.Point(0, 40);
            this.dataGridViewNodes.Name = "dataGridViewNodes";
            this.dataGridViewNodes.Size = new System.Drawing.Size(612, 420);
            this.dataGridViewNodes.TabIndex = 1;
            // 
            // lblNodesHeader
            // 
            this.lblNodesHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNodesHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNodesHeader.Location = new System.Drawing.Point(0, 0);
            this.lblNodesHeader.Name = "lblNodesHeader";
            this.lblNodesHeader.Size = new System.Drawing.Size(612, 40);
            this.lblNodesHeader.TabIndex = 0;
            this.lblNodesHeader.Text = "📋 DANH SÁCH CÁC NODE TRONG CƠ SỞ DỮ LIỆU";
            this.lblNodesHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelRelsContainer
            // 
            this.panelRelsContainer.Controls.Add(this.dataGridViewRels);
            this.panelRelsContainer.Controls.Add(this.lblRelsHeader);
            this.panelRelsContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRelsContainer.Location = new System.Drawing.Point(8, 8);
            this.panelRelsContainer.Name = "panelRelsContainer";
            this.panelRelsContainer.Size = new System.Drawing.Size(620, 460);
            this.panelRelsContainer.TabIndex = 0;
            // 
            // dataGridViewRels
            // 
            this.dataGridViewRels.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewRels.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewRels.Location = new System.Drawing.Point(0, 40);
            this.dataGridViewRels.Name = "dataGridViewRels";
            this.dataGridViewRels.Size = new System.Drawing.Size(620, 420);
            this.dataGridViewRels.TabIndex = 1;
            // 
            // lblRelsHeader
            // 
            this.lblRelsHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRelsHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRelsHeader.Location = new System.Drawing.Point(0, 0);
            this.lblRelsHeader.Name = "lblRelsHeader";
            this.lblRelsHeader.Size = new System.Drawing.Size(620, 40);
            this.lblRelsHeader.TabIndex = 0;
            this.lblRelsHeader.Text = "🔗 DANH SÁCH MỐI QUAN HỆ GIỮA CÁC NODE";
            this.lblRelsHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelStatus
            // 
            this.panelStatus.Controls.Add(this.lblStatus);
            this.panelStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelStatus.Location = new System.Drawing.Point(0, 732);
            this.panelStatus.Name = "panelStatus";
            this.panelStatus.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.panelStatus.Size = new System.Drawing.Size(1280, 36);
            this.panelStatus.TabIndex = 4;
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(16, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(1248, 36);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Sẵn sàng | Đang kết nối Neo4j Database";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // DashBroad
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 768);
            this.Controls.Add(this.splitContainerData);
            this.Controls.Add(this.panelSearch);
            this.Controls.Add(this.panelKPI);
            this.Controls.Add(this.panelNav);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelStatus);
            this.MinimumSize = new System.Drawing.Size(950, 600);
            this.Name = "DashBroad";
            this.Text = "Hệ Thống Quản Lý Cơ Sở Dữ Liệu Đồ Thị Neo4j (Dashboard)";
            this.panelHeader.ResumeLayout(false);
            this.panelNav.ResumeLayout(false);
            this.panelKPI.ResumeLayout(false);
            this.panelSearch.ResumeLayout(false);
            this.panelSearch.PerformLayout();
            this.tableLayoutPanelKPI.ResumeLayout(false);
            this.panelCardNodes.ResumeLayout(false);
            this.panelCardRels.ResumeLayout(false);
            this.panelCardTypes.ResumeLayout(false);
            this.splitContainerData.Panel1.ResumeLayout(false);
            this.splitContainerData.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerData)).EndInit();
            this.splitContainerData.ResumeLayout(false);
            this.panelNodesContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNodes)).EndInit();
            this.panelRelsContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRels)).EndInit();
            this.panelStatus.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Panel panelNav;
        private System.Windows.Forms.Button btnNavNodes;
        private System.Windows.Forms.Button btnNavCreateRel;
        private System.Windows.Forms.Button btnNavLiveGraph;
        private System.Windows.Forms.Button btnRefreshDashboard;
        private System.Windows.Forms.Panel panelKPI;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelKPI;
        private System.Windows.Forms.Panel panelCardNodes;
        private System.Windows.Forms.Label lblTotalNodes;
        private System.Windows.Forms.Label lblCardNodesTitle;
        private System.Windows.Forms.Panel panelCardRels;
        private System.Windows.Forms.Label lblTotalRels;
        private System.Windows.Forms.Label lblCardRelsTitle;
        private System.Windows.Forms.Panel panelCardTypes;
        private System.Windows.Forms.Label lblTotalTypes;
        private System.Windows.Forms.Label lblCardTypesTitle;
        private System.Windows.Forms.SplitContainer splitContainerData;
        private System.Windows.Forms.Panel panelNodesContainer;
        private System.Windows.Forms.DataGridView dataGridViewNodes;
        private System.Windows.Forms.Label lblNodesHeader;
        private System.Windows.Forms.Panel panelRelsContainer;
        private System.Windows.Forms.DataGridView dataGridViewRels;
        private System.Windows.Forms.Label lblRelsHeader;
        private System.Windows.Forms.Panel panelStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClearSearch;
    }
}