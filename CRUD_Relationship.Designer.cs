namespace huit_nhom1_Neoj4
{
    partial class CRUD_Relationship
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
            this.panelToolbar = new System.Windows.Forms.Panel();
            this.btnReturnDashboard = new System.Windows.Forms.Button();
            this.btnSwitchToCRUD = new System.Windows.Forms.Button();
            this.cboSearchNode = new System.Windows.Forms.ComboBox();
            this.labelSearch = new System.Windows.Forms.Label();
            this.btnResetLayout = new System.Windows.Forms.Button();
            this.btnTogglePhysics = new System.Windows.Forms.Button();
            this.btnReload = new System.Windows.Forms.Button();
            this.panelStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.panelRight = new System.Windows.Forms.Panel();
            this.dataGridViewNodeRels = new System.Windows.Forms.DataGridView();
            this.panelRightTop = new System.Windows.Forms.Panel();
            this.lblRelListHeader = new System.Windows.Forms.Label();
            this.lblSelectedNodeName = new System.Windows.Forms.Label();
            this.lblRightTitle = new System.Windows.Forms.Label();
            this.btnOpenCreateRel = new System.Windows.Forms.Button();
            this.panelCanvasContainer = new System.Windows.Forms.Panel();
            this.panelHeader.SuspendLayout();
            this.panelToolbar.SuspendLayout();
            this.panelStatus.SuspendLayout();
            this.panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNodeRels)).BeginInit();
            this.panelRightTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.labelTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1350, 60);
            this.panelHeader.TabIndex = 0;
            // 
            // labelTitle
            // 
            this.labelTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.Location = new System.Drawing.Point(0, 0);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(1350, 60);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "✨ MÔ HÌNH ĐỒ THỊ MỐI QUAN HỆ NEO4J (LIVE VISUALIZER)";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelToolbar
            // 
            this.panelToolbar.Controls.Add(this.btnReturnDashboard);
            this.panelToolbar.Controls.Add(this.btnSwitchToCRUD);
            this.panelToolbar.Controls.Add(this.cboSearchNode);
            this.panelToolbar.Controls.Add(this.labelSearch);
            this.panelToolbar.Controls.Add(this.btnResetLayout);
            this.panelToolbar.Controls.Add(this.btnTogglePhysics);
            this.panelToolbar.Controls.Add(this.btnReload);
            this.panelToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelToolbar.Location = new System.Drawing.Point(0, 60);
            this.panelToolbar.Name = "panelToolbar";
            this.panelToolbar.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
            this.panelToolbar.Size = new System.Drawing.Size(1350, 56);
            this.panelToolbar.TabIndex = 1;
            // 
            // btnReturnDashboard
            // 
            this.btnReturnDashboard.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnReturnDashboard.Location = new System.Drawing.Point(854, 8);
            this.btnReturnDashboard.Name = "btnReturnDashboard";
            this.btnReturnDashboard.Size = new System.Drawing.Size(220, 40);
            this.btnReturnDashboard.TabIndex = 6;
            this.btnReturnDashboard.Text = "🏠 Về Dashboard";
            this.btnReturnDashboard.UseVisualStyleBackColor = true;
            this.btnReturnDashboard.Click += new System.EventHandler(this.BtnReturnDashboard_Click);
            // 
            // btnSwitchToCRUD
            // 
            this.btnSwitchToCRUD.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnSwitchToCRUD.Location = new System.Drawing.Point(1074, 8);
            this.btnSwitchToCRUD.Name = "btnSwitchToCRUD";
            this.btnSwitchToCRUD.Size = new System.Drawing.Size(260, 40);
            this.btnSwitchToCRUD.TabIndex = 5;
            this.btnSwitchToCRUD.Text = "🛠️ Form Thiết Lập Mối Quan Hệ";
            this.btnSwitchToCRUD.UseVisualStyleBackColor = true;
            // 
            // cboSearchNode
            // 
            this.cboSearchNode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboSearchNode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboSearchNode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSearchNode.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboSearchNode.FormattingEnabled = true;
            this.cboSearchNode.Location = new System.Drawing.Point(630, 14);
            this.cboSearchNode.Name = "cboSearchNode";
            this.cboSearchNode.Size = new System.Drawing.Size(250, 28);
            this.cboSearchNode.TabIndex = 4;
            // 
            // labelSearch
            // 
            this.labelSearch.AutoSize = true;
            this.labelSearch.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSearch.Location = new System.Drawing.Point(510, 18);
            this.labelSearch.Name = "labelSearch";
            this.labelSearch.Size = new System.Drawing.Size(114, 20);
            this.labelSearch.TabIndex = 3;
            this.labelSearch.Text = "🔍 Tìm Node:";
            // 
            // btnResetLayout
            // 
            this.btnResetLayout.Location = new System.Drawing.Point(344, 8);
            this.btnResetLayout.Name = "btnResetLayout";
            this.btnResetLayout.Size = new System.Drawing.Size(150, 40);
            this.btnResetLayout.TabIndex = 2;
            this.btnResetLayout.Text = "🌟 Sắp xếp hình tròn";
            this.btnResetLayout.UseVisualStyleBackColor = true;
            // 
            // btnTogglePhysics
            // 
            this.btnTogglePhysics.Location = new System.Drawing.Point(178, 8);
            this.btnTogglePhysics.Name = "btnTogglePhysics";
            this.btnTogglePhysics.Size = new System.Drawing.Size(160, 40);
            this.btnTogglePhysics.TabIndex = 1;
            this.btnTogglePhysics.Text = "⚡ Physics: ĐANG BẬT";
            this.btnTogglePhysics.UseVisualStyleBackColor = true;
            // 
            // btnReload
            // 
            this.btnReload.Location = new System.Drawing.Point(16, 8);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(156, 40);
            this.btnReload.TabIndex = 0;
            this.btnReload.Text = "🔄 Tải lại từ Neo4j";
            this.btnReload.UseVisualStyleBackColor = true;
            // 
            // panelStatus
            // 
            this.panelStatus.Controls.Add(this.lblStatus);
            this.panelStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelStatus.Location = new System.Drawing.Point(0, 764);
            this.panelStatus.Name = "panelStatus";
            this.panelStatus.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.panelStatus.Size = new System.Drawing.Size(1350, 36);
            this.panelStatus.TabIndex = 2;
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(16, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(1318, 36);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Đang kết nối Neo4j... | Kéo thả chuột để di chuyển node | Animation sinh động 60 FPS";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelRight
            // 
            this.panelRight.Controls.Add(this.dataGridViewNodeRels);
            this.panelRight.Controls.Add(this.btnOpenCreateRel);
            this.panelRight.Controls.Add(this.panelRightTop);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelRight.Location = new System.Drawing.Point(1010, 116);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(340, 648);
            this.panelRight.TabIndex = 3;
            // 
            // dataGridViewNodeRels
            // 
            this.dataGridViewNodeRels.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewNodeRels.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewNodeRels.Location = new System.Drawing.Point(0, 120);
            this.dataGridViewNodeRels.Name = "dataGridViewNodeRels";
            this.dataGridViewNodeRels.Size = new System.Drawing.Size(340, 480);
            this.dataGridViewNodeRels.TabIndex = 1;
            // 
            // panelRightTop
            // 
            this.panelRightTop.Controls.Add(this.lblRelListHeader);
            this.panelRightTop.Controls.Add(this.lblSelectedNodeName);
            this.panelRightTop.Controls.Add(this.lblRightTitle);
            this.panelRightTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelRightTop.Location = new System.Drawing.Point(0, 0);
            this.panelRightTop.Name = "panelRightTop";
            this.panelRightTop.Padding = new System.Windows.Forms.Padding(12);
            this.panelRightTop.Size = new System.Drawing.Size(340, 120);
            this.panelRightTop.TabIndex = 0;
            // 
            // lblRelListHeader
            // 
            this.lblRelListHeader.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblRelListHeader.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRelListHeader.Location = new System.Drawing.Point(12, 88);
            this.lblRelListHeader.Name = "lblRelListHeader";
            this.lblRelListHeader.Size = new System.Drawing.Size(316, 20);
            this.lblRelListHeader.TabIndex = 2;
            this.lblRelListHeader.Text = "DANH SÁCH QUAN HỆ CỦA NODE:";
            // 
            // lblSelectedNodeName
            // 
            this.lblSelectedNodeName.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSelectedNodeName.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedNodeName.Location = new System.Drawing.Point(12, 42);
            this.lblSelectedNodeName.Name = "lblSelectedNodeName";
            this.lblSelectedNodeName.Size = new System.Drawing.Size(316, 38);
            this.lblSelectedNodeName.TabIndex = 1;
            this.lblSelectedNodeName.Text = "(Chưa chọn Node)";
            this.lblSelectedNodeName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRightTitle
            // 
            this.lblRightTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRightTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRightTitle.Location = new System.Drawing.Point(12, 12);
            this.lblRightTitle.Name = "lblRightTitle";
            this.lblRightTitle.Size = new System.Drawing.Size(316, 30);
            this.lblRightTitle.TabIndex = 0;
            this.lblRightTitle.Text = "THÔNG TIN CHI TIẾT NODE";
            // 
            // btnOpenCreateRel
            // 
            this.btnOpenCreateRel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnOpenCreateRel.Location = new System.Drawing.Point(0, 600);
            this.btnOpenCreateRel.Name = "btnOpenCreateRel";
            this.btnOpenCreateRel.Size = new System.Drawing.Size(340, 48);
            this.btnOpenCreateRel.TabIndex = 2;
            this.btnOpenCreateRel.Text = "➕ Quản lý / Thiết lập Quan hệ";
            this.btnOpenCreateRel.UseVisualStyleBackColor = true;
            // 
            // panelCanvasContainer
            // 
            this.panelCanvasContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCanvasContainer.Location = new System.Drawing.Point(0, 116);
            this.panelCanvasContainer.Name = "panelCanvasContainer";
            this.panelCanvasContainer.Size = new System.Drawing.Size(1010, 648);
            this.panelCanvasContainer.TabIndex = 4;
            // 
            // CRUD_Relationship
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1350, 800);
            this.Controls.Add(this.panelCanvasContainer);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelStatus);
            this.Controls.Add(this.panelToolbar);
            this.Controls.Add(this.panelHeader);
            this.MinimumSize = new System.Drawing.Size(950, 650);
            this.Name = "CRUD_Relationship";
            this.Text = "Mô Hình Đồ Thị Mối Quan Hệ Neo4j (Live Visualizer)";
            this.panelHeader.ResumeLayout(false);
            this.panelToolbar.ResumeLayout(false);
            this.panelToolbar.PerformLayout();
            this.panelStatus.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNodeRels)).EndInit();
            this.panelRightTop.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Panel panelToolbar;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnTogglePhysics;
        private System.Windows.Forms.Button btnResetLayout;
        private System.Windows.Forms.Label labelSearch;
        private System.Windows.Forms.ComboBox cboSearchNode;
        private System.Windows.Forms.Button btnSwitchToCRUD;
        private System.Windows.Forms.Panel panelStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Panel panelRightTop;
        private System.Windows.Forms.Label lblRightTitle;
        private System.Windows.Forms.Label lblSelectedNodeName;
        private System.Windows.Forms.Label lblRelListHeader;
        private System.Windows.Forms.DataGridView dataGridViewNodeRels;
        private System.Windows.Forms.Button btnOpenCreateRel;
        private System.Windows.Forms.Panel panelCanvasContainer;
        private System.Windows.Forms.Button btnReturnDashboard;
    }
}