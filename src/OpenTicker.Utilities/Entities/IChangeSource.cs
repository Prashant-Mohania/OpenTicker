using System.Collections.Generic;
using OpenTicker.Utilities.Interfaces;

namespace OpenTicker.Utilities.Entities
{
    /// <summary>An entity that can describe itself to an <see cref="IOpenTickerChangeListener"/>.</summary>
    internal interface IChangeSource
    {
        /// <summary>The entity itself and, when it was just added, the later steps of its chain.</summary>
        IEnumerable<OpenTickerChange> ToChanges(OpenTickerChangeAction action);
    }
}
