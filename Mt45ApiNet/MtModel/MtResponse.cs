using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mt45ApiNet.MtModel
{

    internal class MtResponse<T>
    {
        public int ErrorCode { get; set; }=-1;
        public string? ErrorMessage { get; set; } = "internal erro";

        public T? Value { get; set; } = default;
    }
}
