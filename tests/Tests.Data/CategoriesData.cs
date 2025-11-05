using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities;
using Domain.Ids;

namespace tests.Tests.Data;

public static class CategoriesData
{
    public static Category FirstTestCategory()
        => Category.New(CategoryId.New(), "First test category", "Description for first test category");

    public static Category SecondTestCategory()
        => Category.New(CategoryId.New(), "Second test category", "Description for second test category");

    public static Category ThirdTestCategory()
        => Category.New(CategoryId.New(), "Desserts", "Sweet treats and desserts");
}
