using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    [Table("drones")]
    public class DroneEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column(name: "drone_id")]
        public int DroneId {  get; set; }

        [Column(name: "drone_name")]
        public string DroneName {  get; set; }

        [Column(name:"image")]
        public string ImageAddress {  get; set; }

        [Column(name:"model")]
        public string ModelAddress { get; set; }

        [Column(name: "description")]
        public string Description { get; set; }

        [Column(name:"state")]
        public int State {  get; set; }
    }
}
