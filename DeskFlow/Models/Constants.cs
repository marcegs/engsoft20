namespace DeskFlow.Models;

public static class Roles
{
    public const string Requester = "Solicitante";
    public const string SupportAgent = "Agente de Suporte";
    public const string Manager = "Gerente";
    public const string Admin = "Admin";

    public static readonly string[] All = [Requester, SupportAgent, Manager, Admin];
}

public static class TicketStatuses
{
    public const string Open = "Aberto";
    public const string InAnalysis = "Em Análise";
    public const string InProgress = "Em Progresso";
    public const string Resolved = "Resolvido";
    public const string Closed = "Fechado";

    public static readonly string[] All = [Open, InAnalysis, InProgress, Resolved, Closed];
}

public static class TicketPriorities
{
    public const string Low = "Baixa";
    public const string Medium = "Média";
    public const string High = "Alta";
    public const string Critical = "Crítica";

    public static readonly string[] All = [Low, Medium, High, Critical];
}
