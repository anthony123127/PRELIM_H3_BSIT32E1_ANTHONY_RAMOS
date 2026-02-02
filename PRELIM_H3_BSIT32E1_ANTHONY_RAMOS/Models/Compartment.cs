using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PRELIM_H3_BSIT32E1_ANTHONY_RAMOS.Models;  


[Table("compartment")]
public partial class Compartment
{
    [Key]
    [Column("compartment_id")]
    public int CompartmentId { get; set; }

    [Column("tanker_id")]
    public int TankerId { get; set; }

    [Column("compartment_code")]
    public string CompartmentCode { get; set; }

    [Column("capacity_liters")]
    public double CapacityLiters { get; set; }

    [ForeignKey("TankerId")]
    [JsonIgnore] // <-- ADD THIS to ignore during JSON POST/PUT
    public virtual Tanker? Tanker { get; set; }
}
