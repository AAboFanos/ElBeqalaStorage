using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ElbeqalaStorage.Models
{
    public class Sale
    { 
        [Key]
        public int SaleID { get; set; }              // معرف البيع
       
        public int ProductID { get; set; }           // معرف المنتج (FK للـ Inventory)
        public int QuantitySold { get; set; }        // الكمية المباعة
        public double UnitPrice { get; set; }        // سعر الجملة عند البيع
        public double SalePrice { get; set; }        // سعر البيع للوحدة
        public double TotalPrice { get; set; }       // إجمالي السعر
        public DateTime SaleDate { get; set; }       // تاريخ البيع

        /*
         * 
         * create table Sales (
SaleID int primary key auto_increment,
ProductID int not null,
QuantitySold int default 0,
UnitPrice double default 0.0,
SalePrice double default 0.0,
TotalPrice double as (QuantitySold * SalePrice) stored,
SaleDate datetime default current_timestamp,
foreign key(ProductID) references Inventory(ProductID)
);
        */
    }
}