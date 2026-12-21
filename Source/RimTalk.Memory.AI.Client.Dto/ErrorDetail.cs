using System.Runtime.Serialization;

namespace RimTalk.Memory.AI.Client.Dto;

[DataContract]
public class ErrorDetail
{
	[DataMember(Name = "message", EmitDefaultValue = false)]
	public string Message { get; set; }

	[DataMember(Name = "code", EmitDefaultValue = false)]
	public string Code { get; set; }

	[DataMember(Name = "status", EmitDefaultValue = false)]
	public string Status { get; set; }

	[DataMember(Name = "type", EmitDefaultValue = false)]
	public string Type { get; set; }
}
