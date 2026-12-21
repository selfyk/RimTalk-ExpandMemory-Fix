using System.Runtime.Serialization;

namespace RimTalk.Memory.AI.Client.Dto;

[DataContract]
public sealed class Player2LoginResponse
{
	[DataMember(Name = "p2Key")]
	public string P2Key { get; set; }
}
