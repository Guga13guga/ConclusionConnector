using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConclusionConnector.Models;

[Table("Auctions")]
public class Auctions
{

    [Key]
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    [ForeignKey(nameof(Car))]
    public int CardId { get; set; }

    public Car? Car { get; set; }
}
