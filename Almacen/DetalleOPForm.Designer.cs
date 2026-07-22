using System.Windows.Forms;

namespace Almacen
{
    partial class DetalleOPForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DetalleOPForm));
            this.lblInfo = new MetroFramework.Controls.MetroLabel();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnExportarExcel = new System.Windows.Forms.Button();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.materialCard1 = new MaterialSkin.Controls.MaterialCard();
            this.gridDetalle = new MetroFramework.Controls.MetroGrid();
            this.pnlResumen = new System.Windows.Forms.Panel();
            this.lblTotalKilos = new MetroFramework.Controls.MetroLabel();
            this.lblTotalKilosValor = new MetroFramework.Controls.MetroLabel();
            this.lblTotalCajones = new MetroFramework.Controls.MetroLabel();
            this.lblTotalCajonesValor = new MetroFramework.Controls.MetroLabel();
            this.lblCostoPromedio = new MetroFramework.Controls.MetroLabel();
            this.lblCostoPromedioValor = new MetroFramework.Controls.MetroLabel();
            this.metroPanel1 = new MetroFramework.Controls.MetroPanel();
            this.pnlBotones.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            this.materialCard1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).BeginInit();
            this.pnlResumen.SuspendLayout();
            this.metroPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Location = new System.Drawing.Point(22, 12);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(73, 19);
            this.lblInfo.TabIndex = 1;
            this.lblInfo.Text = "                ";
            // 
            // pnlBotones
            // 
            this.pnlBotones.Controls.Add(this.btnCerrar);
            this.pnlBotones.Controls.Add(this.btnExportarExcel);
            this.pnlBotones.Location = new System.Drawing.Point(22, 454);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Size = new System.Drawing.Size(1086, 77);
            this.pnlBotones.TabIndex = 4;
            // 
            // btnCerrar
            // 
            this.btnCerrar.Image = global::Almacen.Properties.Resources.letter_x_16083454;
            this.btnCerrar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCerrar.Location = new System.Drawing.Point(969, 18);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(102, 39);
            this.btnCerrar.TabIndex = 11;
            this.btnCerrar.Text = "CERRAR";
            this.btnCerrar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnExportarExcel
            // 
            this.btnExportarExcel.Image = global::Almacen.Properties.Resources.file_14969617;
            this.btnExportarExcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExportarExcel.Location = new System.Drawing.Point(16, 18);
            this.btnExportarExcel.Name = "btnExportarExcel";
            this.btnExportarExcel.Size = new System.Drawing.Size(142, 39);
            this.btnExportarExcel.TabIndex = 10;
            this.btnExportarExcel.Text = "EXPORTAR EXCEL";
            this.btnExportarExcel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExportarExcel.UseVisualStyleBackColor = true;
            this.btnExportarExcel.Click += new System.EventHandler(this.btnExportarExcel_Click);
            // 
            // pnlGrid
            // 
            this.pnlGrid.Controls.Add(this.materialCard1);
            this.pnlGrid.Location = new System.Drawing.Point(22, 94);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Padding = new System.Windows.Forms.Padding(2);
            this.pnlGrid.Size = new System.Drawing.Size(1083, 350);
            this.pnlGrid.TabIndex = 3;
            // 
            // materialCard1
            // 
            this.materialCard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard1.Controls.Add(this.gridDetalle);
            this.materialCard1.Depth = 0;
            this.materialCard1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialCard1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard1.Location = new System.Drawing.Point(2, 2);
            this.materialCard1.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard1.Name = "materialCard1";
            this.materialCard1.Padding = new System.Windows.Forms.Padding(10);
            this.materialCard1.Size = new System.Drawing.Size(1079, 346);
            this.materialCard1.TabIndex = 10;
            // 
            // gridDetalle
            // 
            this.gridDetalle.AllowUserToAddRows = false;
            this.gridDetalle.AllowUserToDeleteRows = false;
            this.gridDetalle.AllowUserToResizeRows = false;
            this.gridDetalle.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridDetalle.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridDetalle.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridDetalle.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.gridDetalle.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(133)))), ((int)(((byte)(72)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridDetalle.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(136)))), ((int)(((byte)(136)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(133)))), ((int)(((byte)(72)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridDetalle.DefaultCellStyle = dataGridViewCellStyle2;
            this.gridDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridDetalle.EnableHeadersVisualStyles = false;
            this.gridDetalle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.gridDetalle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.gridDetalle.Location = new System.Drawing.Point(10, 10);
            this.gridDetalle.Name = "gridDetalle";
            this.gridDetalle.ReadOnly = true;
            this.gridDetalle.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(119)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(133)))), ((int)(((byte)(72)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(17)))), ((int)(((byte)(17)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridDetalle.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gridDetalle.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.gridDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridDetalle.Size = new System.Drawing.Size(1059, 326);
            this.gridDetalle.Style = MetroFramework.MetroColorStyle.Orange;
            this.gridDetalle.TabIndex = 0;
            this.gridDetalle.UseStyleColors = true;
            // 
            // pnlResumen
            // 
            this.pnlResumen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.pnlResumen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResumen.Controls.Add(this.lblTotalKilos);
            this.pnlResumen.Controls.Add(this.lblTotalKilosValor);
            this.pnlResumen.Controls.Add(this.lblTotalCajones);
            this.pnlResumen.Controls.Add(this.lblTotalCajonesValor);
            this.pnlResumen.Controls.Add(this.lblCostoPromedio);
            this.pnlResumen.Controls.Add(this.lblCostoPromedioValor);
            this.pnlResumen.Location = new System.Drawing.Point(22, 34);
            this.pnlResumen.Name = "pnlResumen";
            this.pnlResumen.Padding = new System.Windows.Forms.Padding(10);
            this.pnlResumen.Size = new System.Drawing.Size(1081, 50);
            this.pnlResumen.TabIndex = 2;
            // 
            // lblTotalKilos
            // 
            this.lblTotalKilos.AutoSize = true;
            this.lblTotalKilos.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalKilos.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTotalKilos.Location = new System.Drawing.Point(15, 15);
            this.lblTotalKilos.Name = "lblTotalKilos";
            this.lblTotalKilos.Size = new System.Drawing.Size(82, 19);
            this.lblTotalKilos.TabIndex = 0;
            this.lblTotalKilos.Text = "Total Kilos:";
            this.lblTotalKilos.UseCustomBackColor = true;
            // 
            // lblTotalKilosValor
            // 
            this.lblTotalKilosValor.AutoSize = true;
            this.lblTotalKilosValor.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalKilosValor.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTotalKilosValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(178)))));
            this.lblTotalKilosValor.Location = new System.Drawing.Point(110, 15);
            this.lblTotalKilosValor.Name = "lblTotalKilosValor";
            this.lblTotalKilosValor.Size = new System.Drawing.Size(21, 19);
            this.lblTotalKilosValor.TabIndex = 1;
            this.lblTotalKilosValor.Text = "   ";
            this.lblTotalKilosValor.UseCustomBackColor = true;
            // 
            // lblTotalCajones
            // 
            this.lblTotalCajones.AutoSize = true;
            this.lblTotalCajones.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalCajones.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTotalCajones.Location = new System.Drawing.Point(296, 15);
            this.lblTotalCajones.Name = "lblTotalCajones";
            this.lblTotalCajones.Size = new System.Drawing.Size(102, 19);
            this.lblTotalCajones.TabIndex = 2;
            this.lblTotalCajones.Text = "Total Cajones:";
            this.lblTotalCajones.UseCustomBackColor = true;
            // 
            // lblTotalCajonesValor
            // 
            this.lblTotalCajonesValor.AutoSize = true;
            this.lblTotalCajonesValor.BackColor = System.Drawing.Color.Transparent;
            this.lblTotalCajonesValor.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblTotalCajonesValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(178)))));
            this.lblTotalCajonesValor.Location = new System.Drawing.Point(410, 15);
            this.lblTotalCajonesValor.Name = "lblTotalCajonesValor";
            this.lblTotalCajonesValor.Size = new System.Drawing.Size(21, 19);
            this.lblTotalCajonesValor.TabIndex = 3;
            this.lblTotalCajonesValor.Text = "   ";
            this.lblTotalCajonesValor.UseCustomBackColor = true;
            // 
            // lblCostoPromedio
            // 
            this.lblCostoPromedio.AutoSize = true;
            this.lblCostoPromedio.BackColor = System.Drawing.Color.Transparent;
            this.lblCostoPromedio.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblCostoPromedio.Location = new System.Drawing.Point(594, 15);
            this.lblCostoPromedio.Name = "lblCostoPromedio";
            this.lblCostoPromedio.Size = new System.Drawing.Size(122, 19);
            this.lblCostoPromedio.TabIndex = 4;
            this.lblCostoPromedio.Text = "Costo Promedio:";
            this.lblCostoPromedio.UseCustomBackColor = true;
            // 
            // lblCostoPromedioValor
            // 
            this.lblCostoPromedioValor.AutoSize = true;
            this.lblCostoPromedioValor.BackColor = System.Drawing.Color.Transparent;
            this.lblCostoPromedioValor.FontWeight = MetroFramework.MetroLabelWeight.Bold;
            this.lblCostoPromedioValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(178)))));
            this.lblCostoPromedioValor.Location = new System.Drawing.Point(725, 15);
            this.lblCostoPromedioValor.Name = "lblCostoPromedioValor";
            this.lblCostoPromedioValor.Size = new System.Drawing.Size(21, 19);
            this.lblCostoPromedioValor.TabIndex = 5;
            this.lblCostoPromedioValor.Text = "   ";
            this.lblCostoPromedioValor.UseCustomBackColor = true;
            // 
            // metroPanel1
            // 
            this.metroPanel1.AutoScroll = true;
            this.metroPanel1.Controls.Add(this.lblInfo);
            this.metroPanel1.Controls.Add(this.pnlResumen);
            this.metroPanel1.Controls.Add(this.pnlGrid);
            this.metroPanel1.Controls.Add(this.pnlBotones);
            this.metroPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.metroPanel1.HorizontalScrollbar = true;
            this.metroPanel1.HorizontalScrollbarBarColor = true;
            this.metroPanel1.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel1.HorizontalScrollbarSize = 10;
            this.metroPanel1.Location = new System.Drawing.Point(10, 60);
            this.metroPanel1.Name = "metroPanel1";
            this.metroPanel1.Size = new System.Drawing.Size(1143, 589);
            this.metroPanel1.TabIndex = 0;
            this.metroPanel1.VerticalScrollbar = true;
            this.metroPanel1.VerticalScrollbarBarColor = true;
            this.metroPanel1.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel1.VerticalScrollbarSize = 10;
            // 
            // DetalleOPForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1163, 659);
            this.Controls.Add(this.metroPanel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "DetalleOPForm";
            this.Padding = new System.Windows.Forms.Padding(10, 60, 10, 10);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Style = MetroFramework.MetroColorStyle.Orange;
            this.Load += new System.EventHandler(this.DetalleOPForm_Load);
            this.Shown += new System.EventHandler(this.DetalleOPForm_Shown);
            this.pnlBotones.ResumeLayout(false);
            this.pnlGrid.ResumeLayout(false);
            this.materialCard1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridDetalle)).EndInit();
            this.pnlResumen.ResumeLayout(false);
            this.pnlResumen.PerformLayout();
            this.metroPanel1.ResumeLayout(false);
            this.metroPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        // ==================== CONTROLES ====================
        private MetroFramework.Controls.MetroPanel metroPanel1;
        private MetroFramework.Controls.MetroLabel lblInfo;
        private System.Windows.Forms.Panel pnlResumen;
        private MetroFramework.Controls.MetroLabel lblTotalKilos;
        private MetroFramework.Controls.MetroLabel lblTotalKilosValor;
        private MetroFramework.Controls.MetroLabel lblTotalCajones;
        private MetroFramework.Controls.MetroLabel lblTotalCajonesValor;
        private MetroFramework.Controls.MetroLabel lblCostoPromedio;
        private MetroFramework.Controls.MetroLabel lblCostoPromedioValor;
        private System.Windows.Forms.Panel pnlGrid;
        private MaterialSkin.Controls.MaterialCard materialCard1;
        private MetroFramework.Controls.MetroGrid gridDetalle;
        private System.Windows.Forms.Panel pnlBotones;

        #endregion

        private Button btnExportarExcel;
        private Button btnCerrar;
    }
}