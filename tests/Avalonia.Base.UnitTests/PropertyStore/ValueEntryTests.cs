using System;
using Avalonia.Data;
using Avalonia.PropertyStore;
using Xunit;

namespace Avalonia.Base.UnitTests.PropertyStore;

public class ValueEntryTests
{
    [Fact]
    public void TryGetValue_Returns_False_When_Untyped_Entry_Has_UnsetValue()
    {
        var entry = new UnsetValueEntry();

        Assert.False(IValueEntry.TryGetValue<string>(entry, out var value));
        Assert.Null(value);
    }

    private class UnsetValueEntry : IValueEntry
    {
        public AvaloniaProperty Property => StyledElement.NameProperty;
        public bool HasValue() => true;
        public object? GetValue() => AvaloniaProperty.UnsetValue;

        public bool GetDataValidationState(out BindingValueType state, out Exception? error)
        {
            state = BindingValueType.Value;
            error = null;
            return false;
        }

        public void Unsubscribe() { }
    }
}
