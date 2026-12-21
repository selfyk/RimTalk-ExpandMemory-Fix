using System.Text;

namespace RimTalk.Memory.AI;

public class Payload
{
	public string URL { get; set; }

	public string Model { get; set; }

	public string Request { get; set; }

	public string Response { get; set; }

	public int? TokenCount { get; set; }

	public string ErrorMessage { get; set; }

	public bool IsValid { get; set; }

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("=== RIMTALK-EXPANDMEMORY AI REPORT ===");
		stringBuilder.AppendLine("URL:      " + URL);
		stringBuilder.AppendLine("Model:    " + Model);
		stringBuilder.AppendLine($"Tokens:   {TokenCount}");
		if (!IsValid)
		{
			stringBuilder.AppendLine("Error:    " + ErrorMessage);
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--- REQUEST PAYLOAD ---");
		stringBuilder.AppendLine(Request);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("--- RESPONSE PAYLOAD ---");
		stringBuilder.AppendLine(Response);
		stringBuilder.AppendLine("==========================================");
		return stringBuilder.ToString();
	}
}
