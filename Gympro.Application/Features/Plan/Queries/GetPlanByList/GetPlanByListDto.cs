namespace Gympro.Application.Features.Plan.Queries.GetPlanByList;
public class GetPlanByListDto
{
    public Guid Id { get; set; }
    public string? Name { get; set; }

    public decimal Price { get; set; }

    public int DurationDays { get; set; }
}
