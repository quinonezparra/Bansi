using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ApiExamen.Services;
using ApiExamen.Enum;
using ApiExamen.Models;

namespace Bansi
{
    public partial class frm_principal : Form
    {
        private clsExamen examen =
        new clsExamen();
        public frm_principal()
        {
            InitializeComponent();
        }

        private void ConfigurarConexion()
        {
            if (rd_ado.Checked)
            {
                examen.TipoConexion =
                    TipoConexion.AdoNet;

                examen.ConnectionString =
                    "Server=localhost;Database=BdiExamen;Trusted_Connection=True;TrustServerCertificate=True;";
            }
            else
            {
                examen.TipoConexion =
                    TipoConexion.WebService;

                examen.UrlApi =
                    "https://localhost:7166";
            }
        }

        private async void btn_agregar_Click(object sender, EventArgs e)
        {
            try
            {
                ConfigurarConexion();

                var resultado =
                    await examen.AgregarExamen(
                        Convert.ToInt32(txtId.Text),
                        txtnombre.Text,
                        txtdescripcion.Text);

                txtmensajes.Text =
                    resultado.DescripcionRetorno;

                if (resultado.Correcto)
                {
                    Consultar();
                }
            }
            catch (Exception ex)
            {
                txtmensajes.Text = ex.Message;
            }
        }

        private async Task Consultar()
        {
            try
            {
                ConfigurarConexion();

                int? id = null;

                if (!string.IsNullOrWhiteSpace(txtId.Text))
                {
                    id = Convert.ToInt32(txtId.Text);
                }

                List<Examen> lista =
                    await examen.ConsultarExamen(
                        id,
                        txtnombre.Text,
                        txtdescripcion.Text);

                dgvExamen.DataSource = lista;

                txtmensajes.Text =
                    "Consulta realizada correctamente";
            }
            catch (Exception ex)
            {
                txtmensajes.Text = ex.Message;
            }
        }

        private async void btn_actualizar_Click(object sender, EventArgs e)
        {
            try
            {
                ConfigurarConexion();

                var resultado =
                    await examen.ActualizarExamen(
                        Convert.ToInt32(txtId.Text),
                        txtnombre.Text,
                        txtdescripcion.Text);

                txtmensajes.Text =
                    resultado.DescripcionRetorno;

                if (resultado.Correcto)
                {
                    Consultar();
                }
            }
            catch (Exception ex)
            {
                txtmensajes.Text = ex.Message;
            }
        }

        private async void btn_eliminar_Click(object sender, EventArgs e)
        {
            try
            {
                ConfigurarConexion();

                var resultado =
                    await examen.EliminarExamen(
                        Convert.ToInt32(txtId.Text));

                txtmensajes.Text =
                    resultado.DescripcionRetorno;

                if (resultado.Correcto)
                {
                    Consultar();
                }
            }
            catch (Exception ex)
            {
                txtmensajes.Text = ex.Message;
            }
        }

        private async void btn_consultar_Click(object sender, EventArgs e)
        {
            await Consultar();
        }

        private void frm_principal_Load(object sender, EventArgs e)
        {
            dgvExamen.AlternatingRowsDefaultCellStyle
        .BackColor = Color.LightGray;

            dgvExamen.RowsDefaultCellStyle
                .BackColor = Color.White;

            dgvExamen.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void dgvExamen_DoubleClick(object sender, EventArgs e)
        {
            txtId.Text =
        dgvExamen.CurrentRow.Cells["Id"]
            .Value.ToString();

            txtnombre.Text =
                dgvExamen.CurrentRow.Cells["Nombre"]
                    .Value.ToString();

            txtdescripcion.Text =
                dgvExamen.CurrentRow.Cells["Descripcion"]
                    .Value.ToString();
        }
    }
}
