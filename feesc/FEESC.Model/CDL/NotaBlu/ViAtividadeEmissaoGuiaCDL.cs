using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.NotaBlu
{
    [Serializable]
    public class ViAtividadeEmissaoGuiaCDL : GenericCDL
    {
        private int _id_atividade_nfe;
        private string _atividade;
        private int _ano;
        private int _mes;
        private int _id_status_guia_nfe;
        private string _status;
        private int _cod_grup_serv;
        private string _grupo;
        private int _total_guia;
        private decimal _total_issqn_gerado;
        private decimal total_receita_bruta_servico;
        private decimal total_issqn_recolhido;
        private decimal total_issqn_pendente;
        private int _total_contribuinte;

        public int Total_Contribuinte
        {
            get { return _total_contribuinte; }
            set { _total_contribuinte = value; }
        }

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

        public int IdAtividadeNFE
        {
            get { return _id_atividade_nfe; }
            set { _id_atividade_nfe = value; }
        }

        public string Atividade
        {
            get { return _atividade; }
            set { _atividade = value; }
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

        public int IdStatusGuiaNFE
        {
            get { return _id_status_guia_nfe; }
            set { _id_status_guia_nfe = value; }
        }

        public string Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public int CodGrupServ
        {
            get { return _cod_grup_serv; }
            set { _cod_grup_serv = value; }
        }

        public string Grupo
        {
            get { return _grupo; }
            set { _grupo = value; }
        }

        public int Total_Guia
        {
            get { return _total_guia; }
            set { _total_guia = value; }
        }
    }
}
