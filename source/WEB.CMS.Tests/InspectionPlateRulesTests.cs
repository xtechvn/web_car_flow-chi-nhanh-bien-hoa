using Utilities.Contants;
using WEB.CMS.Services;

namespace WEB.CMS.Tests;

public class InspectionPlateRulesTests
{
    [Theory]
    [InlineData("51C-12345", "51C12345")]
    [InlineData(" 51c 123.45 ", "51C12345")]
    [InlineData("51C/12345", "51C/12345")]
    public void Normalize_keeps_letters_digits_and_slash(string input, string expected)
    {
        Assert.Equal(expected, InspectionPlateRules.Normalize(input));
    }

    [Theory]
    [InlineData("51C-12345", "51c12345", false)]
    [InlineData("51C12345", "51C12346", true)]
    [InlineData("51C12345", "", false)]
    public void PlatesDiffer_compares_normalized_values(string oldPlate, string newPlate, bool expected)
    {
        Assert.Equal(expected, InspectionPlateRules.PlatesDiffer(oldPlate, newPlate));
    }

    [Fact]
    public void Open_factory_trip_excludes_trash_and_weighed_out()
    {
        Assert.True(InspectionPlateRules.IsOpenFactoryTrip((int)VehicleStatus.Blank, (int)VehicleWeighingStatus.Blank));
        Assert.False(InspectionPlateRules.IsOpenFactoryTrip((int)VehicleStatus.Rac, (int)VehicleWeighingStatus.Blank));
        Assert.False(InspectionPlateRules.IsOpenFactoryTrip((int)VehicleStatus.Da_Den_NM, (int)VehicleWeighingStatus.DA_Can_Ra));
    }
}
