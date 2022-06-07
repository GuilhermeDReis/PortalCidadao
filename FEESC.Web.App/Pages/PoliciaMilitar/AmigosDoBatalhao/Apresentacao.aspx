<%@ Page Title="" Language="C#" MasterPageFile="~/Page.Master" AutoEventWireup="true" CodeBehind="Apresentacao.aspx.cs" Inherits="FEESC.Web.App.Pages.PoliciaMilitar.AmigosDoBatalhao.Apresentacao" %>

<%@ Register Assembly="DevExpress.Web.v15.2, Version=15.2.9.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web" TagPrefix="dx" %>


<%@ MasterType VirtualPath="~/Page.Master" %>
<asp:Content ContentPlaceHolderID="ContentPlaceHolderHeader" runat="server" ID="head">
     <style type="text/css">
        #container {
            padding: 15px;
            margin-left: 210px;
        }

        p {
            font-size: 10pt;
            margin-bottom: 15px;
            clear: none;
            text-align: justify;
            text-indent: 35px;
        }

            p::after {
                clear: none;
            }

        .destaque {
            font-weight: bold;
        }

        #banner {
            margin: 0 0 15px 15px;
            padding: 0;
            float: right;
        }

        #link-como-contribuir {
            font-family: Arial;
            font-size: 20px;
            text-decoration: underline;
        }

        .pContribuicao {
            text-indent: 0;
            font-weight: bold;
            margin-bottom:0;
        }

         h1 {
             font-size: 20px;
         }
    </style>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
   
    <div id="container">
        <h1>Amigos do 10º Batalhão de Polícia Militar de Blumenau</h1>
        <img id="banner" src="../../../Images/AmigosDoBatalhao/banner-vertical.jpg" alt="" />
        <p>Atualmente, a Segurança Pública está em evidência nacional pelas mais diversas questões, merecendo atenção de todas as esferas da sociedade civil organizada e dos entes públicos. A qualidade de vida, turismo, consumo, relações interpessoais e crescimento das cidades estão diretamente ligados ao fator segurança. Neste norte, a consideração do Artigo 144 da Constituição da República Federativa do Brasil estipula que a Segurança Pública é dever do Estado, direito e responsabilidade de todos, é que se apresenta o presente projeto de Lei, buscando o fortalecimento da comunidade pela união de todos a uma causa maior.<br /><br />
            Um fenômeno que ocorre em nosso país é a migração da criminalidade dos grandes centros para os municípios menores, conhecido como “interiorização do crime”. É justamente nesse prisma que o esforço de toda a sociedade e dos governantes deve estar voltado para potencializar a polícia ostensiva, dando melhores condições de trabalho, resultando em ganho para toda a sociedade.<br /><br />
            Blumenau é o terceiro maior município do Estado de Santa Catarina, apresenta baixos índices criminais em nosso Estado. Os índices são acompanhados mensalmente pela Polícia Militar e grande esforço é despendido para mantê-los em padrões aceitáveis para nossa realidade, objetivando o conforto e bem estar de nossa comunidade. Historicamente, este padrão de qualidade de serviço e constante presença dos membros da corporação foram mantidos pela parceria entre a sociedade Blumenauense e a Polícia Militar. Esta parceria possibilitou equipar e dar melhores condições de trabalho aos Policiais Militares lotados em Blumenau com investimentos nos mais diversos equipamentos de uso individual e coletivo, tecnologia e viaturas de ponta, destacando o 10º Batalhão de Polícia Militar, como o mais bem equipado para a atividade de prevenção e combate ao crime durante muitos anos em todo o Estado Catarinense.<br /><br />
            No último ano, diante da extinção do Fundo Municipal de Segurança Publica de Blumenau, verificou-se a estagnação de investimentos na segurança pública da cidade, quadro que ao longo dos anos poderá culminar em situação crítica de difícil reversão, comprometendo a qualidade de vida de todos.<br /><br />
        Dessa forma, a classe empresarial, industrial e comercial do município, através de suas Associações, em comum acordo, decidiu por contribuir financeiramente, de forma facultativa,  conforme o disposto nesta lei, garantindo por contribuição anual os investimentos necessários à manutenção e aprimoramento da Segurança Pública de qualidade em Blumenau.<br /><br />

        <a style="display:none;" id="link-como-contribuir" href="#">Clique aqui para consultar como contribuir</a>
        <dx:ASPxPanel ID="pnlContribuicao" runat="server" Width="100%">
            <PanelCollection>
                <dx:PanelContent>
                    <p class="pContribuicao">
                        O valor da contribuição é facultativo e calculado de acordo com o Convênio de Cooperação Técnica e Financeira nº 006/2015.
                    </p>
                    <dx:ASPxButton ID="linkContribuir" runat="server" Text="Contribuir com R$99,99" RenderMode="Link" Font-Size="Medium" OnLoad="linkContribuir_Load" OnClick="linkContribuir_Click"></dx:ASPxButton>
                </dx:PanelContent>
            </PanelCollection>
        </dx:ASPxPanel>
    </div>
</asp:Content>
