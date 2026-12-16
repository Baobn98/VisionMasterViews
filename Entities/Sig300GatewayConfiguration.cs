using System;
namespace VisionViewers.Entities
{
    public class Sig300GatewayConfiguration
    {
        public int Id { get; set; }
        public bool Enabled { get; set; }
        public string RestBaseUrl { get; set; }
        public string RestPath { get; set; }
        public string RestMethod { get; set; }
        public int RestTimeoutMs { get; set; }
        public string RestUsername { get; set; }
        public string RestPassword { get; set; }
        public string MqttHost { get; set; }
        public int MqttPort { get; set; }
        public string MqttClientId { get; set; }
        public string MqttTopic { get; set; }
        public int MqttQos { get; set; }
        public int MqttKeepAliveSeconds { get; set; }
        public string MqttUsername { get; set; }
        public string MqttPassword { get; set; }
        public DateTime UpdateDateTime { get; set; }
    }
}
