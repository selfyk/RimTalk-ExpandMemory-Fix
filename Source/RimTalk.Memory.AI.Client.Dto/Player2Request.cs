using System.Collections.Generic;
using System.Runtime.Serialization;

namespace RimTalk.Memory.AI.Client.Dto;

[DataContract]
public sealed class Player2Request
{
	[DataMember(Name = "messages")]
	public List<Player2Message> Messages { get; set; } = new List<Player2Message>();

	[DataMember(Name = "max_tokens", EmitDefaultValue = false)]
	public int? MaxTokens { get; set; }
}
