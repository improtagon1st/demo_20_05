using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace demkaaa20_05.models
{
    internal class ProductViewModels
    {
        public ProductViewModels(Products products)
        {

            products1 = products;
            Id = products.Id;
            Articul = products.Articul;
            NameProduct_Id = products.NameProduct_Id;
            Price = products.Price;
            Discount = products.Discount;
            Stock = products.Stock;
            Description = products.Description;
            ImagePath = products.ImagePath;
            Product_Category = products.Product_Category;
            Product_NameProduct = products.Product_NameProduct;
            Product_Producer = products.Product_Producer;
            Product_Provider = products.Product_Provider;
            Product_Unit = products.Product_Unit;

            GetImage();

            GetBackground();

            GetNewPrice();
        }

        public int Id { get; set; }
        public string Articul { get; set; }
        public Nullable<int> NameProduct_Id { get; set; }
        public Nullable<decimal> Price { get; set; }
        public Nullable<int> Discount { get; set; }
        public Nullable<int> Stock { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }
        public  Product_Category Product_Category { get; set; }
        public  Product_NameProduct Product_NameProduct { get; set; }
        public  Product_Producer Product_Producer { get; set; }
        public  Product_Provider Product_Provider { get; set; }
        public  Product_Unit Product_Unit { get; set; }
        public Products products1 { get; set; }
        public Brush Background {  get; set; }
        public Nullable<decimal> NewPrice { get; set; }

        private void GetImage()
        {
            if (!string.IsNullOrWhiteSpace(ImagePath))
            {
                return;
            }
            ImagePath = "/res/picture.png";

        }
        private void GetBackground()
        {
            if(Discount > 15)
            {
                Background = (Brush)new BrushConverter().ConvertFromString("2E8B57");
            }
        }
        private void GetNewPrice()
        {
            if (Discount <= 0)
                return;

            decimal discount_convrt = (decimal)Discount;

            NewPrice = Price * (1 -  discount_convrt /100 );
        }
    }
}
