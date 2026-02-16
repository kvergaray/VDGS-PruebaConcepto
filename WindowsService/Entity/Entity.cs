using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsService
{
    public class KeepAliveData
    {
        public string Version { get; set; }
        public string MsgId { get; set; }
        public string TiempoDeEspera { get; set; }
    }

    public class PuertaDeEmbarque
    {
        public string Id { get; set; }
        public KeepAliveData KeepAlive { get; set; }
    }


}
