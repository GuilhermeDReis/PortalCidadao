using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.NotaBlu
{
    [Serializable]
    public class ViGrupoEmissaoGuiaCDL : GenericCDL
    {
        private int _cod_grupo;
        private string _grupo;
        private int _ano;
        private int _mes;
        private int _total_contribuinte;
        private int _total_guia;
        private string _status;
        private int _codstatus;
        private decimal _total_issqn_gerado;
        private decimal total_receita_bruta_servico;
        private decimal total_issqn_recolhido;
        private decimal total_issqn_pendente;

        public decimal Total_Issqn_Pendente
        {
            get { return total_issqn_pendente; }
            set { total_issqn_pendente = value; }
        }

        public decimal Total_Issqn_Recolhido
        {
            get { return total_issqn_recolhido; }
            set { total_issqn_recolhido = value; }
        }

        public decimal Total_Issqn_Gerado
        {
            get { return _total_issqn_gerado; }
            set { _total_issqn_gerado = value; }
        }

        public decimal Total_Receita_Bruta
        {
            get { return total_receita_bruta_servico; }
            set { total_receita_bruta_servico = value; }
        }

        public int CodStatus
        {
            get { return _codstatus; }
            set { _codstatus = value; }
        }

        public string Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public int CodGrupo
        {
            get { return _cod_grupo; }
            set { _cod_grupo = value; }
        }

        public string Grupo
        {
            get { return _grupo; }
            set { _grupo = value; }
        }

        public int Ano
        {
            get { return _ano; }
            set { _ano = value; }
        }

        public int Mes
        {
            get { return _mes; }
            set { _mes = value; }
        }

        public int Total_Contribuinte
        {
            get { return _total_contribuinte; }
            set { _total_contribuinte = value; }
        }

        public int Total_Guia
        {
            get { return _total_guia; }
            set { _total_guia = value; }
        }
    }
}
