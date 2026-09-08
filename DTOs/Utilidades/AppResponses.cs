using MiApp.DTOs.DTOs.Errors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiApp.DTOs.DTOs.Utilidades
{
    
public class AppMeta
{
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }

    public string? Status { get; set; }
    public string? RequestId { get; set; }
    public string? ResponseVersion { get; set; }
    public int? RetryAfterMs { get; set; }
    public Dictionary<string, object?>? Metadata { get; set; }
}

    public class AppResponses<T>
    {
        public bool success { get; set; }
        public string message { get; set; } = "";
        public T data { get; set; } = default!;
        public AppMeta? meta { get; set; }
        public Object[]? errors { get; set; }
    }
}

