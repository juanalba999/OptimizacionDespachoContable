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
        private string rfcClienteSeleccionadoParaCalculo = null;
        private int idRegistroCalculoEnEdicion = -1; // -1 significa que es un cálculo nuevo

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
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtRFC.Text) ||
                string.IsNullOrWhiteSpace(txtCURP.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos obligatorios.", "Campos Vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validación de longitud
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

            string nombre = txtNombre.Text;
            string rfc = txtRFC.Text;
            string curp = txtCURP.Text;
            string tipoNegocio = cmbTipoNegocio.Text;
            bool tieneFirma = chkFirmaElectronica.Checked;

            string regimenActual = cmbRegimenActual.Text;

            bool tieneRegimenPrevio = !string.IsNullOrWhiteSpace(regimenActual) && regimenActual != "Ninguno";

            DateTime vencimientoFirma = chkFirmaElectronica.Checked ? dtpVencimientoFirma.Value : DateTime.Now;

            // 4. Guardado
            if (rfcClienteEnEdicion == null)
            {
                DatabaseHelper.GuardarCliente(nombre, rfc, curp, tipoNegocio, tieneRegimenPrevio, regimenActual, tieneFirma, vencimientoFirma);
                MessageBox.Show("Cliente nuevo guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                DatabaseHelper.ActualizarCliente(rfcClienteEnEdicion, nombre, rfc, curp, tipoNegocio, tieneRegimenPrevio, regimenActual, tieneFirma, vencimientoFirma);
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

            cmbTipoNegocio.SelectedIndex = -1;
            cmbRegimenActual.SelectedIndex = -1; // Limpiamos el nuevo combo box
            chkFirmaElectronica.Checked = false;

            this.rfcClienteEnEdicion = null;
        }

        private void CargarClientesEnGrid()
        {
            DataTable clientes = DatabaseHelper.ObtenerTodosLosClientes();

            dgvClientes.DataSource = clientes;

            dgvClientesResultados.DataSource = clientes;

            dgvClientesResultados.AutoGenerateColumns = false;
            dgvClientesResultados.Columns.Clear();
            dgvClientesResultados.Columns.Add(new DataGridViewTextBoxColumn { Name = "RFC", HeaderText = "RFC", DataPropertyName = "RFC" });
            dgvClientesResultados.Columns.Add(new DataGridViewTextBoxColumn { Name = "NombreCompleto", HeaderText = "Nombre", DataPropertyName = "NombreCompleto", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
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

                    cmbTipoNegocio.Text = clienteSeleccionado.TipoNegocio;

                    cmbRegimenActual.Text = clienteSeleccionado.RegimenActual;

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


        private void txtRFC_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRFC.Text) || txtRFC.Text.Length != 13)
            {
                errorProvider1.SetError(txtRFC, "El RFC debe tener exactamente 13 caracteres.");
            }
            else
            {
                errorProvider1.SetError(txtRFC, "");
            }
        }

        private void txtCURP_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCURP.Text) || txtCURP.Text.Length != 18)
            {
                errorProvider1.SetError(txtCURP, "La CURP es obligatoria y debe tener 18 caracteres.");
            }
            else
            {
                errorProvider1.SetError(txtCURP, "");
            }
        }

        private void txtIngresosR_Click(object sender, EventArgs e)
        {

        }
        private void LimpiarEtiquetasCalculo()
        {
            // Limpiamos PFAE
            lblBaseGravable.Text = "-";
            lblLimiteInferior.Text = "-";
            lblExcedente.Text = "-";
            lblTasaPFAE.Text = "-";
            lblMarginal.Text = "-";
            lblCuotaFija.Text = "-";
            lblTotalPFAE.Text = "-";

            // Limpiamos RESICO
            lblTasaRESICO.Text = "-";
            lblISRCausado.Text = "-";
            lblTotalRESICO.Text = "-";

            // Limpiamos IVA
            lblIVACobrado.Text = "-";
            lblIVAPagado.Text = "-";
            lblTotalIVA.Text = "-";
        }
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.rfcClienteSeleccionadoParaCalculo))
            {
                MessageBox.Show("Por favor, seleccione un cliente de la tabla (haciendo doble clic) antes de realizar un cálculo.", "Cliente no seleccionado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string valIngresos = txtIngresosR.Text.Trim();
            string valGastos = txtGastosR.Text.Trim();
            string valRetISR = txtRetISRR.Text.Trim();
            string valRetIVA = txtRetIVAR.Text.Trim();

            if (!double.TryParse(valIngresos, out double ingresos) ||
                !double.TryParse(valGastos, out double gastos))
            {
                MessageBox.Show("Por favor, ingrese valores numéricos en Ingresos y Gastos.", "Datos Faltantes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Detiene la ejecución si hay error
            }

            double retISR = 0;
            double retIVA = 0;
            if (!string.IsNullOrWhiteSpace(valRetISR)) double.TryParse(valRetISR, out retISR);
            if (!string.IsNullOrWhiteSpace(valRetIVA)) double.TryParse(valRetIVA, out retIVA);

            ResultadoCalculo desglose = MotorCalculoFiscal.GenerarDesgloseCompleto(ingresos, gastos, retISR, retIVA);
            Cliente clienteActual = DatabaseHelper.ObtenerClientePorRFC(this.rfcClienteSeleccionadoParaCalculo);

            lblIVACobrado.Text = $"$ {desglose.IvaCobrado:N2}";
            lblIVAPagado.Text = $"$ {desglose.IvaPagado:N2}";
            lblTotalIVA.Text = $"$ {desglose.IvaAPagar:N2}";

            string regimen = clienteActual.RegimenActual;

            if (regimen == "RESICO")
            {
                // Llenamos RESICO
                lblTasaRESICO.Text = $"{(desglose.TasaRESICO * 100):N2} %";
                lblISRCausado.Text = $"$ {desglose.IsrCausadoRESICO:N2}";
                lblTotalRESICO.Text = $"$ {desglose.IsrRESICO:N2}";

                // Apagamos PFAE
                lblBaseGravable.Text = "N/A"; lblLimiteInferior.Text = "N/A"; lblExcedente.Text = "N/A";
                lblTasaPFAE.Text = "N/A"; lblMarginal.Text = "N/A"; lblCuotaFija.Text = "N/A";
                lblTotalPFAE.Text = "N/A";

                MessageBox.Show($"Cálculo de RESICO generado con éxito.", "Cálculo Mensual", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (regimen == "PFAE")
            {
                // Llenamos PFAE
                lblBaseGravable.Text = $"$ {desglose.BaseGravable:N2}";
                lblLimiteInferior.Text = $"$ {desglose.LimiteInferior:N2}";
                lblExcedente.Text = $"$ {desglose.Excedente:N2}";
                lblTasaPFAE.Text = $"{(desglose.TasaPFAE * 100):N2} %";
                lblMarginal.Text = $"$ {desglose.ImpuestoMarginal:N2}";
                lblCuotaFija.Text = $"$ {desglose.CuotaFija:N2}";
                lblTotalPFAE.Text = $"$ {desglose.IsrPFAE:N2}";

                // Apagamos RESICO
                lblTasaRESICO.Text = "N/A"; lblISRCausado.Text = "N/A"; lblTotalRESICO.Text = "N/A";

                MessageBox.Show($"Cálculo de PFAE generado con éxito.", "Cálculo Mensual", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            if (regimen == "PFAE" || regimen == "Ninguno")
            {
                if (ingresos < gastos)
                {
                    lblBaseGravable.Text = "PÉRDIDA";
                    lblBaseGravable.ForeColor = System.Drawing.Color.Red;
                    lblTotalPFAE.Text = "$ 0.00";

                    MessageBox.Show("El registro indica pérdida.\nSe recomienda revisar la deducibilidad de los gastos.", "Observación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    lblBaseGravable.ForeColor = System.Drawing.Color.Black; // Color normal
                    lblBaseGravable.Text = $"$ {desglose.BaseGravable:N2}";
                }
            }
            else
            {
                // Si tiene "Ninguno" o "Por definir", llenamos AMBOS regímenes

                lblBaseGravable.Text = $"$ {desglose.BaseGravable:N2}";
                lblLimiteInferior.Text = $"$ {desglose.LimiteInferior:N2}";
                lblExcedente.Text = $"$ {desglose.Excedente:N2}";
                lblTasaPFAE.Text = $"{(desglose.TasaPFAE * 100):N2} %";
                lblMarginal.Text = $"$ {desglose.ImpuestoMarginal:N2}";
                lblCuotaFija.Text = $"$ {desglose.CuotaFija:N2}";
                lblTotalPFAE.Text = $"$ {desglose.IsrPFAE:N2}";

                lblTasaRESICO.Text = $"{(desglose.TasaRESICO * 100):N2} %";
                lblISRCausado.Text = $"$ {desglose.IsrCausadoRESICO:N2}";
                lblTotalRESICO.Text = $"$ {desglose.IsrRESICO:N2}";

                MessageBox.Show($"Cálculo generado con éxito.\n\n► RÉGIMEN RECOMENDADO: {desglose.Recomendacion}\n(Genera el menor pago de ISR en el mes)", "Comparativa Fiscal SAT", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btnGuardarCalculo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.rfcClienteSeleccionadoParaCalculo))
            {
                MessageBox.Show("Por favor, seleccione un cliente de la tabla (doble clic) antes de guardar el cálculo.", "Cliente no seleccionado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string valIngresos = txtIngresosR.Text.Replace("Ingresos", "").Trim();
            string valGastos = txtGastosR.Text.Replace("Gastos", "").Trim();

            if (!double.TryParse(valIngresos, out double ingresos) || !double.TryParse(valGastos, out double gastos))
            {
                MessageBox.Show("Por favor, asegúrese de que los ingresos y gastos tengan números válidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Extraer retenciones
            double retISR = 0;
            double retIVA = 0;
            string valRetISR = txtRetISRR.Text.Replace("Retención ISR", "").Trim();
            string valRetIVA = txtRetIVAR.Text.Replace("Retención IVA", "").Trim();
            if (!string.IsNullOrWhiteSpace(valRetISR)) double.TryParse(valRetISR, out retISR);
            if (!string.IsNullOrWhiteSpace(valRetIVA)) double.TryParse(valRetIVA, out retIVA);

            Cliente clienteActual = DatabaseHelper.ObtenerClientePorRFC(this.rfcClienteSeleccionadoParaCalculo);

            if (clienteActual != null)
            {
                ResultadoCalculo desglose = MotorCalculoFiscal.GenerarDesgloseCompleto(ingresos, gastos, retISR, retIVA);

                double isrFinal = desglose.Recomendacion == "RESICO" ? desglose.IsrRESICO : desglose.IsrPFAE;

                RegistroMensual nuevoRegistro = new RegistroMensual
                {
                    Id_Cliente = clienteActual.Id_Cliente,
                    Mes = DateTime.Now.Month,
                    Anio = DateTime.Now.Year,
                    IngresosSubtotal = ingresos,
                    GastosSubtotal = gastos,
                    ISR_Pagar = isrFinal > 0 ? isrFinal : 0,
                    IVA_Pagar = desglose.IvaAPagar > 0 ? desglose.IvaAPagar : 0
                };

                if (this.idRegistroCalculoEnEdicion == -1)
                {
                    RegistroDAL.InsertarRegistro(nuevoRegistro);
                    MessageBox.Show($"Declaración guardada con éxito.", "Guardado Correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    nuevoRegistro.Id_Registro = this.idRegistroCalculoEnEdicion;
                    RegistroDAL.ActualizarRegistro(nuevoRegistro);
                    MessageBox.Show($"Declaración actualizada y corregida con éxito.", "Actualización Correcta", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.idRegistroCalculoEnEdicion = -1;
                }

                dgvHistorial.DataSource = RegistroDAL.ObtenerHistorialPorCliente(clienteActual.Id_Cliente);

                // Limpiamos cajas
                txtIngresosR.Clear();
                txtGastosR.Clear();
                txtRetISRR.Clear();
                txtRetIVAR.Clear();
            }
            else
            {
                MessageBox.Show("Hubo un error al buscar al cliente en la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dgvClientesResultados_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string rfcSeleccionado = dgvClientesResultados.Rows[e.RowIndex].Cells["RFC"].Value.ToString();
                string nombreSeleccionado = dgvClientesResultados.Rows[e.RowIndex].Cells["NombreCompleto"].Value.ToString();

                this.rfcClienteSeleccionadoParaCalculo = rfcSeleccionado;
                this.idRegistroCalculoEnEdicion = -1;

                lblClienteSeleccionado.Text = $"Calculando impuestos para: {nombreSeleccionado} ({rfcSeleccionado})";

                txtIngresosR.Clear();
                txtGastosR.Clear();
                txtRetISRR.Clear();
                txtRetIVAR.Clear();

                LimpiarEtiquetasCalculo();

                Cliente clienteSeleccionadoBD = DatabaseHelper.ObtenerClientePorRFC(rfcSeleccionado);
                if (clienteSeleccionadoBD != null)
                {
                    DataTable historial = RegistroDAL.ObtenerHistorialPorCliente(clienteSeleccionadoBD.Id_Cliente);
                    dgvHistorial.DataSource = historial;
                    dgvHistorial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvHistorial.RowHeadersVisible = false;

                    if (clienteSeleccionadoBD.TieneFirma)
                    {
                        // Calculamos los días restando la fecha de vencimiento menos la de hoy
                        int diasRestantes = (clienteSeleccionadoBD.VencimientoFirma.Date - DateTime.Now.Date).Days;

                        if (diasRestantes < 0)
                        {
                            lblDiasFirma.Text = $"FIRMA VENCIDA HACE {Math.Abs(diasRestantes)} DÍAS";
                            lblDiasFirma.ForeColor = System.Drawing.Color.Red;
                        }
                        else if (diasRestantes <= 30)
                        {
                            lblDiasFirma.Text = $"Firma próxima a vencer (Faltan {diasRestantes} días)";
                            lblDiasFirma.ForeColor = System.Drawing.Color.Orange;
                        }
                        else
                        {
                            lblDiasFirma.Text = $"Firma vigente por {diasRestantes} días";
                            lblDiasFirma.ForeColor = System.Drawing.Color.Green;
                        }
                    }
                    else
                    {
                        lblDiasFirma.Text = "No cuenta con e.firma registrada.";
                        lblDiasFirma.ForeColor = System.Drawing.Color.Gray;
                    }
                }
            }
        }

        private void btnProyectarAnual_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.rfcClienteSeleccionadoParaCalculo))
            {
                MessageBox.Show("Seleccione un cliente primero.");
                return;
            }

            Cliente cliente = DatabaseHelper.ObtenerClientePorRFC(this.rfcClienteSeleccionadoParaCalculo);

            // Preguntar al usuario el modo de proyección
            DialogResult opcion = MessageBox.Show(
                "¿Desea realizar la proyección basada en el promedio de todo el historial del año?\n\n(Si elige 'No', se proyectará únicamente con los datos actuales de la pantalla)",
                "Configurar proyección",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (opcion == DialogResult.Cancel) return;

            double ingresosParaProyectar = 0;

            if (opcion == DialogResult.Yes)
            {
                // Caso A: Usar promedio histórico
                var stats = RegistroDAL.ObtenerEstadisticasAnuales(cliente.Id_Cliente, DateTime.Now.Year);
                if (stats.MesesRegistrados == 0)
                {
                    MessageBox.Show("El cliente no tiene historial guardado. Se usará el dato en pantalla.");
                    double.TryParse(txtIngresosR.Text, out ingresosParaProyectar);
                }
                else
                {
                    ingresosParaProyectar = stats.TotalIngresos / stats.MesesRegistrados;
                }
            }
            else
            {
                // Caso B: Proyectar solo con lo que escribió ahorita
                double.TryParse(txtIngresosR.Text, out ingresosParaProyectar);
            }

            // Llamamos a una versión ajustada del Evaluador de Alertas
            double proyeccionAnual = ingresosParaProyectar * 12;
            string alerta = (proyeccionAnual > 3500000) ? "RIESGO: Superará el límite de RESICO." : "SEGURO: Se mantiene en límites.";

            MessageBox.Show($"--- RESULTADO DE PROYECCIÓN ---\n\n" +
                            $"Basado en: $ {ingresosParaProyectar:N2} mensuales\n" +
                            $"Cierre estimado anual: $ {proyeccionAnual:N2}\n\n" +
                            $"{alerta}", "Proyección anual " + DateTime.Now.Year);
        }
        private void dgvHistorial_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                this.idRegistroCalculoEnEdicion = Convert.ToInt32(dgvHistorial.Rows[e.RowIndex].Cells["Id_Registro"].Value);

                txtIngresosR.Text = dgvHistorial.Rows[e.RowIndex].Cells["IngresosSubtotal"].Value.ToString();
                txtGastosR.Text = dgvHistorial.Rows[e.RowIndex].Cells["GastosSubtotal"].Value.ToString();

                txtRetISRR.Clear();
                txtRetIVAR.Clear();

                LimpiarEtiquetasCalculo();

                MessageBox.Show("Modo de edición. Realice los cambios en Ingresos/Gastos, vuelva a dar clic en 'Calcular desglose' y luego en 'Guardar'.", "Corregir Cálculo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void chkFirmaElectronica_CheckedChanged(object sender, EventArgs e)
        {
            dtpVencimientoFirma.Visible = chkFirmaElectronica.Checked;

            lblTituloFecha.Visible = chkFirmaElectronica.Checked;
        }
    }
}