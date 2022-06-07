using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using FEESC.Model.CDL;
using FEESC.Model.BLL;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Siatu;
using System.Collections.Generic;

namespace FEESC.Web.App.Cadastro {
    public partial class CadPessoa : System.Web.UI.Page {
        protected void Page_Load(object sender, EventArgs e) {
            lblAtos.Text = "";
            lblAtividades.Text = "";
            if (!IsPostBack) {
                int i = 1;
                int x = 1;
                string atividades = "";
                string atos = "";
                ViPessoaTodasCDL pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
                if (pessoa != null)
                {
                    IList<AtividadeEconomicaCNAECDL> listaatividade = Singleton<AtividadeEconomicaCNAEBLL>.Instance.ListaCNAEPorPessoa(pessoa.Id);
                    foreach (AtividadeEconomicaCNAECDL ativ in listaatividade)
                    {
                        if (atividades.Length == 0)
                            atividades = string.Concat(i.ToString(), " - ", ativ.Descricao, "<br>");
                        else
                            atividades = string.Concat(atividades, i.ToString(), " - ", ativ.Descricao, "<br>");
                        i++;
                        foreach (AtoCDL ato in ativ.Atos) {
                            if (atos.Length == 0)
                                atos = string.Concat(x.ToString(), " - ", ato.Descricao, "<br>");
                            else
                                atos = string.Concat(atos, x.ToString(), " - ", ato.Descricao, "<br>");
                            x++;
                            }
                        }
                    if (atividades.Length == 0)
                        lblAtividades.Text = "Não possui Atividade CNAE";
                    else
                        lblAtividades.Text = String.Concat("Sua(s) atividade(s) cadastradas junto a Prefeitura de Blumenau: ", "<br>", atividades);
                    if (atos.Length == 0)
                        lblAtos.Text = "Não possui Atos da Vigilância Sanitária mapeados para a sua atividade CNAE";
                    else
                        lblAtos.Text = string.Concat("Atos da Vigilância Sanitária relacionados com sua Atividade CNAE: ", "<br>", atos);
                    }
                }
            }
        }
    }

