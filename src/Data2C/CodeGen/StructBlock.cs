using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace Radish.CodeGen;

public class StructBlock : IDataBlock, IDictionary<string, object>
{
    public bool SingleLine { get; set; }
    
    private readonly Dictionary<string, object> _fields = [];
    
    #region IDict

    public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
    {
        return _fields.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return ((IEnumerable)_fields).GetEnumerator();
    }

    public void Add(KeyValuePair<string, object> item)
    {
        _fields.Add(item.Key, item.Value);
    }

    public void Clear()
    {
        _fields.Clear();
    }

    public bool Contains(KeyValuePair<string, object> item)
    {
        return _fields.Contains(item);
    }

    public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
    {
        var i = 0;
        foreach (var (k, v) in _fields)
        {
            array[arrayIndex + i++] = new KeyValuePair<string, object>(k, v);
        }
    }

    public bool Remove(KeyValuePair<string, object> item)
    {
        return _fields.Remove(item.Key);
    }

    public int Count => _fields.Count;

    public bool IsReadOnly => false;

    public void Add(string key, object value)
    {
        _fields.Add(key, value);
    }

    public bool ContainsKey(string key)
    {
        return _fields.ContainsKey(key);
    }

    public bool Remove(string key)
    {
        return _fields.Remove(key);
    }

    public bool TryGetValue(string key, [MaybeNullWhen(false)] out object value)
    {
        return _fields.TryGetValue(key, out value);
    }

    public object this[string key]
    {
        get => _fields[key];
        set => _fields[key] = value;
    }

    public ICollection<string> Keys => _fields.Keys;
    public ICollection<object> Values => _fields.Values;
    
    #endregion
    
    public async Task WriteTo(TextWriter dest)
    {
        if (SingleLine)
        {
            await dest.WriteAsync("{ ");
            foreach (var (fieldName, value) in _fields.OrderBy(x => x.Key))
            {
                await dest.WriteAsync($".{fieldName} = ");
                switch (value)
                {
                    case IDataBlock db:
                        await db.WriteTo(dest);
                        break;
                    case string s:
                        await dest.WriteAsync(s.EscapeCString());
                        break;
                    case float f:
                        await dest.WriteAsync($"{f}f");
                        break;
                    default:
                        await dest.WriteAsync(value.ToString());
                        break;
                }
                await dest.WriteAsync(", ");
            }
            await dest.WriteAsync(" }");
        }
        else
        {
            await dest.WriteLineAsync("{");
            foreach (var (fieldName, value) in _fields.OrderBy(x => x.Key))
            {
                await dest.WriteAsync($"    .{fieldName} = ");
                switch (value)
                {
                    case IDataBlock db:
                        await db.WriteTo(dest);
                        break;
                    case string s:
                        await dest.WriteAsync(s.EscapeCString());
                        break;
                    case float f:
                        await dest.WriteAsync($"{f}f");
                        break;
                    default:
                        await dest.WriteAsync(value.ToString());
                        break;
                }
                await dest.WriteLineAsync(",");
            }
            await dest.WriteAsync("}");
        }
    }
}