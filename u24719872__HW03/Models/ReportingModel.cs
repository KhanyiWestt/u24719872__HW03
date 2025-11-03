using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace u24719872__HW03.Models
{
    public class ReportingModel
    {
        public class PopularProductReport
        {
            public string ProductName { get; set; }
            public string BrandName { get; set; }
            public string CategoryName { get; set; }
            public int TotalSold { get; set; }
            public decimal TotalRevenue { get; set; }
        }
        public class OrderHistoryReport
        {
            public int CustomerId { get; set; }
            public string CustomerName { get; set; }
            public int TotalOrders { get; set; }
            public decimal TotalSpent { get; set; }
            public DateTime? FirstOrderDate { get; set; }
            public DateTime? LastOrderDate { get; set; }
            public decimal AverageOrderValue { get; set; }
        }
        public class DataPoint
        {
            public string Label { get; set; }
            public decimal Y { get; set; }
            public decimal? TotalSpent { get; set; }
            public decimal? AverageOrderValue { get; set; }
        }

        // Model for Report Archive
        public class ReportArchive
        {
            public int Id { get; set; }

            [Required]
            public string FileName { get; set; }

            [Required]
            public string ReportType { get; set; }

            public string Description { get; set; }

            public DateTime GeneratedDate { get; set; }

            public string GeneratedBy { get; set; }

            public string FilePath { get; set; }

            public long FileSize { get; set; }
        }

        public class FileInfoModel
        {
            public string FileName { get; set; }
            public string Description { get; set; }
            public string FileType { get; set; }
            public DateTime CreationTime { get; set; }
            public string Size { get; set; }
        }

        public class SaveReportModel
        {
            public string ReportType { get; set; }
            public object Data { get; set; }
            public string FileName { get; set; }
            public string FileType { get; set; }
            public string Description { get; set; }
            public string TableHtml { get; set; }
            public string ChartHtml { get; set; }
            public string Summary { get; set; }
        }
    }
}