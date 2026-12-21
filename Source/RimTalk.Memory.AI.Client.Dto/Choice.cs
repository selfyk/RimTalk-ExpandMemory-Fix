using System.Runtime.Serialization;

namespace RimTalk.Memory.AI.Client.Dto;

[DataContract]
public class Choice
{
	[DataMember(Name = "index", EmitDefaultValue = false)]
	public int Index { get; set; }

	[DataMember(Name = "message")]
	public Message Message { get; set; }

	[DataMember(Name = "finish_reason", EmitDefaultValue = false)]
	public string FinishReason { get; set; }
}
