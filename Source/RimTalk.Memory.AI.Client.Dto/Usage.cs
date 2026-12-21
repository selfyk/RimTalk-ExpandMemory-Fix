using System.Runtime.Serialization;

namespace RimTalk.Memory.AI.Client.Dto;

[DataContract]
public class Usage
{
	[DataMember(Name = "prompt_tokens", EmitDefaultValue = false)]
	public int PromptTokens { get; set; }

	[DataMember(Name = "completion_tokens", EmitDefaultValue = false)]
	public int CompletionTokens { get; set; }

	[DataMember(Name = "total_tokens", EmitDefaultValue = false)]
	public int TotalTokens { get; set; }
}
