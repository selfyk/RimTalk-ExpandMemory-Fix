using System.Runtime.Serialization;

namespace RimTalk.Memory.AI.Client.Dto;

[DataContract]
public sealed class Player2Message
{
	[DataMember(Name = "role")]
	public string Role { get; set; }

	[DataMember(Name = "content")]
	public string Content { get; set; }
}
