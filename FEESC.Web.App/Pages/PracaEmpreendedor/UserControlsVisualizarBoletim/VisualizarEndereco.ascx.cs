using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PracaEmpreendedor.UserControlsVisualizarBoletim
{
    public partial class VisualizarEndereco : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void CarregarInformacoes(BcBoletimInformacaoCDL boletim)
        {
            tbxRua.Text = boletim.IdLogradouro.HasValue ? Singleton<LogradouroBLL>.Instance.SelectByKey(boletim.IdLogradouro.Value).Descricao : "";
            tbxNumero.Text = boletim.Numero;
            tbxBairro.Text = boletim.IdBairro.HasValue ? Singleton<BairroBLL>.Instance.SelectByKey(boletim.IdBairro.Value).Descricao : "";
            tbxComplemento.Text = boletim.Complemento;
            tbxCep.Text = !String.IsNullOrEmpty(boletim.CepCorrespondencia) ? Convert.ToDouble(boletim.Cep).ToString(@"00000\-000") : "";
            tbxAreaTotal.Text = boletim.AreaUtilizada + "m²";

            tbxMunicipioCorrespondencia.Text = boletim.IdMunicipioCorrespondencia.HasValue ? Singleton<MunicipioBLL>.Instance.SelectByKey(boletim.IdMunicipioCorrespondencia.Value).Descricao : "";
            tbxEstadoCorrespondencia.Text = boletim.IdEstadoCorrespondencia.HasValue ? Singleton<EstadoBLL>.Instance.SelectByKey(boletim.IdEstadoCorrespondencia.Value).Descricao : "";
            tbxRuaCorrespondencia.Text = boletim.IdLogradouroCorrespondencia.HasValue ? Singleton<LogradouroBLL>.Instance.SelectByKey(boletim.IdLogradouroCorrespondencia.Value).Descricao : boletim.LogradouroCorrespondencia;
            tbxBairroCorrespondencia.Text = boletim.IdBairroCorrespondencia.HasValue ? Singleton<BairroBLL>.Instance.SelectByKey(boletim.IdBairroCorrespondencia.Value).Descricao : boletim.BairroCorrespondencia;
            tbxCepCorrespondencia.Text = !String.IsNullOrEmpty(boletim.CepCorrespondencia) ? Convert.ToDouble(boletim.CepCorrespondencia).ToString(@"00000\-000") : "";
            tbxNumeroCorrespondencia.Text = boletim.NumeroCorrespondencia;
            tbxComplementoCorrespondencia.Text = boletim.ComplementoCorrespondencia;
        }
    }
}