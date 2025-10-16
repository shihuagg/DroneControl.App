using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    [Table("scenes")]
    public class SceneEntity
    {
        [Key]
        [Column(name:"scene_id")]
        public int SceneId {  get; set; }

        [Column(name: "scene_name")]
        public string SceneName { get; set; }

        [Column(name: "image")]
        public string ImageAddress { get; set; }

        [Column(name: "state")]
        public int State { get; set; }

        [Column(name: "map_address")]
        public string MapAddress { get; set; }
    }
}
