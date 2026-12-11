//using System;
//using System.Collections.Generic;
//using System.Text;
using System.Text.Json.Serialization;

namespace ExamPrepFoodyApp2026.DTO
{
    internal class ApiResponseDTO
    {
        [JsonPropertyName("msg")]
        public string? Msg { get; set; }

        [JsonPropertyName("foodId")]
        public string? FoodId { get; set; }
    }
}
