using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RealEstateProject.Models;


namespace RealEstateSystem.Models.ViewModels
{
    public class PropertySearchVm
    {
        public string? Keyword { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
        public string? PropertyType { get; set; }

        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public double? MinArea { get; set; }
        public double? MaxArea { get; set; }
        public string? Title { get; set; }
        public int? Rooms { get; set; }
        public int? Bathrooms { get; set; }
        public bool? HasParking { get; set; }

        public string? Sort { get; set; }
        public List<Property> Results { get; set; } = new();
    }
}
