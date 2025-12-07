using System;
using System.Collections.Generic;

namespace WpfApp15.Models;

public partial class Product : ObservableObject
{
    private double _id;
    public double Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    private string? _name;
    public string? Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    private string? _description;
    public string? Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    private double? _price;
    public double? Price
    {
        get => _price;
        set => SetProperty(ref _price, value);
    }

    private double? _stock;
    public double? Stock
    {
        get => _stock;
        set => SetProperty(ref _stock, value);
    }

    private double? _rating;
    public double? Rating
    {
        get => _rating;
        set => SetProperty(ref _rating, value);
    }

    private string? _createdAt;
    public string? CreatedAt
    {
        get => _createdAt;
        set => SetProperty(ref _createdAt, value);
    }

    private double? _categoryId;
    public double? CategoryId
    {
        get => _categoryId;
        set => SetProperty(ref _categoryId, value);
    }

    private double? _brandId;
    public double? BrandId
    {
        get => _brandId;
        set => SetProperty(ref _brandId, value);
    }

    // Навигационные свойства
    private Category? _category;
    public virtual Category? Category
    {
        get => _category;
        set => SetProperty(ref _category, value);
    }

    private Brand? _brand;
    public virtual Brand? Brand
    {
        get => _brand;
        set => SetProperty(ref _brand, value);
    }

}
