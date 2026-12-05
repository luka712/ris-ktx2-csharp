using System.Text;

namespace RisKtx2;

/// <summary>
/// A key-value metadata pair of a KTX2 texture, e.g. <c>KTXwriter</c> or <c>KTXorientation</c>.
/// </summary>
/// <param name="Key">The UTF-8 key (without the trailing NUL).</param>
/// <param name="Value">The raw value bytes. String values include their trailing NUL; see <see cref="ValueAsString"/>.</param>
public readonly record struct KtxKeyValuePair(string Key, byte[] Value)
{
    /// <summary>
    /// The value decoded as UTF-8 with trailing NUL bytes removed.
    /// </summary>
    public string ValueAsString => Encoding.UTF8.GetString(Value).TrimEnd('\0');
}
