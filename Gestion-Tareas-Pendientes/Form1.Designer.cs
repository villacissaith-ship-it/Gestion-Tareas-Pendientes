namespace GestionTareasPendientes
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtTarea;
        private System.Windows.Forms.Button btnAgregarTarea;
        private System.Windows.Forms.ListBox lstTareas;
        private System.Windows.Forms.Button btnEliminarTarea;
        private System.Windows.Forms.Button btnLimpiarLista;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblInstruccion;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtTarea = new System.Windows.Forms.TextBox();
            this.btnAgregarTarea = new System.Windows.Forms.Button();
            this.lstTareas = new System.Windows.Forms.ListBox();
            this.btnEliminarTarea = new System.Windows.Forms.Button();
            this.btnLimpiarLista = new System.Windows.Forms.Button();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblInstruccion = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // lblTitulo
            this.lblTitulo.Text = "Gestión de Tareas Pendientes";
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.Size = new System.Drawing.Size(360, 30);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);

            // lblInstruccion
            this.lblInstruccion.Text = "Ingrese una tarea:";
            this.lblInstruccion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInstruccion.Location = new System.Drawing.Point(20, 55);
            this.lblInstruccion.Size = new System.Drawing.Size(120, 20);

            // txtTarea
            this.txtTarea.Location = new System.Drawing.Point(20, 78);
            this.txtTarea.Size = new System.Drawing.Size(360, 28);
            this.txtTarea.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTarea.Name = "txtTarea";
            this.txtTarea.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTarea_KeyPress);

            // btnAgregarTarea
            this.btnAgregarTarea.Text = "Agregar Tarea";
            this.btnAgregarTarea.Location = new System.Drawing.Point(20, 115);
            this.btnAgregarTarea.Size = new System.Drawing.Size(360, 36);
            this.btnAgregarTarea.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAgregarTarea.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnAgregarTarea.ForeColor = System.Drawing.Color.White;
            this.btnAgregarTarea.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarTarea.Name = "btnAgregarTarea";
            this.btnAgregarTarea.Click += new System.EventHandler(this.btnAgregarTarea_Click);

            // lstTareas
            this.lstTareas.Location = new System.Drawing.Point(20, 165);
            this.lstTareas.Size = new System.Drawing.Size(360, 200);
            this.lstTareas.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstTareas.Name = "lstTareas";
            this.lstTareas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // btnEliminarTarea
            this.btnEliminarTarea.Text = "Eliminar Tarea";
            this.btnEliminarTarea.Location = new System.Drawing.Point(20, 378);
            this.btnEliminarTarea.Size = new System.Drawing.Size(360, 36);
            this.btnEliminarTarea.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEliminarTarea.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnEliminarTarea.ForeColor = System.Drawing.Color.White;
            this.btnEliminarTarea.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminarTarea.Name = "btnEliminarTarea";
            this.btnEliminarTarea.Click += new System.EventHandler(this.btnEliminarTarea_Click);

            // btnLimpiarLista
            this.btnLimpiarLista.Text = "Limpiar Lista";
            this.btnLimpiarLista.Location = new System.Drawing.Point(20, 424);
            this.btnLimpiarLista.Size = new System.Drawing.Size(360, 36);
            this.btnLimpiarLista.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLimpiarLista.BackColor = System.Drawing.Color.FromArgb(149, 165, 166);
            this.btnLimpiarLista.ForeColor = System.Drawing.Color.White;
            this.btnLimpiarLista.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiarLista.Name = "btnLimpiarLista";
            this.btnLimpiarLista.Click += new System.EventHandler(this.btnLimpiarLista_Click);

            // Form1
            this.ClientSize = new System.Drawing.Size(400, 480);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblInstruccion);
            this.Controls.Add(this.txtTarea);
            this.Controls.Add(this.btnAgregarTarea);
            this.Controls.Add(this.lstTareas);
            this.Controls.Add(this.btnEliminarTarea);
            this.Controls.Add(this.btnLimpiarLista);
            this.Name = "Form1";
            this.Text = "Gestión de Tareas Pendientes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.ResumeLayout(false);
        }
    }
}