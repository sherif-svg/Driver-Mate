namespace DriveMate.Domain.Entities;

public class Brand
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<Model> Models { get; set; } = new List<Model>();
}

public class Model
{
    public int Id { get; set; }
    public int BrandId { get; set; }
    public string Name { get; set; } = string.Empty;

    public Brand? Brand { get; set; }
    public ICollection<ModelSpec> Specs { get; set; } = new List<ModelSpec>();
    public ICollection<ModelTag> Tags { get; set; } = new List<ModelTag>();
}

public class ModelSpec
{
    public int Id { get; set; }
    public int ModelId { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;

    public Model? Model { get; set; }
}

public class ModelTag
{
    public int Id { get; set; }
    public int ModelId { get; set; }
    public string Tag { get; set; } = string.Empty;

    public Model? Model { get; set; }
}




