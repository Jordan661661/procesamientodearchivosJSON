using System.Windows.Forms;

namespace procesamientodearchivosJSON
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvRegistros;
        private TextBox txtId;
        private TextBox txtNombre;
        private TextBox txtEdad;
        private TextBox txtCorreo;
        private Button btnCrear;
        private Button btnEditar;
        private Button btnEliminar;
        private Button btnBuscar;
        private Button btnCargar;
        private Button btnAbrir;
        private Label lblId;
        private Label lblNombre;
        private Label lblEdad;
        private Label lblCorreo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblId = new Label();
            txtId = new TextBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblEdad = new Label();
            txtEdad = new TextBox();
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            btnCrear = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            btnBuscar = new Button();
            btnCargar = new Button();
            btnAbrir = new Button();
            dgvRegistros = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvRegistros).BeginInit();
            SuspendLayout();
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(4, 67);
            lblId.Name = "lblId";
            lblId.Size = new Size(25, 20);
            lblId.TabIndex = 0;
            lblId.Text = "Id:";
            // 
            // txtId
            // 
            txtId.Location = new Point(51, 60);
            txtId.Name = "txtId";
            txtId.Size = new Size(55, 27);
            txtId.TabIndex = 1;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(117, 63);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(67, 20);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(187, 60);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(172, 27);
            txtNombre.TabIndex = 3;
            // 
            // lblEdad
            // 
            lblEdad.AutoSize = true;
            lblEdad.Location = new Point(361, 67);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new Size(46, 20);
            lblEdad.TabIndex = 4;
            lblEdad.Text = "Edad:";
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(413, 64);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(108, 27);
            txtEdad.TabIndex = 5;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(548, 67);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(57, 20);
            lblCorreo.TabIndex = 6;
            lblCorreo.Text = "Correo:";
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(611, 63);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(178, 27);
            txtCorreo.TabIndex = 7;
            // 
            // btnCrear
            // 
            btnCrear.Location = new Point(32, 115);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(110, 28);
            btnCrear.TabIndex = 8;
            btnCrear.Text = "Agregar";
            btnCrear.UseVisualStyleBackColor = true;
            btnCrear.Click += btnCrear_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(148, 115);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(70, 28);
            btnEditar.TabIndex = 9;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(238, 115);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(110, 28);
            btnEliminar.TabIndex = 10;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(375, 115);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(110, 28);
            btnBuscar.TabIndex = 11;
            btnBuscar.Text = "Buscar por Id";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnCargar
            // 
            btnCargar.Location = new Point(518, 115);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(110, 28);
            btnCargar.TabIndex = 12;
            btnCargar.Text = "Refrescar";
            btnCargar.UseVisualStyleBackColor = true;
            btnCargar.Click += btnCargar_Click;
            // 
            // btnAbrir
            // 
            btnAbrir.Location = new Point(333, 26);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(110, 28);
            btnAbrir.TabIndex = 13;
            btnAbrir.Text = "Abrir JSON";
            btnAbrir.UseVisualStyleBackColor = true;
            btnAbrir.Click += btnAbrir_Click;
            // 
            // dgvRegistros
            // 
            dgvRegistros.AllowUserToAddRows = false;
            dgvRegistros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRegistros.ColumnHeadersHeight = 29;
            dgvRegistros.Location = new Point(12, 162);
            dgvRegistros.Name = "dgvRegistros";
            dgvRegistros.ReadOnly = true;
            dgvRegistros.RowHeadersWidth = 51;
            dgvRegistros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRegistros.Size = new Size(760, 340);
            dgvRegistros.TabIndex = 13;
            dgvRegistros.SelectionChanged += dgvRegistros_SelectionChanged;
            // 
            // Form1
            // 
            ClientSize = new Size(800, 514);
            Controls.Add(lblId);
            Controls.Add(txtId);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(lblEdad);
            Controls.Add(txtEdad);
            Controls.Add(lblCorreo);
            Controls.Add(txtCorreo);
            Controls.Add(btnCrear);
            Controls.Add(btnEditar);
            Controls.Add(btnEliminar);
            Controls.Add(btnBuscar);
            Controls.Add(btnCargar);
            Controls.Add(btnAbrir);
            Controls.Add(dgvRegistros);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Registros JSON";
            ((System.ComponentModel.ISupportInitialize)dgvRegistros).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
