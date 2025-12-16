using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Blueberry.Prism.Data.Entities;

[Index("SpreadGroup")]
[Index("EffectiveFrom", "EffectiveUntil")]
public class InterestRateConfiguration
{
    [Key]
    public Guid Id { get; set; }
    public string SpreadGroup { get; set; }
    public decimal AnnualInterestRate { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveUntil { get; set; }
}