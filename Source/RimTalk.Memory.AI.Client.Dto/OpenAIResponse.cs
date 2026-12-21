using System.Collections.Generic;
using System.Runtime.Serialization;

namespace RimTalk.Memory.AI.Client.Dto;

[DataContract]
public class OpenAIResponse
{
	[DataMember(Name = "choices")]
	public List<Choice> Choices { get; set; }

	[DataMember(Name = "usage")]
	public Usage Usage { get; set; }

	[DataMember(Name = "error")]
	public ErrorDetail Error { get; set; }
}
