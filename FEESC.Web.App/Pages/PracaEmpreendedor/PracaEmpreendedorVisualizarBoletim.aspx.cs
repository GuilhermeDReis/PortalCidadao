using FEESC.Framework;
using FEESC.Model.BLL.PracaEmpreendedor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PracaEmpreendedor
{
    public partial class PracaEmpreendedorVisualizarBoletim : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Params["idbl"] != null)
            {
                var boletim = Singleton<BcBoletimInformacaoBLL>.Instance.SelectByKey(Convert.ToInt32(Request.Params["idbl"]));
                userControlVisualizarInformacoesBasicas.CarregarInformacoes(boletim);
                userControlVisualizarEndereco.CarregarInformacoes(boletim);
                userControlVisualizarContador.CarregarInformacoes(boletim);
                userControlVisualizarAtividadesEconomicas.CarregarInformacoes(boletim);
                userControlVisualizarSocios.CarregarInformacoes(boletim);
            }
        }
    }
}