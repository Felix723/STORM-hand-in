using Domain.Interfaces;
using Logic.ViewModels;
using NSubstitute;

namespace STORM.Tests;

public class FilterOptionViewModelTests
{
    [Fact]
    public void Select_OnLeaf_TogglesSelected()
    {
        var leaf = new FilterOptionViewModel { Title = "KAL" };

        leaf.SelectCommand.Execute(null);

        Assert.Equal(true, leaf.Selected);
    }

    [Fact]
    public void Select_OnParent_CascadesToAllChildren()
    {
        var child1 = new FilterOptionViewModel { Title = "A" };
        var child2 = new FilterOptionViewModel { Title = "B" };
        var parent = new FilterOptionViewModel
        {
            Title = "Factories",
            Children = [child1, child2]
        };

        parent.SelectCommand.Execute(null);

        Assert.Equal(true, child1.Selected);
        Assert.Equal(true, child2.Selected);
    }

    [Fact]
    public void UpdateStateFromChildren_WhenOneChildSelected_ParentIsIndeterminate()
    {
        var selectedChild = Substitute.For<IFilterOption>();
        selectedChild.Selected.Returns(true);
        selectedChild.Children.Returns([]);

        var unselectedChild = Substitute.For<IFilterOption>();
        unselectedChild.Selected.Returns(false);
        unselectedChild.Children.Returns([]);

        var parent = new FilterOptionViewModel { Title = "Factories" };
        parent.Children = [selectedChild, unselectedChild];

        parent.UpdateStateFromChildren();

        Assert.Null(parent.Selected);
    }
}
