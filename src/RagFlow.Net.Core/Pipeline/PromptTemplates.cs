namespace RagFlow.Net.Core.Pipeline;
public static class PromptTemplates
{
    public static string BuildGroundedAnswerPrompt(string context, string question) =>
        $"""
        You are a helpful assistant. Use only the provided context to answer.
        If the answer is not in the context, say you do not have enough information.

        Context:
        {context}

        Question:
        {question}
        """;
}
