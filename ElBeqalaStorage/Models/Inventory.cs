using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using ElBeqalaStorage.Models;


namespace ElBeqalaStorage.Models {


   public class Inventory
    {
        [Key]
        public int ProductID { get; set; }           // معرف المنتج
        public string ProductName { get; set; }      // اسم المنتج
        public string ProductCategory { get; set; }  // النوع
        public int ProductQuantity { get; set; }            // الكمية الحالية
        public double UnitPrice { get; set; }        // سعر الجملة
        public double SalePrice { get; set; }        // سعر البيع
        public DateTime LastUpdated { get; set; }    // آخر تعديل
    }
}

