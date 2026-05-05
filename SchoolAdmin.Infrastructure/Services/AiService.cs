using Anthropic.SDK;
using Anthropic.SDK.Messaging;

namespace SchoolAdmin.Infrastructure.Services;

public record ObservationContext(
    string TeacherName,
    string Department,
    string ObservationDate,
    string Subject,
    string GradeLevel,
    int StudentCount,
    int InstructionRating,
    int EngagementRating,
    int ClassroomManagementRating,
    int ProfessionalPracticeRating,
    string Strengths,
    string AreasForGrowth,
    string NextSteps
);

public record ReviewContext(
    string TeacherName,
    string Department,
    string ReviewCycle,
    int OverallRating,
    string Summary
);

public interface IAiService
{
    Task<string> GenerateObservationSummaryAsync(ObservationContext ctx);
    Task<string> GenerateReviewRecommendationsAsync(ReviewContext ctx);
    Task<string> GenerateGoalSuggestionsAsync(string teacherName, string department);
}

public class AiService : IAiService
{
    private readonly AnthropicClient _client;

    public AiService()
    {
        _client = new AnthropicClient(
            new APIAuthentication(Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY")!));
    }

    public async Task<string> GenerateObservationSummaryAsync(ObservationContext ctx)
    {
        var prompt = $"""
            You are an experienced instructional coach writing a professional classroom observation summary.

            Teacher: {ctx.TeacherName} | Department: {ctx.Department}
            Date: {ctx.ObservationDate} | Subject: {ctx.Subject} | Grade: {ctx.GradeLevel}
            Students present: {ctx.StudentCount}

            Rubric ratings (1=Unsatisfactory, 2=Basic, 3=Proficient, 4=Distinguished):
            - Instruction quality: {ctx.InstructionRating}/4
            - Student engagement: {ctx.EngagementRating}/4
            - Classroom management: {ctx.ClassroomManagementRating}/4
            - Professional practice: {ctx.ProfessionalPracticeRating}/4

            Observer notes:
            Strengths: {ctx.Strengths}
            Areas for growth: {ctx.AreasForGrowth}
            Next steps: {ctx.NextSteps}

            Write a 2-3 paragraph professional summary suitable for the teacher's personnel file.
            Be specific, balanced, and constructive. Do not use bullet points.
            """;

        return await CallClaudeAsync(prompt);
    }

    public async Task<string> GenerateReviewRecommendationsAsync(ReviewContext ctx)
    {
        var prompt = $"""
            You are an experienced school administrator writing performance review recommendations.

            Teacher: {ctx.TeacherName} | Department: {ctx.Department}
            Review cycle: {ctx.ReviewCycle}
            Overall rating: {ctx.OverallRating}/5
            Summary: {ctx.Summary}

            Write 3 specific, actionable recommendations for this teacher's professional development.
            Each recommendation should be concrete and tied to measurable outcomes.
            Keep the tone professional and supportive. Write in paragraph form, not bullet points.
            """;

        return await CallClaudeAsync(prompt);
    }

    public async Task<string> GenerateGoalSuggestionsAsync(string teacherName, string department)
    {
        var prompt = $$"""
            You are an instructional coach helping a teacher set professional goals.

            Teacher: {{teacherName}} | Department: {{department}}

            Suggest 3 specific, measurable SMART goals for this teacher.
            Return ONLY a JSON array with no markdown, no explanation, no backticks.
            Format exactly like this:
            [
              {"title": "...", "description": "...", "category": "Instruction"},
              {"title": "...", "description": "...", "category": "ProfessionalDevelopment"},
              {"title": "...", "description": "...", "category": "StudentOutcomes"}
            ]
            Categories must be one of: Instruction, ProfessionalDevelopment, StudentOutcomes, Leadership
            """;

        return await CallClaudeAsync(prompt);
    }

    private async Task<string> CallClaudeAsync(string prompt)
    {
        var messages = new List<Message>
        {
            new Message
            {
                Role = RoleType.User,
                Content = new List<ContentBase>
                {
                    new TextContent { Text = prompt }
                }
            }
        };

        var response = await _client.Messages.GetClaudeMessageAsync(
            new MessageParameters
            {
                Model = "claude-sonnet-4-5",
                MaxTokens = 1024,
                Messages = messages
            });

        return response.Content
            .OfType<TextContent>()
            .FirstOrDefault()?.Text ?? "";
    }
}