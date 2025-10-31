// ISaveable.cs
// Any component that needs its data saved should implement this interface.
public interface ISaveable
{
    /// <summary>
    /// A unique identifier for this component's data in the save file.
    /// Should be unique across the entire project (e.g., use the class name).
    /// </summary>
    string SaveID { get; }
    
    /// <summary>
    /// Creates an object containing the current state of the component.
    /// This object will be serialized to JSON.
    /// </summary>
    /// <returns>A serializable object representing the component's state.</returns>
    object CaptureState();
    
    /// <summary>
    /// Restores the component's state from a previously captured state object.
    /// </summary>
    /// <param name="state">The deserialized state object.</param>
    void RestoreState(object state);
}