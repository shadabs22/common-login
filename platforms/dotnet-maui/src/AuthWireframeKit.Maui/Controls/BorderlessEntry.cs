namespace AuthWireframeKit.Maui.Controls;

/// <summary>
/// Entry without the native underline/border, so the wireframe <c>Border</c> around it is the only outline.
/// Only this type is affected; ordinary Entries in the host app keep their native look.
/// </summary>
public class BorderlessEntry : Entry
{
}

/// <summary>Picker without the native underline/border. See <see cref="BorderlessEntry"/>.</summary>
public class BorderlessPicker : Picker
{
}
