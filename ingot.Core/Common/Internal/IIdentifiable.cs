namespace ingot.Core.Common.Internal;

/// <summary>
/// Internal use interface to implement a Minecraft identifier
/// </summary>
public interface IIdentifiable
{
    /// <summary>
    /// Minecraft identifier
    /// </summary>
    public Identifier Identifier { get; }
}