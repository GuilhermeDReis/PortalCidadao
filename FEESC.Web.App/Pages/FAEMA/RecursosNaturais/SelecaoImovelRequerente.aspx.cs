using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Model.BLL.Faema;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.FAEMA.RecursosNaturais
{
    public partial class SelecaoImovelRequerente : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UcPesquisaImovelSIATU.OnMostrarPopupAvisoCallback += UcPesquisaImovelSIATU_OnMostrarPopupAvisoCallback;

            if (!IsPostBack)
            {
                if (!Master.ExisteEtapa(this))
                {
                    Master.InserirEtapa(Master.NovaEtapa("Seleção do imóvel/lote e requerente", this));
                }
                Master.RetirarEtapasPosteriores(this);
                Master.AtualizarEtapas();

                CarregarComponentes();
            }
            else
            {
                Master.AtualizarEtapas();
            }

            rbRural.ClientVisible = !Master.AberturaProcesso.TipoProcesso.Id.Equals((int)GnProcessoBLL.SwFiscTipoProcesso.AvervacaoAreaVerde);

            rbUrbana.ClientVisible = !Master.AberturaProcesso.TipoProcesso.Id.Equals((int)GnProcessoBLL.SwFiscTipoProcesso.AverbacaoReservaLegal);

        }

        void CarregarComponentes()
        {
            if (Master.AberturaProcesso.IdRequerente > 0)
            {
                if (Master.AberturaProcesso.IdRequerente == Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id)
                {
                    rbSim.Checked = true;
                    rbNao.Checked = !rbSim.Checked;
                }
                else
                {
                    rbNao.Checked = true;
                    rbSim.Checked = !rbNao.Checked;
                    UcPesquisaPessoaFAEMA.sSessionIdPessoa = Master.AberturaProcesso.IdRequerente;
                    UcPesquisaPessoaFAEMA.AtualizaPessoaConsulta();
                }
            }

            if (Master.AberturaProcesso.TipoArea == TipoArea.Rural)
            {
                rbRural.Checked = true;
                txtImovelRural_Logradouro.Text = Master.AberturaProcesso.LogradouroRural;
                txtImovelRural_NumeroINCRA.Text = Master.AberturaProcesso.NumeroINCRA;
                txtLocalidade.Text = Master.AberturaProcesso.BairroRural;
            }
            else if (Master.AberturaProcesso.TipoArea == TipoArea.Urbana)
            {
                UcPesquisaImovelSIATU.SessionImovel = Master.AberturaProcesso.Imovel;
            }

            txtNroMatricula.Text = Master.AberturaProcesso.NumeroMatricula;

        }

        void UcPesquisaImovelSIATU_OnMostrarPopupAvisoCallback(string msg, DevExpress.Web.ASPxWebControl control)
        {
            Master.MostrarAvisoCallback(msg, control);
        }

        protected void btnVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect(Master.PathEtapaAnterior(this));
        }

        protected void btnAvancar_Click(object sender, EventArgs e)
        {
            try
            {
                int idRequerente = GetRequerenteProcesso();
                string erros = string.Empty;

                if (idRequerente <= 0)
                {
                    erros += "Selecione o requerente do processo!";
                }
                else
                {
                    Master.AberturaProcesso.IdRequerente = idRequerente;
                }
                if (rbUrbana.Checked)
                {
                    Master.AberturaProcesso.TipoArea = TipoArea.Urbana;
                    Master.AberturaProcesso.LogradouroRural =
                        Master.AberturaProcesso.NumeroINCRA =
                            Master.AberturaProcesso.ComplementoRural = string.Empty;

                    if (GetImovelLote() != null)
                    {
                        Master.AberturaProcesso.Imovel = GetImovelLote();
                    }
                    else
                    {
                        erros += "Selecione um imóvel!<br /><br />";
                    }
                }
                else
                {
                    Master.AberturaProcesso.TipoArea = TipoArea.Rural;
                    Master.AberturaProcesso.Imovel = null;
                    if (string.IsNullOrEmpty(txtImovelRural_Logradouro.Text.Trim()) ||
                        string.IsNullOrEmpty(txtImovelRural_NumeroINCRA.Text.Trim()) ||
                        string.IsNullOrEmpty(txtLocalidade.Text.Trim()))
                    {
                        erros += "Informe todos os dados corretamente!<br /><br />";
                    }
                    else
                    {
                        Master.AberturaProcesso.LogradouroRural = txtImovelRural_Logradouro.Text.Trim();
                        Master.AberturaProcesso.NumeroINCRA = txtImovelRural_NumeroINCRA.Text.Trim();
                        Master.AberturaProcesso.ComplementoRural = memoImovelRural_Complemento.Text.Trim();
                        Master.AberturaProcesso.BairroRural = txtLocalidade.Text;
                    }
                }

                if (string.IsNullOrEmpty(txtNroMatricula.Text.Trim()))
                {
                    erros += "A informação da matrícula do imóvel é obrigatória!<br /><br />";
                }
                else
                {
                    Master.AberturaProcesso.NumeroMatricula = txtNroMatricula.Text.Trim();
                }

                if (!string.IsNullOrEmpty(erros))
                {
                    Master.MostrarAviso("Algum(ns) campos não foi(ram) preenchido(s) corretamente: <br /><br />" + erros);
                }
                else
                {
                    Response.Redirect("SelecaoClassificacao.aspx");
                }
            }
            catch (ThreadAbortException)
            {
                //Este catch foi criado pq o Response.Redirect lança a excessão ao parar de executar 
             
            }
            catch (Exception ex)
            {
                LogToken lt = Global.Log(ex);
                Master.MostrarAviso("Ocorreu um erro ao tentar prosseguir com a abertura do processo. <br />Código do erro: " + lt.Token);
            }
        }

        int GetRequerenteProcesso()
        {
            if (rbSim.Checked)
            {
                return Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id;
            }
            if (rbNao.Checked)
            {
                return UcPesquisaPessoaFAEMA.sSessionIdPessoa;
            }
            return 0;
        }

        ViImovelCDL GetImovelLote()
        {
            if (rbUrbana.Checked)
            {
                return UcPesquisaImovelSIATU.SessionImovel;
            }
            return null;
        }
    }
}