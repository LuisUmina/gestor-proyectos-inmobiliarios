
namespace gestor_proyectos_inmobiliarios
{
    partial class frmMain
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.rEGISTRARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rEPORTESToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.proyectoInmobiliarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clienteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listarProyectosPorFiltrosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.proyectosVendidosConSumaPreciosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.actualizarComentariosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.rEGISTRARToolStripMenuItem,
            this.rEPORTESToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(423, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // rEGISTRARToolStripMenuItem
            // 
            this.rEGISTRARToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.proyectoInmobiliarioToolStripMenuItem,
            this.clienteToolStripMenuItem});
            this.rEGISTRARToolStripMenuItem.Name = "rEGISTRARToolStripMenuItem";
            this.rEGISTRARToolStripMenuItem.Size = new System.Drawing.Size(77, 20);
            this.rEGISTRARToolStripMenuItem.Text = "REGISTRAR";
            // 
            // rEPORTESToolStripMenuItem
            // 
            this.rEPORTESToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.listarProyectosPorFiltrosToolStripMenuItem,
            this.proyectosVendidosConSumaPreciosToolStripMenuItem,
            this.actualizarComentariosToolStripMenuItem});
            this.rEPORTESToolStripMenuItem.Name = "rEPORTESToolStripMenuItem";
            this.rEPORTESToolStripMenuItem.Size = new System.Drawing.Size(72, 20);
            this.rEPORTESToolStripMenuItem.Text = "REPORTES";
            // 
            // proyectoInmobiliarioToolStripMenuItem
            // 
            this.proyectoInmobiliarioToolStripMenuItem.Name = "proyectoInmobiliarioToolStripMenuItem";
            this.proyectoInmobiliarioToolStripMenuItem.Size = new System.Drawing.Size(185, 22);
            this.proyectoInmobiliarioToolStripMenuItem.Text = "ProyectoInmobiliario";
            this.proyectoInmobiliarioToolStripMenuItem.Click += new System.EventHandler(this.proyectoInmobiliarioToolStripMenuItem_Click);
            // 
            // clienteToolStripMenuItem
            // 
            this.clienteToolStripMenuItem.Name = "clienteToolStripMenuItem";
            this.clienteToolStripMenuItem.Size = new System.Drawing.Size(185, 22);
            this.clienteToolStripMenuItem.Text = "Cliente";
            this.clienteToolStripMenuItem.Click += new System.EventHandler(this.clienteToolStripMenuItem_Click);
            // 
            // listarProyectosPorFiltrosToolStripMenuItem
            // 
            this.listarProyectosPorFiltrosToolStripMenuItem.Name = "listarProyectosPorFiltrosToolStripMenuItem";
            this.listarProyectosPorFiltrosToolStripMenuItem.Size = new System.Drawing.Size(204, 22);
            this.listarProyectosPorFiltrosToolStripMenuItem.Text = "ListarProyectosPorFiltros";
            this.listarProyectosPorFiltrosToolStripMenuItem.Click += new System.EventHandler(this.listarProyectosPorFiltrosToolStripMenuItem_Click);
            // 
            // proyectosVendidosConSumaPreciosToolStripMenuItem
            // 
            this.proyectosVendidosConSumaPreciosToolStripMenuItem.Name = "proyectosVendidosConSumaPreciosToolStripMenuItem";
            this.proyectosVendidosConSumaPreciosToolStripMenuItem.Size = new System.Drawing.Size(264, 22);
            this.proyectosVendidosConSumaPreciosToolStripMenuItem.Text = "ProyectosVendidosConSumaPrecios";
            this.proyectosVendidosConSumaPreciosToolStripMenuItem.Click += new System.EventHandler(this.proyectosVendidosConSumaPreciosToolStripMenuItem_Click);
            // 
            // actualizarComentariosToolStripMenuItem
            // 
            this.actualizarComentariosToolStripMenuItem.Name = "actualizarComentariosToolStripMenuItem";
            this.actualizarComentariosToolStripMenuItem.Size = new System.Drawing.Size(264, 22);
            this.actualizarComentariosToolStripMenuItem.Text = "ActualizarComentarios";
            this.actualizarComentariosToolStripMenuItem.Click += new System.EventHandler(this.actualizarComentariosToolStripMenuItem_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(423, 292);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "frmMain";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem rEGISTRARToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem proyectoInmobiliarioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clienteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rEPORTESToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listarProyectosPorFiltrosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem proyectosVendidosConSumaPreciosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem actualizarComentariosToolStripMenuItem;
    }
}

