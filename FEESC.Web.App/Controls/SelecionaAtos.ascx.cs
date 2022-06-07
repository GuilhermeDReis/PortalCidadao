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
using System.Collections.Generic;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL;
using System.Linq;

namespace FEESC.Web.App.Controls
{
    public partial class TabelaAlvara : System.Web.UI.UserControl
    {
        private ViPessoaTodasCDL _pessoa;
        public bool possuiAtivMapeada;
        public double valorTotalAtos;

        protected void Page_Load(object sender, EventArgs e)
        {
            _pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            if (!IsPostBack)
            {
                var datasource = new List<AtoCDL>();

                double u = Singleton<UfirBLL>.Instance.GetUfirExercicio();
                if (_pessoa.Tipo.Equals("PJC"))
                {
                    foreach (AtividadeEconomicaCNAECDL atividade in _pessoa.AtividadesCNAE.Where(item => item != null))
                    {
                        datasource.AddRange(atividade.Atos.Where(item => item.Ativo));
                        //foreach (AtoCDL ato in atividade.Atos.Where(item => item.Ativo))
                        //{
                        //    CheckBoxListAto.Items.Add(new ListItem(ato.Codigo + "-" + ato.Descricao + " (R$" + Math.Round(u * ato.Valor, 2) + ")", ato.Id.ToString()));
                        //}
                    }
                }
                else
                {
                    IList<AtoCDL> atos = Singleton<AtoBLL>.Instance.SelectAtoByPF();
                    if (atos != null)
                    {
                        datasource.AddRange(atos.Where(item => item.Ativo));
                        //foreach (var ato in atos.Where(item => item.Ativo))
                        //{
                        //    CheckBoxListAto.Items.Add(new ListItem(ato.Codigo + "-" + ato.Descricao + " (R$" + Math.Round(u * ato.Valor, 2) + ")", ato.Id.ToString()));
                        //}
                    }
                }

                datasource.AddRange(Singleton<AtoBLL>.Instance.GetAtoFixos());

                //foreach (var ato in Singleton<AtoBLL>.Instance.GetAtoFixos())
                //    CheckBoxListAto.Items.Add(new ListItem(ato.Codigo + "-" + ato.Descricao + " (R$" + Math.Round(u * ato.Valor, 2) + ")", ato.Id.ToString()));

                CarregaAtosAnteriores(datasource);

                datasource = datasource.Distinct().OrderBy(item => item.Codigo).ToList();

                foreach (var ato in datasource)
                {
                    CheckBoxListAto.Items.Add(new ListItem(ato.Codigo + "-" + ato.Descricao + " (R$" + Math.Round(u * ato.Valor, 2) + ")", ato.Id.ToString()));
                }
            }
            if (CheckBoxListAto.Items.Count == 0)
            {
                possuiAtivMapeada = false;
                Label1.Visible = false;
                lblAux.Visible = true;
                string atividades = "";
                foreach (AtividadeEconomicaCNAECDL ativ in _pessoa.AtividadesCNAE)
                {
                    if (atividades.Length == 0)
                        atividades = atividades + ativ.Descricao;
                    else
                        atividades = atividades + ", " + ativ.Descricao;
                }
                lblAux.Text = "Sua empresa não possui atividade CNAE ligada à Vigilância Sanitária. Sua(s) Atividade(s): " + atividades;
            }
            else
            {
                lblAux.Visible = false;
                possuiAtivMapeada = true;
                Label1.Visible = true;
            }
            Panelqtdade.Visible = RequerQtdade();

        }

        public bool AlteracoesPessoa(AlvaraSanitarioCDL ultimo_alvara)
        {
            bool retorno = false;
            _pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();

            /*  foreach (AtoCDL atos_anteriores in ultimo_alvara.Atos)
              {
                  foreach (AtividadeEconomicaCNAECDL atividade in _pessoa.AtividadesCNAE)
                  {
                      if (atos_anteriores.IdAtividadeEconomica.ToString() != atividade.Id.ToString())
                      {
                          retorno = true;
                      }
                      else if (atos_anteriores.IdAtividadeEconomica.ToString() == atividade.Id.ToString())
                      {
                          retorno = false;
                          break;
                      }
                  }
                  if (retorno == false)
                  {
                      break;
                  }
              }*/
            /* if (_pessoa.EnderecoFisico.ObjBairro.Id.ToString() != ultimo_alvara.IdBairro.ToString())
             {
                 retorno = true;
             }*/
            if (ultimo_alvara.DescricaoLogradouro != null)
            {
                if (_pessoa.EnderecoFisico != null)
                    if (_pessoa.EnderecoFisico.ObjLogradouro != null)
                    {
                        if (_pessoa.EnderecoFisico.ObjLogradouro.Descricao.ToString().Trim() != ultimo_alvara.DescricaoLogradouro.ToString().Trim())
                        {
                            retorno = true;
                        }
                    }
                    else
                        if ((_pessoa.EnderecoFisico.Endereco != null) && (ultimo_alvara.DescricaoLogradouro != null))
                            if (_pessoa.EnderecoFisico.Endereco.ToString().Trim() != ultimo_alvara.DescricaoLogradouro.ToString().Trim())
                                retorno = true;
            }
            else if (ultimo_alvara.IdLogradouro != null)
            {
                /*   if ((_pessoa.EnderecoFisico.ObjLogradouro.Id.ToString() != ultimo_alvara.IdLogradouro.ToString()) &&
                     (_pessoa.EnderecoFisico.Numero != ultimo_alvara.NumeroParede))*/
                if (_pessoa.EnderecoFisico != null)
                    if (_pessoa.EnderecoFisico.ObjLogradouro != null)
                        if (_pessoa.EnderecoFisico.ObjLogradouro.Id.ToString() != ultimo_alvara.IdLogradouro.ToString())
                        {
                            retorno = true;
                        }
            }
            if (ultimo_alvara.NumeroParede != null)
            {
                if (_pessoa.EnderecoFisico != null)
                    if ((_pessoa.EnderecoFisico.Numero != null) && (ultimo_alvara.NumeroParede != null))
                        if (_pessoa.EnderecoFisico.Numero.ToString() != ultimo_alvara.NumeroParede.ToString())
                        {
                            retorno = true;
                        }
            }

            return retorno;
        }

        public bool CarregaAtosAnteriores()
        {
            double u = Singleton<UfirBLL>.Instance.GetUfirExercicio();
            bool ok = false;
            IList<AtoCDL> atos = Singleton<AtoBLL>.Instance.SelectAtoByAlvaraAnterior(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
            if (atos != null)
            {
                ok = true;
                foreach (AtoCDL ato in atos.Where(item => item.Ativo))
                    CheckBoxListAto.Items.Add(new ListItem(ato.Codigo + "-" + ato.Descricao + " (R$" + Math.Round(u * ato.Valor, 2) + ")", ato.Id.ToString()));
            }
            return ok;
        }

        private void CarregaAtosAnteriores(List<AtoCDL> datasource)
        {
            IList<AtoCDL> atos = Singleton<AtoBLL>.Instance.SelectAtoByAlvaraAnterior(Singleton<PessoaLogada>.Instance.GetPessoaLogada().Id);
            if (atos != null && datasource != null)
            {
                datasource.AddRange(atos.Where(item => item.Ativo));
            }
        }

        public List<AtoCDL> GetAtosSelecionados()
        {
            _pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();
            lblAux.Visible = false;
            List<AtoCDL> list = new List<AtoCDL>();
            bool encontrou = false;
            if (_pessoa == null)
                return list;

            valorTotalAtos = 0;
            foreach (ListItem item in CheckBoxListAto.Items)
            {
                if (item.Selected)
                {
                    encontrou = false;
                    if (_pessoa.Tipo.Equals("PJC"))
                    {
                        foreach (var atividade in _pessoa.AtividadesCNAE)
                        {
                            if (atividade != null)
                            {
                                foreach (var ato in atividade.Atos)
                                {
                                    if (ato.Id.ToString().Equals(item.Value))
                                    {
                                        encontrou = true;
                                        list.Add(ato);
                                        valorTotalAtos += ato.Valor;
                                    }
                                }
                            }
                        }
                        if (!encontrou)
                        {
                            var atos = Singleton<AtoBLL>.Instance.SelectAtoByAlvaraAnterior(_pessoa.Id);
                            if (atos != null)
                            {
                                foreach (var ato in atos)
                                {
                                    if (ato.Id.ToString().Equals(item.Value))
                                    {
                                        encontrou = true;
                                        list.Add(ato);
                                        valorTotalAtos += ato.Valor;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        var atos = Singleton<AtoBLL>.Instance.SelectAtoByPF();
                        if (atos != null)
                        {
                            foreach (var ato in atos)
                            {
                                if (ato.Id.ToString().Equals(item.Value))
                                {
                                    encontrou = true;
                                    list.Add(ato);
                                    valorTotalAtos += ato.Valor;
                                }
                            }
                        }
                    }
                    if (!encontrou)
                    {
                        var atos = Singleton<AtoBLL>.Instance.GetAtoFixos();
                        if (atos != null)
                        {
                            foreach (var ato in atos)
                            {
                                if (ato.Id.ToString().Equals(item.Value))
                                {
                                    encontrou = true;
                                    list.Add(ato);
                                    valorTotalAtos += ato.Valor;
                                }
                            }
                        }
                    }
                }

            }

            return list;
        }

        /// <summary>
        /// Indica se possui os atos que são fiscalizados pela Vigilância Sanitária  da
        /// Secretaria de Desenvolvimento Regional de Blumenau - SDR
        /// Atos:   15154C
        ///         15154K
        ///         151115
        /// </summary>
        /// <returns></returns>
        public IList<AtoCDL> retornaAtosFiscalizadosPelaVisaSDR()
        {
            List<AtoCDL> atos = GetAtosSelecionados();

            atos.RemoveAll(
                delegate(AtoCDL ato)
                {
                    List<string> s = new List<string> { "15154C", "15154K", "15115", "15117" };
                    return !s.Contains(ato.Codigo);
                }
            );

            if (atos.Count > 0)
                return atos;
            else
                return null;
        }

        /// <summary>
        /// Remove os atos que são fiscalizados pela Vigilância Sanitária  da
        /// Secretaria de Desenvolvimento Regional de Blumenau - SDR
        /// Atos:   15154C
        ///         15154K
        ///         151115
        ///         15117
        /// </summary>
        /// <param name="atos"></param>
        /// <returns></returns>
        public List<AtoCDL> removeAtosFiscalizadosPelaVisaSDR(List<AtoCDL> atos)
        {
            atos.RemoveAll(
                    delegate(AtoCDL ato)
                    {
                        List<string> s = new List<string> { "15154C", "15154K", "15115", "15117" };
                        return s.Contains(ato.Codigo);
                    }
                );

            return atos;
        }

        public bool VerificaAtosSelecionados()
        {
            _pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();

            return true;

            //bool ok = true;
            //List<AtoCDL> list = new List<AtoCDL>();
            //int lista = 0;
            //if (_pessoa != null)
            //{
            //    valorTotalAtos = 0;
            //    foreach (ListItem item in CheckBoxListAto.Items)
            //    {
            //        if (item.Selected)
            //        {
            //            if (_pessoa.Tipo.Equals("PJC"))
            //            {
            //                foreach (AtividadeEconomicaCNAECDL atividade in _pessoa.AtividadesCNAE)
            //                {
            //                    if (atividade != null)
            //                    {
            //                        foreach (AtoCDL ato in atividade.Atos)
            //                        {
            //                            if ((ato.Id.ToString().Equals(item.Value)))
            //                            {
            //                                lista = 1;
            //                                if (list.Count > 0)
            //                                {
            //                                    string string_letras = string.Empty;
            //                                    foreach (char s in ato.Codigo)
            //                                    {
            //                                        if (Char.IsLetter(s))
            //                                        {
            //                                            string_letras += s;
            //                                            break;
            //                                        }
            //                                    }
            //                                    foreach (AtoCDL a in list)
            //                                    {
            //                                        string string_letras2 = string.Empty;
            //                                        foreach (char s in a.Codigo)
            //                                        {
            //                                            if (Char.IsLetter(s))
            //                                            {
            //                                                string_letras2 += s;
            //                                                break;
            //                                            }
            //                                        }
            //                                        if ((string_letras != "") && (string_letras2 != ""))
            //                                        {
            //                                            if (ato.Codigo.Substring(0, ato.Codigo.IndexOf(string_letras)) != a.Codigo.Substring(0, a.Codigo.IndexOf(string_letras2)))
            //                                            {
            //                                                ok = true;
            //                                            }
            //                                            else
            //                                            {
            //                                                ok = false;
            //                                                break;
            //                                            }
            //                                        }
            //                                        else if ((string_letras != "") && (string_letras2 == ""))
            //                                        {
            //                                            if (ato.Codigo.Substring(0, ato.Codigo.IndexOf(string_letras)) != a.Codigo)
            //                                            {
            //                                                ok = true;
            //                                            }
            //                                            else
            //                                            {
            //                                                ok = false;
            //                                                break;
            //                                            }
            //                                        }
            //                                        else if ((string_letras == "") && (string_letras2 != ""))
            //                                        {
            //                                            if (ato.Codigo != a.Codigo.Substring(0, a.Codigo.IndexOf(string_letras2)))
            //                                            {
            //                                                ok = true;
            //                                            }
            //                                            else
            //                                            {
            //                                                ok = false;
            //                                                break;
            //                                            }
            //                                        }
            //                                        else if ((string_letras == "") && (string_letras2 == ""))
            //                                        {
            //                                            if (ato.Codigo != a.Codigo)
            //                                            {
            //                                                ok = true;
            //                                            }
            //                                            else
            //                                            {
            //                                                ok = false;
            //                                                break;
            //                                            }
            //                                        }
            //                                    }
            //                                    if (ok)
            //                                    {
            //                                        list.Add(ato);
            //                                        valorTotalAtos += ato.Valor;
            //                                    }
            //                                    else
            //                                        break;
            //                                }
            //                                else
            //                                {
            //                                    list.Add(ato);
            //                                    valorTotalAtos += ato.Valor;
            //                                }
            //                            }
            //                        }
            //                    }
            //                }
            //                if (lista == 0)
            //                {
            //                    IList<AtoCDL> atos = Singleton<AtoBLL>.Instance.SelectAtoByAlvaraAnterior(_pessoa.Id);
            //                    if (atos != null)
            //                    {
            //                        foreach (AtoCDL ato in atos)
            //                        {
            //                            if (ato.Id.ToString().Equals(item.Value))
            //                            {
            //                                lista = 1;
            //                                if (list.Count > 0)
            //                                {
            //                                    string string_letras = string.Empty;
            //                                    foreach (char s in ato.Codigo)
            //                                    {
            //                                        if (Char.IsLetter(s))
            //                                        {
            //                                            string_letras += s;
            //                                            break;
            //                                        }
            //                                    }
            //                                    foreach (AtoCDL a in list)
            //                                    {
            //                                        string string_letras2 = string.Empty;
            //                                        foreach (char s in a.Codigo)
            //                                        {
            //                                            if (Char.IsLetter(s))
            //                                            {
            //                                                string_letras2 += s;
            //                                                break;
            //                                            }
            //                                        }
            //                                        if ((string_letras != "") && (string_letras2 != ""))
            //                                        {
            //                                            if (ato.Codigo.Substring(0, ato.Codigo.IndexOf(string_letras)) != a.Codigo.Substring(0, a.Codigo.IndexOf(string_letras2)))
            //                                            {
            //                                                ok = true;
            //                                            }
            //                                            else
            //                                            {
            //                                                ok = false;
            //                                                break;
            //                                            }
            //                                        }
            //                                        else if ((string_letras != "") && (string_letras2 == ""))
            //                                        {
            //                                            if (ato.Codigo.Substring(0, ato.Codigo.IndexOf(string_letras)) != a.Codigo)
            //                                            {
            //                                                ok = true;
            //                                            }
            //                                            else
            //                                            {
            //                                                ok = false;
            //                                                break;
            //                                            }
            //                                        }
            //                                        else if ((string_letras == "") && (string_letras2 != ""))
            //                                        {
            //                                            if (ato.Codigo != a.Codigo.Substring(0, a.Codigo.IndexOf(string_letras2)))
            //                                            {
            //                                                ok = true;
            //                                            }
            //                                            else
            //                                            {
            //                                                ok = false;
            //                                                break;
            //                                            }
            //                                        }
            //                                        else if ((string_letras == "") && (string_letras2 == ""))
            //                                        {
            //                                            if (ato.Codigo != a.Codigo)
            //                                            {
            //                                                ok = true;
            //                                            }
            //                                            else
            //                                            {
            //                                                ok = false;
            //                                                break;
            //                                            }
            //                                        }
            //                                    }
            //                                    if (ok)
            //                                    {
            //                                        list.Add(ato);
            //                                        valorTotalAtos += ato.Valor;
            //                                    }
            //                                    else
            //                                        break;
            //                                }
            //                                else
            //                                {
            //                                    list.Add(ato);
            //                                    valorTotalAtos += ato.Valor;
            //                                }
            //                            }
            //                        }
            //                    }
            //                }
            //            }
            //            else
            //            {
            //                IList<AtoCDL> atos = Singleton<AtoBLL>.Instance.SelectAtoByPF();
            //                if (atos != null)
            //                {
            //                    foreach (AtoCDL ato in atos)
            //                    {
            //                        if (ato.Id.ToString().Equals(item.Value))
            //                        {
            //                            lista = 1;
            //                            if (list.Count > 0)
            //                            {
            //                                string string_letras = string.Empty;
            //                                foreach (char s in ato.Codigo)
            //                                {
            //                                    if (Char.IsLetter(s))
            //                                    {
            //                                        string_letras += s;
            //                                        break;
            //                                    }
            //                                }
            //                                foreach (AtoCDL a in list)
            //                                {
            //                                    string string_letras2 = string.Empty;
            //                                    foreach (char s in a.Codigo)
            //                                    {
            //                                        if (Char.IsLetter(s))
            //                                        {
            //                                            string_letras2 += s;
            //                                            break;
            //                                        }
            //                                    }
            //                                    if ((string_letras != "") && (string_letras2 != ""))
            //                                    {
            //                                        if (ato.Codigo.Substring(0, ato.Codigo.IndexOf(string_letras)) != a.Codigo.Substring(0, a.Codigo.IndexOf(string_letras2)))
            //                                        {
            //                                            ok = true;
            //                                        }
            //                                        else
            //                                        {
            //                                            ok = false;
            //                                            break;
            //                                        }
            //                                    }
            //                                    else if ((string_letras != "") && (string_letras2 == ""))
            //                                    {
            //                                        if (ato.Codigo.Substring(0, ato.Codigo.IndexOf(string_letras)) != a.Codigo)
            //                                        {
            //                                            ok = true;
            //                                        }
            //                                        else
            //                                        {
            //                                            ok = false;
            //                                            break;
            //                                        }
            //                                    }
            //                                    else if ((string_letras == "") && (string_letras2 != ""))
            //                                    {
            //                                        if (ato.Codigo != a.Codigo.Substring(0, a.Codigo.IndexOf(string_letras2)))
            //                                        {
            //                                            ok = true;
            //                                        }
            //                                        else
            //                                        {
            //                                            ok = false;
            //                                            break;
            //                                        }
            //                                    }
            //                                    else if ((string_letras == "") && (string_letras2 == ""))
            //                                    {
            //                                        if (ato.Codigo != a.Codigo)
            //                                        {
            //                                            ok = true;
            //                                        }
            //                                        else
            //                                        {
            //                                            ok = false;
            //                                            break;
            //                                        }
            //                                    }
            //                                }
            //                                if (ok)
            //                                {
            //                                    list.Add(ato);
            //                                    valorTotalAtos += ato.Valor;
            //                                }
            //                                else
            //                                    break;
            //                            }
            //                            else
            //                            {
            //                                list.Add(ato);
            //                                valorTotalAtos += ato.Valor;
            //                            }
            //                        }
            //                    }
            //                }
            //            }
            //            if (lista == 0)
            //            {
            //                IList<AtoCDL> atos = Singleton<AtoBLL>.Instance.GetAtoFixos();
            //                if (atos != null)
            //                {
            //                    foreach (AtoCDL ato in atos)
            //                    {
            //                        if (ato.Id.ToString().Equals(item.Value))
            //                        {
            //                            lista = 1;
            //                            if (list.Count > 0)
            //                            {
            //                                string string_letras = string.Empty;
            //                                foreach (char s in ato.Codigo)
            //                                {
            //                                    if (Char.IsLetter(s))
            //                                    {
            //                                        string_letras += s;
            //                                        break;
            //                                    }
            //                                }
            //                                foreach (AtoCDL a in list)
            //                                {
            //                                    string string_letras2 = string.Empty;
            //                                    foreach (char s in a.Codigo)
            //                                    {
            //                                        if (Char.IsLetter(s))
            //                                        {
            //                                            string_letras2 += s;
            //                                            break;
            //                                        }
            //                                    }
            //                                    if ((string_letras != "") && (string_letras2 != ""))
            //                                    {
            //                                        if (ato.Codigo.Substring(0, ato.Codigo.IndexOf(string_letras)) != a.Codigo.Substring(0, a.Codigo.IndexOf(string_letras2)))
            //                                        {
            //                                            ok = true;
            //                                        }
            //                                        else
            //                                        {
            //                                            ok = false;
            //                                            break;
            //                                        }
            //                                    }
            //                                    else if ((string_letras != "") && (string_letras2 == ""))
            //                                    {
            //                                        if (ato.Codigo.Substring(0, ato.Codigo.IndexOf(string_letras)) != a.Codigo)
            //                                        {
            //                                            ok = true;
            //                                        }
            //                                        else
            //                                        {
            //                                            ok = false;
            //                                            break;
            //                                        }
            //                                    }
            //                                    else if ((string_letras == "") && (string_letras2 != ""))
            //                                    {
            //                                        if (ato.Codigo != a.Codigo.Substring(0, a.Codigo.IndexOf(string_letras2)))
            //                                        {
            //                                            ok = true;
            //                                        }
            //                                        else
            //                                        {
            //                                            ok = false;
            //                                            break;
            //                                        }
            //                                    }
            //                                    else if ((string_letras == "") && (string_letras2 == ""))
            //                                    {
            //                                        if (ato.Codigo != a.Codigo)
            //                                        {
            //                                            ok = true;
            //                                        }
            //                                        else
            //                                        {
            //                                            ok = false;
            //                                            break;
            //                                        }
            //                                    }
            //                                }
            //                                if (ok)
            //                                {
            //                                    list.Add(ato);
            //                                    valorTotalAtos += ato.Valor;
            //                                }
            //                                else
            //                                    break;
            //                            }
            //                            else
            //                            {
            //                                list.Add(ato);
            //                                valorTotalAtos += ato.Valor;
            //                            }
            //                        }
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}
            //return ok;
        }

        public List<AtoCDL> GetAtosSelecionadosTransporte()
        {
            List<AtoCDL> list = new List<AtoCDL>();
            valorTotalAtos = 0;
            foreach (ListItem item in CheckBoxListAto.Items)
            {
                if (item.Selected)
                {
                    IList<AtoCDL> atos = Singleton<AtoBLL>.Instance.SelectAtoTransporte();
                    if (atos != null)
                    {
                        foreach (AtoCDL ato in atos)
                        {
                            if (ato.Id.ToString().Equals(item.Value))
                            {
                                list.Add(ato);
                                valorTotalAtos += ato.Valor;
                            }
                        }
                    }
                }
            }
            return list;
        }

        public List<AtoCDL> GetAtosTransporte()
        {
            List<AtoCDL> list = new List<AtoCDL>();
            IList<AtoCDL> atos = Singleton<AtoBLL>.Instance.SelectAtoTransporte();
            double u = Singleton<UfirBLL>.Instance.GetUfirExercicio();
            CheckBoxListAto.Items.Clear();
            if (atos != null)
            {
                foreach (AtoCDL ato in atos)
                {
                    CheckBoxListAto.Items.Add(new ListItem(ato.Codigo + "-" + ato.Descricao + " (R$" + Math.Round(u * ato.Valor, 2) + ")", ato.Id.ToString()));
                }
            }
            return list;
        }

        public bool ExisteAtosSelecionados()
        {
            foreach (ListItem item in CheckBoxListAto.Items)
            {
                if (item.Selected)
                    return true;
            }
            return false;
        }

        public bool RequerQtdadeAndQtdadePreenchida()
        {
            if (RequerQtdade())
            {
                if (string.IsNullOrEmpty(txtQtdade.Text))
                    return false;
                if (int.Parse(txtQtdade.Text) > 0)
                    return true;
                else return false;
            }
            return true;
        }

        public int GetQtdadeAtos()
        {
            if (int.Parse(txtQtdade.Text) > 0)
                return int.Parse(txtQtdade.Text);
            else return 1;
        }

        public bool RequerQtdade()
        {
            bool requer = false;
            List<AtoCDL> atos = GetAtosSelecionados();
            atos = removeAtosFiscalizadosPelaVisaSDR(atos);
            foreach (ListItem item in CheckBoxListAto.Items)
            {
                foreach (AtoCDL ato in atos)
                {
                    if (ato.RequerQtdade)
                        requer = true;
                }

            }
            return requer;
        }

        public void SelecionaAtos(IList<AtoCDL> atos)
        {
            foreach (ListItem item in CheckBoxListAto.Items)
            {
                foreach (AtoCDL ato in atos)
                {
                    if (ato.Id.ToString().Equals(item.Value))
                        item.Selected = true;
                }
            }
        }

        public List<AtoCDL> GetAtosAdicionados()
        {
            _pessoa = Singleton<PessoaLogada>.Instance.GetPessoaLogada();

            List<AtoCDL> list = new List<AtoCDL>();
            int lista = 0;
            if (_pessoa != null)
            {
                foreach (ListItem item in CheckBoxListAto.Items)
                {
                    if (_pessoa.Tipo.Equals("PJC"))
                    {

                        foreach (AtividadeEconomicaCNAECDL atividade in _pessoa.AtividadesCNAE)
                        {
                            if (atividade != null)
                            {
                                foreach (AtoCDL ato in atividade.Atos)
                                {
                                    if ((ato.Id.ToString().Equals(item.Value)))
                                    {
                                        lista = 1;
                                        list.Add(ato);
                                    }
                                }
                            }
                        }
                        if (lista == 0)
                        {
                            IList<AtoCDL> atos = Singleton<AtoBLL>.Instance.SelectAtoByAlvaraAnterior(_pessoa.Id);
                            if (atos != null)
                            {
                                foreach (AtoCDL ato in atos)
                                {
                                    if (ato.Id.ToString().Equals(item.Value))
                                    {
                                        list.Add(ato);
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        IList<AtoCDL> atos = Singleton<AtoBLL>.Instance.SelectAtoByPF();
                        if (atos != null)
                        {
                            foreach (AtoCDL ato in atos)
                            {
                                if (ato.Id.ToString().Equals(item.Value))
                                {
                                    list.Add(ato);
                                }
                            }
                        }
                    }
                    if (lista == 0)
                    {
                        IList<AtoCDL> atos = Singleton<AtoBLL>.Instance.GetAtoFixos();
                        if (atos != null)
                        {
                            foreach (AtoCDL ato in atos)
                            {
                                if (ato.Id.ToString().Equals(item.Value))
                                {
                                    list.Add(ato);
                                }
                            }
                        }
                    }
                }
            }
            return list;
        }

        public void SelecionaAtosInclusaoAtos(IList<AtoCDL> atos)
        {
            foreach (ListItem item in CheckBoxListAto.Items)
            {
                foreach (AtoCDL ato in atos)
                {
                    if (ato.Id.ToString().Equals(item.Value))
                    {
                        item.Text = string.Concat(item.Text, " - ATIVIDADE ATUAL");
                        item.Selected = false;
                        item.Enabled = false;
                    }
                }
            }
        }

        public void LimpaSelecao()
        {
            foreach (ListItem item in CheckBoxListAto.Items)
                item.Selected = false;
        }

        protected void CheckBoxListAto_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}