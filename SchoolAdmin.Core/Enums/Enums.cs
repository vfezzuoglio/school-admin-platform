namespace SchoolAdmin.Core.Enums;

public enum ObservationStatus
{
    Draft,
    Submitted,
    Acknowledged,
    Closed
}

public enum ReviewStatus
{
    Draft,
    InProgress,
    PendingTeacher,
    Completed
}

public enum GoalStatus
{
    NotStarted,
    InProgress,
    Completed,
    Paused
}

public enum GoalCategory
{
    Instruction,
    ProfessionalDevelopment,
    StudentOutcomes,
    Leadership
}