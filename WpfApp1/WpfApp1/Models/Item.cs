using System;
using System.Collections.Generic;
using System.IO;

namespace WpfApp1.Models;

public partial class Item
{
    public int Id { get; set; }

    public string Articul { get; set; } = null!;

    public int IdTypeItem { get; set; }

    public int IdUnitOfMeasuremnt { get; set; }

    public decimal Price { get; set; }

    public int IdSupplier { get; set; }

    public int IdManafacturer { get; set; }

    public int IdCategory { get; set; }

    public decimal Discount { get; set; }

    public decimal AmountInStorage { get; set; }

    public string Description { get; set; } = null!;

    public string? Image { get; set; }
    public string? Photo { 
        get
        {
            string dirName = Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName;
            if (Image == null)
                return dirName + "\\Images\\picture.png";
            return dirName + $"\\Images\\Image_item\\{Image}";
        }
    }

    public string CategoryType { 
        get
        {
            return $"{IdCategoryNavigation.Category} | {IdTypeItemNavigation.Type}";
        }
    }

    public string DescriptionItem
    {
        get
        {
            return $"Описание товара: {Description}";
        }
    }

    public string ManfacturerItem
    {
        get
        {
            return $"Производитель: {IdManafacturerNavigation.Manafacturer}";
        }
    }

    public string SupplierItem
    {
        get
        {
            return $"Поставщик: {IdSupplierNavigation.Supplier}";
        }
    }

    public string PriceItem
    {
        get
        {
            return $"Цена: {Price}";
        }
    }

    public string NewPriceItem
    {
        get
        {
            return $"{Price - (Price / 100 * Discount)}";
        }
    }

    public string BackgroundPrice {
        get
        {
            if (Discount > 14)
                return "#2E8B57";
            return "Transparent";
        }
    }

    public string TextDecor
    {
        get
        {
            if (Discount > 0)
                return "Strikethrough";
            return "None";
        }
    }

    public string ColorPrice
    {
        get
        {
            if (Discount > 0)
                return "red";
            return "black";
        }
    }

    public string UMItem
    {
        get
        {
            return $"Единица измерения: {IdUnitOfMeasuremntNavigation.UnitOfMeasure}";
        }
    }

    public string AmountInStorageItem
    {
        get
        {
            return $"Количество на складе: {AmountInStorage}";
        }
    }

    public string BackgroundAmountInStorage
    {
        get
        {
            if (AmountInStorage == 0)
                return "aqua";
            return "";
        }
    }

    public virtual ItemCategory IdCategoryNavigation { get; set; } = null!;

    public virtual ItemManafacture IdManafacturerNavigation { get; set; } = null!;

    public virtual ItemSupplier IdSupplierNavigation { get; set; } = null!;

    public virtual ItemType IdTypeItemNavigation { get; set; } = null!;

    public virtual UnitOfMeasurement IdUnitOfMeasuremntNavigation { get; set; } = null!;
}
