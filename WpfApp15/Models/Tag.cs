using System;
using System.Collections.Generic;

namespace WpfApp15.Models;

public partial class Tag : ObservableObject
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
}
