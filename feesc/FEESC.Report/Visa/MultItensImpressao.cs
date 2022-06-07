using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Report.Visa
{
    [Serializable]
    public class MultItensImpressao
    {
        List<int> _listAlvara = null;

        public List<int> ListaAlvara
        {
            get { return _listAlvara; }
            set { _listAlvara = value; }
        }

        List<int> _listBaixaRt = null;

        public List<int> ListaBaixaRt
        {
            get { return _listBaixaRt; }
            set { _listBaixaRt = value; }
        }

        List<int> _listAlvaraIncRt = null;

        public List<int> ListaAlvaraIncRt
        {
            get { return _listAlvaraIncRt; }
            set { _listAlvaraIncRt = value; }
        }

        List<int> _listLicen = null;

        public List<int> ListaLicen
        {
            get { return _listLicen; }
            set { _listLicen = value; }
        }

        List<int> _listAlvaraBaixa = null;

        public List<int> ListaAlvaraBaixa
        {
            get { return _listAlvaraBaixa; }
            set { _listAlvaraBaixa = value; }
        }

        List<int> _listAlvaraBaixaRtAntiga = null;

        public List<int> ListaAlvaraBaixaRtAntiga
        {
            get { return _listAlvaraBaixaRtAntiga; }
            set { _listAlvaraBaixaRtAntiga = value; }
        }
    }
}
