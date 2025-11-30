using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConclusionConnector.Models;

[Table("Car")]
public class Car
{
    [Key]
    public int Id { get; set; }

    public DateTime? ReleaseDate { get; set; }

    [ForeignKey("Transport")]
    public int TransportId { get; set; }

    public Transport? Transport { get; set; }

    public List<Auctions>? Actions { get; set; }
}
