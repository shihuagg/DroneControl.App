using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    public class Result<T>
    {
        public bool State {  get; set; }
        public string Exception {  get; set; }
        public T Data { get; set; }
    }
}
