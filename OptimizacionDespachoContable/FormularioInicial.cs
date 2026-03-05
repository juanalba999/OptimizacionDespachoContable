using ReaLTaiizor.Forms;
using System;
using System.Data;
using System.Windows.Forms;

namespace OptimizacionDespachoContable
{
    public partial class FormularioInicial : PoisonForm
    {
        // Variable de estado
        private string rfcClienteEnEdicion = null;

        // Constructor
        public FormularioInicial()
        {
            InitializeComponent();

            this.WindowState = FormWindowState.Maximized;

            this.FormBorderStyle = FormBorderStyle.None;
        }

        private void FormularioInicial_Load(object sender, EventArgs e)
        {
            cmbTipoNegocio.Items.AddRange(new string[] { "Servicios", "Comercio", "Restaurante", "Local", "Otros" });

            DatabaseHelper.InicializarBaseDeDatos();

            dgvClientes.AutoGenerateColumns = false;
            dgvClientes.Columns.Clear();

            DataGridViewTextBoxColumn rfcCol = new DataGridViewTextBoxColumn();
            rfcCol.Name = "RFC";
            rfcCol.HeaderText = "RFC";
            rfcCol.DataPropertyName = "RFC";
            dgvClientes.Columns.Add(rfcCol);

            DataGridViewTextBoxColumn nombreCol = new DataGridViewTextBoxColumn();
            nombreCol.Name = "NombreCompleto";
            nombreCol.HeaderText = "Nombre Completo";
            nombreCol.DataPropertyName = "NombreCompleto";
            nombreCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvClientes.Columns.Add(nombreCol);

            DataGridViewTextBoxColumn fechaCol = new DataGridViewTextBoxColumn();
            fechaCol.Name = "FechaRegistro";
            fechaCol.HeaderText = "Fecha de Registro";
            fechaCol.DataPropertyName = "FechaRegistro";
            dgvClientes.Columns.Add(fechaCol);

            DataGridViewButtonColumn btnCol = new DataGridViewButtonColumn();
            btnCol.Name = "colEliminar";
            btnCol.HeaderText = "Acción";
            btnCol.Text = "Eliminar";
            btnCol.UseColumnTextForButtonValue = true;
            dgvClientes.Columns.Add(btnCol);

            CargarClientesEnGrid();
        }
        private void btnGuardarRegistro_Click(object sender, EventArgs e)
        {
            //Validación de campos vacíos
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtRFC.Text) ||
                string.IsNullOrWhiteSpace(txtCURP.Text) ||
                string.IsNullOrWhiteSpace(txtIngresos.Text) ||
                string.IsNullOrWhiteSpace(txtGastos.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos obligatorios.", "Campos Vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Validación de longitud
            if (txtRFC.Text.Length != 13)
            {
                MessageBox.Show("El RFC debe tener 13 caracteres.", "Error de RFC", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRFC.Focus();
                return;
            }

            if (txtCURP.Text.Length != 18)
            {
                MessageBox.Show("La CURP es obligatoria y debe tener 18 caracteres.", "Error de CURP", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCURP.Focus();
                return;
            }

            //Validación de números
            if (!double.TryParse(txtIngresos.Text, out double ingresos) || !double.TryParse(txtGastos.Text, out double gastos))
            {
                MessageBox.Show("Por favor, ingrese valores numéricos válidos.", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Guardado
            string nombre = txtNombre.Text;
            string rfc = txtRFC.Text;
            string curp = txtCURP.Text;
            string tipoNegocio = cmbTipoNegocio.Text;
            bool tieneFirma = chkFirmaElectronica.Checked;

            if (rfcClienteEnEdicion == null)
            {
                DatabaseHelper.GuardarCliente(nombre, rfc, curp, ingresos, gastos, tipoNegocio, tieneFirma);
                MessageBox.Show("Cliente nuevo guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                DatabaseHelper.ActualizarCliente(rfcClienteEnEdicion, nombre, rfc, curp, ingresos, gastos, tipoNegocio, tieneFirma);
                MessageBox.Show("Cliente actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            CargarClientesEnGrid();
            btnLimpiarCampos_Click(sender, e);

            errorProvider1.Clear();
        }

        private void btnLimpiarCampos_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtCURP.Clear();
            txtRFC.Clear();
            txtGastos.Clear();
            txtIngresos.Clear();
            cmbTipoNegocio.SelectedIndex = -1;
            chkFirmaElectronica.Checked = false;
            this.rfcClienteEnEdicion = null;
        }

        private void CargarClientesEnGrid()
        {
            DataTable clientes = DatabaseHelper.ObtenerTodosLosClientes();
            dgvClientes.DataSource = clientes;
        }

        private void dgvClientes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvClientes.Columns[e.ColumnIndex].Name != "colEliminar")
            {
                string rfcSeleccionado = dgvClientes.Rows[e.RowIndex].Cells["RFC"].Value.ToString();
                Cliente clienteSeleccionado = DatabaseHelper.ObtenerClientePorRFC(rfcSeleccionado);

                if (clienteSeleccionado != null)
                {
                    txtNombre.Text = clienteSeleccionado.NombreCompleto;
                    txtRFC.Text = clienteSeleccionado.RFC;
                    txtCURP.Text = clienteSeleccionado.CURP;
                    txtIngresos.Text = clienteSeleccionado.IngresosMensuales.ToString();
                    txtGastos.Text = clienteSeleccionado.GastosMensuales.ToString();
                    cmbTipoNegocio.Text = clienteSeleccionado.TipoNegocio;
                    chkFirmaElectronica.Checked = clienteSeleccionado.TieneFirma;
                    this.rfcClienteEnEdicion = clienteSeleccionado.RFC;
                }
            }
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvClientes.Columns[e.ColumnIndex].Name == "colEliminar")
            {
                string rfcParaEliminar = dgvClientes.Rows[e.RowIndex].Cells["RFC"].Value.ToString();
                string nombreCliente = dgvClientes.Rows[e.RowIndex].Cells["NombreCompleto"].Value.ToString();

                DialogResult confirmacion = MessageBox.Show(
                    $"¿Está seguro de que desea eliminar permanentemente al cliente:\n\nRFC: {rfcParaEliminar}\nNombre: {nombreCliente}",
                    "Confirmar Eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Exclamation);

                if (confirmacion == DialogResult.Yes)
                {
                    DatabaseHelper.EliminarCliente(rfcParaEliminar);
                    CargarClientesEnGrid();

                    if (rfcParaEliminar == rfcClienteEnEdicion)
                    {
                        btnLimpiarCampos_Click(sender, e);
                    }
                }
            }
        }

        private void poisonLabel2_Click(object sender, EventArgs e)
        {

        }

        private void poisonLabel3_Click(object sender, EventArgs e)
        {

        }

        private void txtIngresos_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Comprueba si la tecla presionada NO es:
            // 1. Una tecla de control (como Borrar, Copiar, Pegar)
            // 2. Un número (dígito)
            // 3. Un punto decimal ('.')
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                // Si no es ninguna de esas, "maneja" el evento, lo que significa
                // que la tecla se ignora y no se escribe en el TextBox
                e.Handled = true;
            }

            // Solo permite UN punto decimal
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                // Si el usuario presiona '.' y ya existe un '.', ignóralo
                e.Handled = true;
            }
        }

        private void txtGastos_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Comprueba si la tecla presionada NO es:
            // 1. Una tecla de control (como Borrar, Copiar, Pegar)
            // 2. Un número (dígito)
            // 3. Un punto decimal ('.')
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                // Si no es ninguna de esas, "maneja" el evento, lo que significa
                // que la tecla se ignora y no se escribe en el TextBox.
                e.Handled = true;
            }

            // Lógica extra: Solo permite UN punto decimal
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                // Si el usuario presiona '.' y ya existe un '.', ignóralo.
                e.Handled = true;
            }
        }
        // Evento para validar RFC al salir de la caja de texto
        private void txtRFC_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRFC.Text) || txtRFC.Text.Length != 13)
            {
                // Muestra el ícono de error y el mensaje flotante
                errorProvider1.SetError(txtRFC, "El RFC debe tener exactamente 13 caracteres.");
            }
            else
            {
                // Si está bien, borra el error
                errorProvider1.SetError(txtRFC, "");
            }
        }

        // Evento para validar CURP al salir de la caja de texto
        private void txtCURP_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            //Validamos que tenga 18 caracteres
            if (string.IsNullOrWhiteSpace(txtCURP.Text) || txtCURP.Text.Length != 18)
            {
                errorProvider1.SetError(txtCURP, "La CURP es obligatoria y debe tener 18 caracteres.");
            }
            else
            {
                errorProvider1.SetError(txtCURP, "");
            }
        }
    }
}