using FEESC.Model.CDL.PracaEmpreendedor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PracaEmpreendedor.UserControlsVisualizarBoletim
{
    public partial class VisualizarContador : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void CarregarInformacoes(BcBoletimInformacaoCDL boletim)
        {
            tbxNome.Text = boletim.NomeContador;
            tbxTelefone.Text = !String.IsNullOrEmpty(boletim.TelefoneContador) ? "(" + boletim.TelefoneContador.Substring(0, 2) + ") " + boletim.TelefoneContador.Substring(2) : "";
            tbxEmail.Text = boletim.EmailContador;
            tbxCpfCnpj.Text = boletim.CpfCnpjContadorFormatado;
        }
    }
}