using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConclusionConnector.Models;

[Table("Transport")]
public class Transport
{
    [Key]
    public int Id { get; set; }

    [Column("Name")]
    public string? NameOfTransport { get; set; }

    [Column("Model")]
    public string? ModelOfTransport { get; set; }

    public List<Car>? Cars { get; set; }
}
