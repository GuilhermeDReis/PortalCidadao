using FEESC.Componentes.Log.Token;
using FEESC.Model.BLL.Faema;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.FAEMA.RecursosNaturais
{
    public partial class AreaUtilizada : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (!Master.ExisteEtapa(this))
                {
                    Master.InserirEtapa(Master.NovaEtapa("Área utilizada", this));
                }
                Master.RetirarEtapasPosteriores(this);
                Master.AtualizarEtapas();

                if (Master.AberturaProcesso.TipoProcesso.Id.Equals((int)GnProcessoBLL.SwFiscTipoProcesso.RestituicaoPagamentoIndevido) ||
                    Master.AberturaProcesso.TipoProcesso.Id.Equals((int)GnProcessoBLL.SwFiscTipoProcesso.ReposicaoFlorestal) ||
                    Master.AberturaProcesso.TipoProcesso.Id.Equals((int)GnProcessoBLL.SwFiscTipoProcesso.AtualizacaoRecursosHidricos) ||
                    Master.AberturaProcesso.TipoProcesso.Id.Equals((int)GnProcessoBLL.SwFiscTipoProcesso.RecuperacaoAreaDegradada) ||
                    Master.AberturaProcesso.TipoProcesso.Id.Equals((int)GnProcessoBLL.SwFiscTipoProcesso.ProrrogacaoPrazo) ||
                    Master.AberturaProcesso.TipoProcesso.Id.Equals((int)GnProcessoBLL.SwFiscTipoProcesso.AvervacaoAreaVerde) ||
                    Master.AberturaProcesso.TipoProcesso.Id.Equals((int)GnProcessoBLL.SwFiscTipoProcesso.CompensacaoFlorestal) ||
                    Master.AberturaProcesso.TipoProcesso.Id.Equals((int)GnProcessoBLL.SwFiscTipoProcesso.RegularizacaoDeAppAreaConsolidada) ||
                    Master.AberturaProcesso.TipoProcesso.Id.Equals((int)GnProcessoBLL.SwFiscTipoProcesso.CertidoesDiversas))
                {
                    Master.RetirarEtapa(this);
                    Response.Redirect("SelecaoFinalidades.aspx");
                }


                
                    if (Master.AberturaProcesso.AreaUtilizada > 0)
                    {
                        txtAreaUtilizada.Text = Master.AberturaProcesso.AreaUtilizada.ToString();
                    }


                   
                
                
            }
            else
            {
                Master.AtualizarEtapas();
            }

            CarregarComponentes();
        }

        void CarregarComponentes()
        {
            divHectares.Style.Clear();
            divHectares.Style.Add("display", "none");
            divAreaLote.Style.Clear();
            divAreaLote.Style.Add("display", "none");
            divQntdeArvores.Style.Clear();
            divQntdeArvores.Style.Add("display", "none");
            divReutilizacaoMadeira.Style.Clear();
            divReutilizacaoMadeira.Style.Add("display", "none");
            divNroIBAMA.Style.Clear();
            divNroIBAMA.Style.Add("display", "none");
            divAreaUtilizada.Style.Add("display", "none");

            if (Master.AberturaProcesso.Classificacao.TipoCalculo != 1 || Master.AberturaProcesso.Classificacao.Unidade.Equals("M2") || Master.AberturaProcesso.Classificacao.Unidade.Equals("UN"))
            {
                divAreaUtilizada.Style.Clear();
                divAreaUtilizada.Style.Add("display", "block");
            }
            divPequenoProduto.Style.Clear();
            divPequenoProduto.Style.Add("display", "none");
            if (Master.AberturaProcesso.TipoArea.Equals(TipoArea.Urbana)) 
            {
                if (Master.AberturaProcesso.Classificacao.TipoCalculo != 1 || Master.AberturaProcesso.Classificacao.Unidade.Equals("M2") || Master.AberturaProcesso.Classificacao.Unidade.Equals("UN"))
                {
                    divAreaLote.Style.Add("display", "block");
                    if (!IsPostBack)
                    {
                        txtAreaLote.Text = Master.AberturaProcesso.AreaTotalLote.ToString();
                    }
                }
            }
            if (Master.AberturaProcesso.TipoArea.Equals(TipoArea.Rural))
            {
                if (Master.AberturaProcesso.Classificacao.TipoCalculo == 1 &&
                    Master.AberturaProcesso.Classificacao.Unidade.Equals("HEC"))
                {

                    divHectares.Style.Add("display", "block");
                    if (!IsPostBack)
                    {
                        txtHectare.Text = Master.AberturaProcesso.AreaHectare.ToString();
                    }
                }
                if (Master.AberturaProcesso.TipoArea.Equals(TipoArea.Rural))
                {
                    if (Master.AberturaProcesso.Classificacao.TipoCalculo != 1 || Master.AberturaProcesso.Classificacao.Unidade.Equals("M2") || Master.AberturaProcesso.Classificacao.Unidade.Equals("UN"))
                    {
                        divAreaLote.Style.Add("display", "block");
                        if (!IsPostBack)
                        {
                            txtAreaLote.Text = Master.AberturaProcesso.AreaTotalLote.ToString();
                        }
                    }
                }
            }

            if (Master.AberturaProcesso.TipoProcesso.Id.Equals((int)GnProcessoBLL.SwFiscTipoProcesso.CorteVegetacao) != (Master.AberturaProcesso.Classificacao.TipoCalculo == 1 && Master.AberturaProcesso.Classificacao.Unidade.Equals("HEC")))
            {
                divReutilizacaoMadeira.Style.Add("display", "block");
                //divNroIBAMA.Style.Add("display", "block");

                if (Master.AberturaProcesso.Classificacao.TipoCalculo.Equals(1) &&
                    Master.AberturaProcesso.Classificacao.Unidade.Equals("UN"))
                {
                    divQntdeArvores.Style.Add("display", "block");
                    if (!IsPostBack)
                    {
                        seQntdeArvores.Text = Master.AberturaProcesso.QuantidadeArvores.ToString();
                    }
                }

                if (!IsPostBack)
                {
                    if (Master.AberturaProcesso.HaveraReutilizacaoMadeira.HasValue)
                    {
                        rbSim.Checked = Master.AberturaProcesso.HaveraReutilizacaoMadeira.Value;
                        rbNao.Checked = !rbSim.Checked;
                    }
                    if (Master.AberturaProcesso.NumeroCadastroIBAMA > 0)
                    {
                        txtNroIBAMA.Text = Master.AberturaProcesso.NumeroCadastroIBAMA.HasValue ? Master.AberturaProcesso.NumeroCadastroIBAMA.Value.ToString() : string.Empty;
                    }
                }



                else if (Master.AberturaProcesso.TipoProcesso.Id.Equals((int)GnProcessoBLL.SwFiscTipoProcesso.AverbacaoReservaLegal))
                {
                    divPequenoProduto.Style.Add("display", "block");
                    if (!IsPostBack)
                    {
                        chkPequenoProdutor.Checked = false;
                        if (Master.AberturaProcesso.IsPequenoProdutor.HasValue)
                        {
                            chkPequenoProdutor.Checked = Master.AberturaProcesso.IsPequenoProdutor.Value;
                        }
                    }
                }
            }
        }
            
        
            
        

        protected void btnVoltar_Click(object sender, EventArgs e)
        {
            Response.Redirect(Master.PathEtapaAnterior(this));
        }

        protected void btnProximo_Click(object sender, EventArgs e)
        {
            try
            {

           
                                             
                double hectare = double.Parse(txtHectare.Text) * 10000;
                double areaLote = double.Parse(txtAreaLote.Text); 
                double areaUtilizada = double.Parse(txtAreaUtilizada.Text);
                  
                  string erros = string.Empty;
                  if (hectare > 0)
                  {
                      areaUtilizada = hectare;
                      areaLote = hectare;
                  }
                  if (areaUtilizada <= 0)
                  {
                      erros += "A área utilizada deve ser maior que 0 (zero)!<br /><br />";
                  }

                  if (Master.AberturaProcesso.TipoArea.Equals(TipoArea.Rural))
                  {




                      if (hectare <= 0)
                      {


                          if (areaLote <= 0)
                          {
                              erros += "A área do lote deve ser maior que 0 (zero)!<br /><br />";
                          }
                          else if (areaUtilizada > areaLote)
                          {
                              erros += "A área utilizada deve ser menor ou igual a área do lote!<br /><br />";
                          }




                          else
                          {
                              Master.AberturaProcesso.AreaTotalLote = areaLote;
                              Master.AberturaProcesso.AreaUtilizada = areaUtilizada;
                          }

                      }
                  }

                  else
                  {


                      if (areaUtilizada > double.Parse(Master.AberturaProcesso.Imovel.AreaTerreno))
                      {
                          erros += @"A área utilizada deve ser menor ou igual a área do lote!<br />
                             Área do lote: " + Master.AberturaProcesso.Imovel.AreaTerreno + "m²<br /><br />";
                      }
                      else
                      {
                          Master.AberturaProcesso.AreaTotalLote = areaLote;
                          Master.AberturaProcesso.AreaUtilizada = areaUtilizada;
                      }
                  }


                  if (Master.AberturaProcesso.TipoProcesso.Id.Equals((int)GnProcessoBLL.SwFiscTipoProcesso.CorteVegetacao))
                  {
                      if(hectare <= 0){
                      if (!rbSim.Checked && !rbNao.Checked)
                      {
                          erros += "Responda a questão da reutilização da madeira.<br /><br />";
                      }
                      }
                  }
                  else
                  {
                      Master.AberturaProcesso.HaveraReutilizacaoMadeira = rbSim.Checked;
                  }


                    if (string.IsNullOrEmpty(txtNroIBAMA.Text.Trim()))
                    {
                        if (Master.AberturaProcesso.HaveraReutilizacaoMadeira.HasValue && Master.AberturaProcesso.HaveraReutilizacaoMadeira.Value)
                        {
                            erros += "Informe o Cadastro Técnico Federal - IBAMA.<br /><br />";
                        }
                    }
                    else
                    {
                        Master.AberturaProcesso.NumeroCadastroIBAMA = int.Parse(txtNroIBAMA.Text.Trim());
                    }
                      

                    if (Master.AberturaProcesso.Classificacao.TipoCalculo == 1 &&
                       Master.AberturaProcesso.Classificacao.Unidade.Equals("HEC"))
                    {
                        if (hectare > 0) 
                        {
                            Master.AberturaProcesso.AreaUtilizada = hectare;
                            Master.AberturaProcesso.AreaTotalLote = hectare;
                        }
                    }

                    if (Master.AberturaProcesso.Classificacao.TipoCalculo == 1 &&
                       Master.AberturaProcesso.Classificacao.Unidade.Equals("UN"))
                    {

                        if (seQntdeArvores.Number == 0)
                        {
                            erros += "A quantidade de árvores deve ser maior que 0 (zero)!<br /><br />";
                        }
                        else if (seQntdeArvores.Number > Master.AberturaProcesso.Classificacao.MaximoPermitido)
                        {
                            erros += "A quantidade de árvores é maior que o máximo permitido pela classificação!(máx: " +
                                Master.AberturaProcesso.Classificacao.MaximoPermitido + ").<br /><br />";
                        }
                        else
                        {
                            Master.AberturaProcesso.QuantidadeArvores = (int)seQntdeArvores.Number;
                        }
                    }
                  
                                                                  
                else if (Master.AberturaProcesso.TipoProcesso.Id.Equals((int)GnProcessoBLL.SwFiscTipoProcesso.AverbacaoReservaLegal))
                {
                    Master.AberturaProcesso.IsPequenoProdutor = chkPequenoProdutor.Checked;
                }

                if (!string.IsNullOrEmpty(erros))
                {
                    Master.MostrarAviso("Algum(ns) campos não foi(ram) preenchido(s) corretamente:<br /><br />" + erros);
                    return;
                } 
                //if (hectare > 0)
                //{
                //    hectare = Master.AberturaProcesso.AreaTotalLote = hectare;
                //}
                 
                Response.Redirect("SelecaoFinalidades.aspx");
            }
            catch (ThreadAbortException)
            {
                //Este catch foi criado pq o Response.Redirect lança a excessão ao parar de executar 
            }
            catch (Exception ex)
            {
                LogToken lt = Global.Log(ex);
                Master.MostrarAviso("Ocorreu um erro ao prosseguir com a abertura do processo.<br />Código do erro: " + lt.Token);
            }
          
            }
        }
    }
