namespace Almacen
{
    partial class ReporteAdeudoPicolargoForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnExportarExcel = new System.Windows.Forms.Button();
            this.btnRefrescar = new System.Windows.Forms.Button();
            this.lblTitulo = new MetroFramework.Controls.MetroLabel();
            this.gridReporte = new MetroFramework.Controls.MetroGrid();
            this.lblTotalGeneral = new MetroFramework.Controls.MetroLabel();
            ((System.ComponentModel.ISupportInitialize)(this.gridReporte)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.White;
            this.panelTop.Controls.Add(this.lblTotalGeneral);
            this.panelTop.Controls.Add(this.btnExportarExcel);
            this.panelTop.Controls.Add(this.btnRefrescar);
            this.panelTop.Controls.Add(this.lblTitulo);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(20, 60);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(960, 70);
            this.panelTop.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.FontSize = MetroFramework.MetroLabelSize.Tall;
            this.lblTitulo.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTitulo.Location = new System.Drawing.Point(10, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(320, 25);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "📊 Adeudo de Cajones Picolargo";
            this.lblTitulo.UseCustomBackColor = true;
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Image = global::Almacen.Properties.Resources.arrow_9497027;
            this.btnRefrescar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRefrescar.Location = new System.Drawing.Point(750, 15);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(100, 38);
            this.btnRefrescar.TabIndex = 1;
            this.btnRefrescar.Text = "Refrescar";
            this.btnRefrescar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnRefrescar.UseVisualStyleBackColor = true;
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click);
            // 
            // btnExportarExcel
            // 
            this.btnExportarExcel.Image = global::Almacen.Properties.Resources.file_14969617;
            this.btnExportarExcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExportarExcel.Location = new System.Drawing.Point(860, 15);
            this.btnExportarExcel.Name = "btnExportarExcel";
            this.btnExportarExcel.Size = new System.Drawing.Size(90, 38);
            this.btnExportarExcel.TabIndex = 2;
            this.btnExportarExcel.Text = "Excel";
            this.btnExportarExcel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExportarExcel.UseVisualStyleBackColor = true;
            this.btnExportarExcel.Click += new System.EventHandler(this.btnExportarExcel_Click);
            // 
            // lblTotalGeneral
            // 
            this.lblTotalGeneral.AutoSize = true;
            this.lblTotalGeneral.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTotalGeneral.Location = new System.Drawing.Point(10, 45);
            this.lblTotalGeneral.Name = "lblTotalGeneral";
            this.lblTotalGeneral.Size = new System.Drawing.Size(0, 0);
            this.lblTotalGeneral.TabIndex = 3;
            this.lblTotalGeneral.UseCustomBackColor = true;
            // 
            // gridReporte
            // 
            this.gridReporte.AllowUserToAddRows = false;
            this.gridReporte.AllowUserToDeleteRows = false;
            this.gridReporte.AllowUserToResizeRows = false;
            this.gridReporte.BackgroundColor = System.Drawing.Color.White;
            this.gridReporte.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridReporte.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridReporte.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.gridReporte.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridReporte.EnableHeadersVisualStyles = false;
            this.gridReporte.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridReporte.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.gridReporte.Location = new System.Drawing.Point(20, 130);
            this.gridReporte.Name = "gridReporte";
            this.gridReporte.RowHeadersVisible = false;
            this.gridReporte.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridReporte.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridReporte.Size = new System.Drawing.Size(960, 470);
            this.gridReporte.TabIndex = 1;
            // 
            // ReporteAdeudoPicolargoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 620);
            this.Controls.Add(this.gridReporte);
            this.Controls.Add(this.panelTop);
            this.Name = "ReporteAdeudoPicolargoForm";
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Text = "📊 Adeudo de Cajones Picolargo";
            this.Load += new System.EventHandler(this.ReporteAdeudoPicolargoForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridReporte)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private MetroFramework.Controls.MetroLabel lblTitulo;
        private MetroFramework.Controls.MetroLabel lblTotalGeneral;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Button btnExportarExcel;
        private MetroFramework.Controls.MetroGrid gridReporte;
    }
}