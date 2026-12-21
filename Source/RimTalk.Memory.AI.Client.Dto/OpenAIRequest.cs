using System.Collections.Generic;
using System.Runtime.Serialization;

namespace RimTalk.Memory.AI.Client.Dto;

[DataContract]
public class OpenAIRequest
{
	[DataMember(Name = "model")]
	public string Model { get; set; }

	[DataMember(Name = "messages")]
	public List<Message> Messages { get; set; } = new List<Message>();

	[DataMember(Name = "temperature", EmitDefaultValue = false)]
	public double? Temperature { get; set; }

	[DataMember(Name = "max_tokens", EmitDefaultValue = false)]
	public int? MaxTokens { get; set; }
}
