using System.Runtime.Serialization;

namespace RimTalk.Memory.AI.Client.Dto;

[DataContract]
public class ErrorResponse
{
	[DataMember(Name = "error")]
	public ErrorDetail Error { get; set; }
}
