
namespace gestor_proyectos_inmobiliarios
{
    partial class frmListarProyectosPorFiltros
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cbDistrito = new System.Windows.Forms.ComboBox();
            this.txtMetraje = new System.Windows.Forms.TextBox();
            this.txtCantHabitaciones = new System.Windows.Forms.TextBox();
            this.lstProyecto = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader9 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader10 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader11 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader12 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnBuscar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(163, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "FILTRO OBLIGATTORIO";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(442, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "FILTRO OPCIONAL";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(139, 47);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "txtDistrito";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(383, 73);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Cant. Habitaciones:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(383, 47);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(45, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Metraje:";
            // 
            // cbDistrito
            // 
            this.cbDistrito.FormattingEnabled = true;
            this.cbDistrito.Items.AddRange(new object[] {
            "Lince",
            "San Isidro",
            "Jesus María",
            "San Borja",
            "San Miguel",
            "Magdalena"});
            this.cbDistrito.Location = new System.Drawing.Point(195, 44);
            this.cbDistrito.Name = "cbDistrito";
            this.cbDistrito.Size = new System.Drawing.Size(121, 21);
            this.cbDistrito.TabIndex = 5;
            // 
            // txtMetraje
            // 
            this.txtMetraje.Location = new System.Drawing.Point(494, 44);
            this.txtMetraje.Name = "txtMetraje";
            this.txtMetraje.Size = new System.Drawing.Size(121, 20);
            this.txtMetraje.TabIndex = 6;
            // 
            // txtCantHabitaciones
            // 
            this.txtCantHabitaciones.Location = new System.Drawing.Point(494, 70);
            this.txtCantHabitaciones.Name = "txtCantHabitaciones";
            this.txtCantHabitaciones.Size = new System.Drawing.Size(121, 20);
            this.txtCantHabitaciones.TabIndex = 7;
            // 
            // lstProyecto
            // 
            this.lstProyecto.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader6,
            this.columnHeader7,
            this.columnHeader8,
            this.columnHeader9,
            this.columnHeader10,
            this.columnHeader11,
            this.columnHeader12});
            this.lstProyecto.HideSelection = false;
            this.lstProyecto.Location = new System.Drawing.Point(12, 142);
            this.lstProyecto.Name = "lstProyecto";
            this.lstProyecto.Size = new System.Drawing.Size(724, 348);
            this.lstProyecto.TabIndex = 25;
            this.lstProyecto.UseCompatibleStateImageBehavior = false;
            this.lstProyecto.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Codigo";
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "NombrePropietario";
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "MovilPropietario";
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Estado";
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "CantHabitaciones";
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "CantEstacionamientos";
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "CuentaDeposito";
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "Metraje";
            // 
            // columnHeader9
            // 
            this.columnHeader9.Text = "Precio";
            // 
            // columnHeader10
            // 
            this.columnHeader10.Text = "Distrito";
            // 
            // columnHeader11
            // 
            this.columnHeader11.Text = "Descripcion";
            // 
            // columnHeader12
            // 
            this.columnHeader12.Text = "Comentario";
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(258, 100);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(225, 23);
            this.btnBuscar.TabIndex = 26;
            this.btnBuscar.Text = "BUSCAR";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // frmListarProyectosPorFiltros
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(747, 500);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.lstProyecto);
            this.Controls.Add(this.txtCantHabitaciones);
            this.Controls.Add(this.txtMetraje);
            this.Controls.Add(this.cbDistrito);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmListarProyectosPorFiltros";
            this.Text = "ListarProyectosPorFiltros";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbDistrito;
        private System.Windows.Forms.TextBox txtMetraje;
        private System.Windows.Forms.TextBox txtCantHabitaciones;
        private System.Windows.Forms.ListView lstProyecto;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.ColumnHeader columnHeader9;
        private System.Windows.Forms.ColumnHeader columnHeader10;
        private System.Windows.Forms.ColumnHeader columnHeader11;
        private System.Windows.Forms.ColumnHeader columnHeader12;
        private System.Windows.Forms.Button btnBuscar;
    }
}