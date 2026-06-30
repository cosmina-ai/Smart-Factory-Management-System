using System;
using System.Collections.Generic;
using System.Text;

namespace Factory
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
        public Product(int id) 
        {
            Id = id;
        }

    }
    public class Battery:Product
    {
        private int Id;
        public Battery(int id, ProductCategory Category) : base(id)
        {
            Id = id;
            Category = ProductCategory.EngineComponents;
        }
    }
    public class Door : Product
    {
        private int Id;
        public Door(int id, ProductCategory Category) : base(id)
        {
            Id = id;
            Category = ProductCategory.BodyParts;
        }
    }
    public class Headligth: Product
    {
        private int Id;
        public Headligth(int id, ProductCategory Category) : base(id)
        {
            Id = id;
            Category = ProductCategory.BodyParts;
        }
    }
    public class Engine : Product
    {
        private int Id;
        public Engine(int id, ProductCategory Category) : base(id)
        {
            Id = id;
            Category = ProductCategory.EngineComponents;
        }
    }

}
