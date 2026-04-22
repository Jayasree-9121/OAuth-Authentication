
using AssetManagement.Concerns.Common;

namespace AssetManagement.Concerns.Edge
{
    public class EdgeMachine : Audit
    {
        public int EdgeMachineID { get; set; }

        public string ServerName { get; set; } = string.Empty;

        public string VirtualIP { get; set; } = string.Empty;

        public string ServerIP { get; set; } = string.Empty;

        public int RouterID { get; set; }

        public string NetworkInterface { get; set; } = string.Empty;

        public string HAPassword { get; set; } = string.Empty;

        public string MQTTUsername {  get; set; } = string.Empty;

        public string MQTTPassword { get; set; } = string.Empty;
    }
}
