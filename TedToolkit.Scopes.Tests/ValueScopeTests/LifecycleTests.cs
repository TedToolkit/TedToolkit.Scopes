// -----------------------------------------------------------------------
// <copyright file="LifecycleTests.cs" company="TedToolkit">
// Copyright (c) TedToolkit. All rights reserved.
// Licensed under the LGPL-3.0 license. See COPYING, COPYING.LESSER file in the project root for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace TedToolkit.Scopes.Tests.ValueScopeTests;

/// <summary>
/// Tests the lifecycle of a value scope.
/// </summary>
internal sealed class LifecycleTests
{
    /// <summary>
    /// Verifies that lifecycle callbacks mutate the stored struct and that disposal restores the parent scope.
    /// </summary>
    /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
    [Test]
    public async Task Should_mutate_stored_values_and_restore_parent_scope()
    {
        using (new MutableScope(10).Push())
        {
            var inheritedValue = await Task.Run(() => ValueScope<MutableScope>.Current.Value).ConfigureAwait(false);
            await Assert.That(inheritedValue).IsEqualTo(11);

            int enteredValue;
            var innerScope = new MutableScope(20).Push();
            ref readonly var inner = ref ValueScope<MutableScope>.Current;
            using (innerScope)
            {
                enteredValue = inner.Value;
            }

            var exitedValue = inner.Value;
            await Assert.That(enteredValue).IsEqualTo(21);
            await Assert.That(exitedValue).IsEqualTo(22);
            await Assert.That(ValueScope<MutableScope>.Current.Value).IsEqualTo(11);
        }

        await Assert.That(ValueScope<MutableScope>.HasCurrent).IsFalse();
    }

    private struct MutableScope(int value) : IScope
    {
        public readonly int Value
        {
            get
            {
                return value;
            }
        }

        public void OnEntry()
        {
            value++;
        }

        public void OnExit()
        {
            value++;
        }
    }
}