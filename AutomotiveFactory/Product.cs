using System;
using System.Collections.Generic;
using System.Text;

namespace AutomotiveFactory
{
    public enum ProductCategory
    {
        EngineComponents,
        BodyParts,
        Chassis,//base frame of the car
        Electronics
    }
    public abstract class Product
    {
        private int Id;
        public ProductCategory Category;
        public Product(int id, ProductCategory category) 
        {
            Id = id;
            Category = category;
        }

    }
}
