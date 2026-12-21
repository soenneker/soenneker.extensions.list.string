using System.Collections.Generic;
using Soenneker.Tests.Unit;

namespace Soenneker.Extensions.List.String.Tests;

public class ListStringExtensionTests : UnitTest
{
    [Test]
    public async System.Threading.Tasks.Task ReusesExactReplacementAndHandlesSubstrings()
    {
        var values = new List<string> { "ab", "AB", "ab-ab", "a", null! };
        string replacement = new string('x', 3);
        values.Replace("ab", replacement);
        await Assert.That(object.ReferenceEquals(values[0], replacement)).IsTrue();
        await Assert.That(string.Join(",", values)).IsEqualTo("xxx,AB,xxx-xxx,a,");
    }

    [Test]
    public async System.Threading.Tasks.Task ReusesRepeatedInputAcrossExactMatchesAndInvalidatesAfterAnotherInput()
    {
        string input = new string('a', 5);
        var values = new List<string> { input, "aa", null!, input, "bbbb", "bbbb", "baab", input };
        values.Replace("aa", "");
        await Assert.That(string.Join(",", values)).IsEqualTo("a,,,a,bbbb,bbbb,bb,a");
        await Assert.That(object.ReferenceEquals(values[0], values[3])).IsTrue();
    }
}
